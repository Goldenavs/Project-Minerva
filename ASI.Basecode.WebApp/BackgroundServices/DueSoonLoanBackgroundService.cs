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
            await emailService.SendBooksDueTomorrowEmailAsync(user.Email, userLoans);
        }
    }
}
