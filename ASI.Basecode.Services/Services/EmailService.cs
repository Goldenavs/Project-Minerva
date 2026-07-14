using ASI.Basecode.Services.Interfaces;
using ASI.Basecode.Services.Helpers;
using ASI.Basecode.Data.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace ASI.Basecode.Services.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var smtpSettings = _configuration.GetSection("SmtpSettings");

            var host = smtpSettings["Host"];
            var port = int.Parse(smtpSettings["Port"]);
            var username = smtpSettings["Username"];
            var password = smtpSettings["Password"];
            var senderEmail = smtpSettings["SenderEmail"];
            var senderName = smtpSettings["SenderName"];

            using var client = new SmtpClient(host, port)
            {
                Credentials = new NetworkCredential(username, password),
                EnableSsl = true
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(senderEmail, senderName),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };
            mailMessage.To.Add(toEmail);

            await client.SendMailAsync(mailMessage);
        }

        public async Task SendVerifyEmailAsync(string toEmail, string confirmationLink)
        {
            var emailBody = EmailTemplateHelper.GetStyledEmailTemplate("Welcome to Project Minerva!", "Please confirm your account by clicking the link below.", confirmationLink, "Verify Email");
            await SendEmailAsync(toEmail, "Verify Your Email - Project Minerva", emailBody);
        }

        public async Task SendPasswordResetEmailAsync(string toEmail, string resetLink)
        {
            var emailBody = EmailTemplateHelper.GetStyledEmailTemplate("Password Reset Request", "You requested a password reset. Click the link below to set a new password.", resetLink, "Reset Password");
            await SendEmailAsync(toEmail, "Reset Your Password - Project Minerva", emailBody);
        }

        public async Task SendPasswordChangedEmailAsync(string toEmail, string loginLink)
        {
            var emailBody = EmailTemplateHelper.GetStyledEmailTemplate("Password Changed Successfully", "Your password has been changed successfully. If you did not make this change, please contact an administrator immediately.", loginLink, "Log In");
            await SendEmailAsync(toEmail, "Password Changed Successfully - Project Minerva", emailBody);
        }

        public async Task SendBookBorrowedEmailAsync(string toEmail, string bookTitle, DateTime borrowDate, DateTime dueDate)
        {
            var details = new Dictionary<string, string>
            {
                { "Book Title", bookTitle },
                { "Borrow Date", borrowDate.ToString("MMMM dd, yyyy") },
                { "Due Date", dueDate.ToString("MMMM dd, yyyy") }
            };
            var emailBody = EmailTemplateHelper.GetStyledEmailTemplate("Book Borrowed Successfully", "You have successfully borrowed the following book. Please return it on or before the due date.", details);
            await SendEmailAsync(toEmail, "Book Borrowed Successfully — Project Minerva", emailBody);
        }

        public async Task SendBookReturnedEmailAsync(string toEmail, string bookTitle, DateTime returnDate)
        {
            var details = new Dictionary<string, string>
            {
                { "Book Title", bookTitle },
                { "Return Date", returnDate.ToString("MMMM dd, yyyy") }
            };
            var emailBody = EmailTemplateHelper.GetStyledEmailTemplate("Book Returned Successfully", "Thank you for returning the book on time. We hope you enjoyed reading it!", details);
            await SendEmailAsync(toEmail, "Book Returned Successfully — Project Minerva", emailBody);
        }

        public async Task SendBookReturnedWithFineEmailAsync(string toEmail, string bookTitle, DateTime dueDate, DateTime returnDate, decimal fineAmount, string currencySymbol)
        {
            var details = new Dictionary<string, string>
            {
                { "Book Title", bookTitle },
                { "Due Date", dueDate.ToString("MMMM dd, yyyy") },
                { "Return Date", returnDate.ToString("MMMM dd, yyyy") },
                { "Overdue Fine", $"{currencySymbol}{fineAmount:N2}" }
            };
            var emailBody = EmailTemplateHelper.GetStyledEmailTemplate("Book Returned Late", "You have returned a book past its due date. An overdue fine has been added to your account. Please settle it with the librarian as soon as possible.", details);
            await SendEmailAsync(toEmail, "Book Returned — Overdue Fine Incurred — Project Minerva", emailBody);
        }

        public async Task SendBookLostEmailAsync(string toEmail, string bookTitle, decimal? replacementPrice, string currencySymbol)
        {
            var details = new Dictionary<string, string>
            {
                { "Book Title", bookTitle },
                { "Status", "Marked as Lost" }
            };
            
            if (replacementPrice.HasValue && replacementPrice > 0)
            {
                details.Add("Replacement Fine", $"{currencySymbol}{replacementPrice.Value:N2}");
            }
            
            var emailBody = EmailTemplateHelper.GetStyledEmailTemplate("Book Marked as Lost", "One of your borrowed books has been marked as lost. A replacement fine has been added to your account.", details);
            await SendEmailAsync(toEmail, "Book Marked as Lost — Project Minerva", emailBody);
        }

        public async Task SendFinesClearedEmailAsync(string toEmail, decimal totalClearedAmount, string currencySymbol)
        {
            var details = new Dictionary<string, string>
            {
                { "Total Fines Cleared", $"{currencySymbol}{totalClearedAmount:N2}" },
                { "Account Status", "Active" }
            };
            var emailBody = EmailTemplateHelper.GetStyledEmailTemplate("Fines Cleared", "All your outstanding fines have been fully settled. Your borrowing privileges have been restored.", details);
            await SendEmailAsync(toEmail, "Fines Cleared & Account Reactivated — Project Minerva", emailBody);
        }

        public async Task SendOverdueAccountSummaryEmailAsync(string toEmail, List<Loan> userLoans, string currencySymbol)
        {
            decimal totalFine = 0;
            var sb = new StringBuilder();

            sb.Append(@"<table width=""100%"" cellpadding=""0"" cellspacing=""0"" border=""0"" style=""margin: 0 0 24px 0; background-color: rgba(255,255,255,0.03); border-radius: 10px; overflow: hidden;"">");
            sb.Append(@"
                <tr>
                    <th style=""padding: 12px 16px; color: #f9a826; font-size: 14px; border-bottom: 1px solid rgba(255,255,255,0.05); text-align: left;"">Book Title</th>
                    <th style=""padding: 12px 16px; color: #f9a826; font-size: 14px; border-bottom: 1px solid rgba(255,255,255,0.05); text-align: left;"">Due Date</th>
                    <th style=""padding: 12px 16px; color: #f9a826; font-size: 14px; border-bottom: 1px solid rgba(255,255,255,0.05); text-align: right;"">Fine</th>
                </tr>");

            foreach (var loan in userLoans)
            {
                var fine = loan.Fines?.FirstOrDefault(f => f.FineType == ASI.Basecode.Resources.Constants.Enums.FineType.Overdue);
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
            await SendEmailAsync(toEmail, "Overdue Account Summary — Project Minerva", emailBody);
        }

        public async Task SendBooksDueTomorrowEmailAsync(string toEmail, List<Loan> userLoans)
        {
            var sb = new StringBuilder();

            sb.Append(@"<table width=""100%"" cellpadding=""0"" cellspacing=""0"" border=""0"" style=""margin: 0 0 24px 0; background-color: rgba(255,255,255,0.03); border-radius: 10px; overflow: hidden;"">");
            sb.Append(@"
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
            await SendEmailAsync(toEmail, "Books Due Tomorrow — Project Minerva", emailBody);
        }
    }
}
