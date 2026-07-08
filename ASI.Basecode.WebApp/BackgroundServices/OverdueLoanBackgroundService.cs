using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ASI.Basecode.Data;
using ASI.Basecode.Data.Models;
using ASI.Basecode.Services.Helpers;
using ASI.Basecode.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using static ASI.Basecode.Resources.Constants.Enums;

namespace ASI.Basecode.WebApp.BackgroundServices
{
    public class OverdueLoanBackgroundService : BackgroundService
    {
        private readonly ILogger<OverdueLoanBackgroundService> _logger;
        private readonly IServiceScopeFactory _scopeFactory;

        public OverdueLoanBackgroundService(ILogger<OverdueLoanBackgroundService> logger, IServiceScopeFactory scopeFactory)
        {
            _logger = logger;
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("OverdueLoanBackgroundService is starting.");

            // Delay initial check to avoid immediate emails on every app restart
            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                int intervalMinutes = 24 * 60;
                
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var dbContext = scope.ServiceProvider.GetRequiredService<AsiBasecodeDBContext>();
                    var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();
                    var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();

                    intervalMinutes = configuration.GetValue<int>("AppSettings:OverdueCheckIntervalMinutes", 24 * 60);
                    var currencySymbol = configuration.GetValue<string>("AppSettings:CurrencySymbol", "₱");

                    await ProcessOverdueLoansAsync(dbContext, emailService, currencySymbol, stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred executing OverdueLoanBackgroundService.");
                }

                _logger.LogInformation("OverdueLoanBackgroundService delay for {intervalMinutes} minutes.", intervalMinutes);
                await Task.Delay(TimeSpan.FromMinutes(intervalMinutes), stoppingToken);
            }
        }

        private class NotificationTriggerInfo
        {
            public bool NeedsEmail { get; set; }
        }

