using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ASI.Basecode.Data.Models;

namespace ASI.Basecode.Services.Interfaces
{
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string subject, string body);
        Task SendVerifyEmailAsync(string toEmail, string confirmationLink);
        Task SendPasswordResetEmailAsync(string toEmail, string resetLink);
        Task SendPasswordChangedEmailAsync(string toEmail, string loginLink);
        Task SendBookBorrowedEmailAsync(string toEmail, string bookTitle, DateTime borrowDate, DateTime dueDate);
        Task SendBookReturnedEmailAsync(string toEmail, string bookTitle, DateTime returnDate);
        Task SendBookReturnedWithFineEmailAsync(string toEmail, string bookTitle, DateTime dueDate, DateTime returnDate, decimal fineAmount, string currencySymbol);
        Task SendBookLostEmailAsync(string toEmail, string bookTitle, decimal? replacementPrice, string currencySymbol);
        Task SendFinesClearedEmailAsync(string toEmail, decimal totalClearedAmount, string currencySymbol);
        Task SendOverdueAccountSummaryEmailAsync(string toEmail, List<Loan> userLoans, string currencySymbol);
        Task SendBooksDueTomorrowEmailAsync(string toEmail, List<Loan> userLoans);
    }
}
