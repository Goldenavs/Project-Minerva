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
    public class DueSoonLoanBackgroundService : BackgroundService
    {
        private readonly ILogger<DueSoonLoanBackgroundService> _logger;
        private readonly IServiceProvider _serviceProvider;
        private readonly int _checkIntervalMinutes;

        public DueSoonLoanBackgroundService(ILogger<DueSoonLoanBackgroundService> logger, IServiceProvider serviceProvider, IConfiguration configuration)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            
            if (!int.TryParse(configuration["AppSettings:OverdueCheckIntervalMinutes"], out _checkIntervalMinutes))
            {
                _checkIntervalMinutes = 1440; // Default to daily (24 hours)
            }
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // Delay initial check to avoid immediate emails on every app restart
            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var dbContext = scope.ServiceProvider.GetRequiredService<AsiBasecodeDBContext>();
                        var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

                        await ProcessDueSoonLoansAsync(dbContext, emailService, stoppingToken);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred executing DueSoonLoanBackgroundService.");
                }

                _logger.LogInformation($"DueSoonLoanBackgroundService delay for {_checkIntervalMinutes} minutes.");
                await Task.Delay(TimeSpan.FromMinutes(_checkIntervalMinutes), stoppingToken);
            }
        }

        private async Task ProcessDueSoonLoansAsync(AsiBasecodeDBContext dbContext, IEmailService emailService, CancellationToken stoppingToken)
        {
            var tomorrow = DateTime.UtcNow.AddDays(1).Date;
            var today = DateTime.UtcNow.Date;

            // Find loans that are Active, have not been reminded yet, and are due today or tomorrow
            var dueSoonLoans = await dbContext.Loans
                .Include(l => l.PhysicalBook)
                .ThenInclude(pb => pb.Book)
                .Include(l => l.Student)
                .Where(l => l.Status == LoanStatus.Active && 
                            l.ReminderStatus == ReminderStatus.None && 
                            l.DueDate.Date >= today &&
                            l.DueDate.Date <= tomorrow)
                .ToListAsync(stoppingToken);

            if (!dueSoonLoans.Any())
            {
                return;
            }

            var usersNeedingEmail = new HashSet<Guid>();

            foreach (var loan in dueSoonLoans)
            {
                loan.ReminderStatus = ReminderStatus.DueSoon;
                loan.UpdatedAt = DateTime.UtcNow;
                
                usersNeedingEmail.Add(loan.UserId);
            }

            await dbContext.SaveChangesAsync(stoppingToken);

            // After successful save, send consolidated emails
            foreach (var userId in usersNeedingEmail)
            {
                try
                {
                    var userLoans = dueSoonLoans.Where(l => l.UserId == userId).ToList();
                    var user = userLoans.First().Student;

                    if (user != null && !string.IsNullOrEmpty(user.Email))
                    {
                        await SendConsolidatedDueSoonEmailAsync(emailService, user, userLoans);
                        await Task.Delay(1500, stoppingToken); // delay to prevent Mailtrap rate limit
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to send consolidated due soon email for user {UserId}.", userId);
                }
            }
        }

        private async Task SendConsolidatedDueSoonEmailAsync(IEmailService emailService, User user, List<Loan> userLoans)
        {
            var sb = new System.Text.StringBuilder();

            sb.Append(@"<table width=""100%"" cellpadding=""0"" cellspacing=""0"" border=""0"" style=""margin: 0 0 24px 0; background-color: rgba(255,255,255,0.03); border-radius: 10px; overflow: hidden;"">");
            
            sb.Append($@"
                <tr>
                    <th style=""padding: 12px 16px; color: #f9a826; font-size: 14px; border-bottom: 1px solid rgba(255,255,255,0.05); text-align: left;"">Book Title</th>
                    <th style=""padding: 12px 16px; color: #f9a826; font-size: 14px; border-bottom: 1px solid rgba(255,255,255,0.05); text-align: left;"">Accession No.</th>
                    <th style=""padding: 12px 16px; color: #f9a826; font-size: 14px; border-bottom: 1px solid rgba(255,255,255,0.05); text-align: right;"">Due Date</th>
                </tr>");

            foreach (var loan in userLoans)
            {
                string title = loan.PhysicalBook?.Book?.Title ?? "N/A";
                string accessionNumber = loan.PhysicalBook?.AccessionNumber ?? "N/A";
                string dueDateStr = loan.DueDate.ToString("MMMM dd, yyyy");

                sb.Append($@"
                    <tr>
                        <td style=""padding: 12px 16px; color: #ffffff; font-size: 14px; border-bottom: 1px solid rgba(255,255,255,0.05); text-align: left;"">{title}</td>
                        <td style=""padding: 12px 16px; color: #888888; font-size: 14px; border-bottom: 1px solid rgba(255,255,255,0.05); text-align: left;"">{accessionNumber}</td>
                        <td style=""padding: 12px 16px; color: #ffffff; font-size: 14px; font-weight: 500; border-bottom: 1px solid rgba(255,255,255,0.05); text-align: right;"">{dueDateStr}</td>
                    </tr>");
            }

            sb.Append("</table>");

            string message = "This is a friendly reminder that you have books due tomorrow. Please ensure they are returned on time to avoid any overdue fines.";

            var emailBody = EmailTemplateHelper.GetStyledEmailTemplateWithRawContent(
                "Books Due Tomorrow",
                message,
                sb.ToString(),
                "Please return the books to the librarian by the end of the day tomorrow."
            );

            await emailService.SendEmailAsync(user.Email, "Books Due Tomorrow — Project Minerva", emailBody);
        }
    }
}