        private async Task ProcessOverdueLoansAsync(AsiBasecodeDBContext dbContext, IEmailService emailService, string currencySymbol, CancellationToken stoppingToken)
        {
            var systemSettings = await dbContext.SystemSettings.FirstOrDefaultAsync(stoppingToken);
            if (systemSettings == null)
            {
                _logger.LogWarning("SystemSettings not found in database. Cannot process overdue loans.");
                return;
            }

            var baseFineAmount = systemSettings.BaseFineAmount;
            var dailyOverdueRate = systemSettings.DailyOverdueRate;

            var currentDate = DateTime.UtcNow;
            var todayStart = currentDate.Date;

            var overdueLoans = await dbContext.Loans
                .Include(l => l.PhysicalBook)
                .ThenInclude(pb => pb.Book)
                .Include(l => l.Student)
                .Include(l => l.Fines)
                .Where(l => (l.Status == LoanStatus.Active || l.Status == LoanStatus.Overdue) && l.DueDate < todayStart)
                .ToListAsync(stoppingToken);

            if (!overdueLoans.Any())
            {
                return;
            }

            var usersNeedingEmail = new Dictionary<Guid, NotificationTriggerInfo>();

            foreach (var loan in overdueLoans)
            {
                var wasActive = loan.Status == LoanStatus.Active;
                var wasNotYetNotifiedOverdue = loan.ReminderStatus != ReminderStatus.Overdue;
                if (wasActive)
                {
                    loan.Status = LoanStatus.Overdue;
                    loan.UpdatedAt = currentDate;
                }

                // Update ReminderStatus for loans not yet marked as Overdue
                if (wasNotYetNotifiedOverdue)
                {
                    loan.ReminderStatus = ReminderStatus.Overdue;
                    loan.UpdatedAt = currentDate;
                }

                int daysOverdue = (currentDate.Date - loan.DueDate.Date).Days;
                if (daysOverdue < 0) daysOverdue = 0;

                decimal calculatedFine = baseFineAmount + (daysOverdue * dailyOverdueRate);
                decimal replacementPrice = loan.PhysicalBook?.Book?.ReplacementPrice ?? 0;
                
                bool hitCap = false;
                
                if (calculatedFine >= replacementPrice && replacementPrice > 0)
                {
                    calculatedFine = replacementPrice;
                }

                var existingFine = loan.Fines.FirstOrDefault(f => f.FineType == FineType.Overdue);
                decimal previousAmount = existingFine?.Amount ?? 0;

                if (existingFine == null)
                {
                    existingFine = new Fine
                    {
                        Id = Guid.NewGuid(),
                        UserId = loan.UserId,
                        LoanId = loan.Id,
                        Amount = calculatedFine,
                        FineType = FineType.Overdue,
                        Status = FineStatus.Unpaid,
                        CreatedAt = currentDate,
                        UpdatedAt = currentDate
                    };
                    dbContext.Fines.Add(existingFine);
                }
                else
                {
                    if (existingFine.Amount != calculatedFine)
                    {
                        existingFine.Amount = calculatedFine;
                        existingFine.UpdatedAt = currentDate;
                        dbContext.Fines.Update(existingFine);
                    }
                }

                if (replacementPrice > 0 && calculatedFine >= replacementPrice && previousAmount < replacementPrice)
                {
                    hitCap = true;
                }

                if (wasNotYetNotifiedOverdue || hitCap)
                {
                    if (!usersNeedingEmail.ContainsKey(loan.UserId))
                    {
                        usersNeedingEmail[loan.UserId] = new NotificationTriggerInfo { NeedsEmail = true };
                    }
                }
            }

            await dbContext.SaveChangesAsync(stoppingToken);

            // After successful save, send consolidated emails
            foreach (var userId in usersNeedingEmail.Keys)
            {
                try
                {
                    var userLoans = overdueLoans.Where(l => l.UserId == userId).ToList();
                    var user = userLoans.First().Student;

                    if (user != null && !string.IsNullOrEmpty(user.Email))
                    {
                        await SendConsolidatedOverdueEmailAsync(emailService, user, userLoans, currencySymbol);
                        await Task.Delay(1500, stoppingToken); // delay to prevent Mailtrap rate limit
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to send consolidated email for user {UserId}.", userId);
                }
            }
        }

        private async Task SendConsolidatedOverdueEmailAsync(IEmailService emailService, User user, List<Loan> userLoans, string currencySymbol)
        {
            decimal totalFine = 0;
            var sb = new System.Text.StringBuilder();

            sb.Append(@"<table width=""100%"" cellpadding=""0"" cellspacing=""0"" border=""0"" style=""margin: 0 0 24px 0; background-color: rgba(255,255,255,0.03); border-radius: 10px; overflow: hidden;"">");
            
            sb.Append($@"
                <tr>
                    <th style=""padding: 12px 16px; color: #f9a826; font-size: 14px; border-bottom: 1px solid rgba(255,255,255,0.05); text-align: left;"">Book Title</th>
                    <th style=""padding: 12px 16px; color: #f9a826; font-size: 14px; border-bottom: 1px solid rgba(255,255,255,0.05); text-align: left;"">Due Date</th>
                    <th style=""padding: 12px 16px; color: #f9a826; font-size: 14px; border-bottom: 1px solid rgba(255,255,255,0.05); text-align: right;"">Fine</th>
                </tr>");

            foreach (var loan in userLoans)
            {
                var fine = loan.Fines.FirstOrDefault(f => f.FineType == FineType.Overdue);
                decimal fineAmount = fine?.Amount ?? 0;
                totalFine += fineAmount;

                string title = loan.PhysicalBook?.Book?.Title ?? "N/A";
                string dueDateStr = loan.DueDate.ToString("MMMM dd, yyyy");
                string fineStr = $"{currencySymbol}{fineAmount:N2}";

                sb.Append($@"
                    <tr>
                        <td style=""padding: 12px 16px; color: #ffffff; font-size: 14px; border-bottom: 1px solid rgba(255,255,255,0.05); text-align: left;"">{title}</td>
                        <td style=""padding: 12px 16px; color: #888888; font-size: 14px; border-bottom: 1px solid rgba(255,255,255,0.05); text-align: left;"">{dueDateStr}</td>
                        <td style=""padding: 12px 16px; color: #ffffff; font-size: 14px; font-weight: 500; border-bottom: 1px solid rgba(255,255,255,0.05); text-align: right;"">{fineStr}</td>
                    </tr>");
            }

            sb.Append($@"
                <tr>
                    <td colspan=""2"" style=""padding: 12px 16px; color: #888888; font-size: 14px; text-align: left;""><strong>Total Outstanding Fine:</strong></td>
                    <td style=""padding: 12px 16px; color: #f9a826; font-size: 16px; font-weight: 700; text-align: right;"">{currencySymbol}{totalFine:N2}</td>
                </tr>");

            sb.Append("</table>");

            string message = "You have books that have recently become overdue or reached their maximum replacement fine cap. Below is your complete account statement of all currently overdue and unpaid books.";

            var emailBody = EmailTemplateHelper.GetStyledEmailTemplateWithRawContent(
                "Overdue Account Summary",
                message,
                sb.ToString(),
                "Please return the books as soon as possible and settle your outstanding fines with the librarian."
            );

            await emailService.SendEmailAsync(user.Email, "Overdue Account Summary — Project Minerva", emailBody);
        }
    }
}
