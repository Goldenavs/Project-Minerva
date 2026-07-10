using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ASI.Basecode.WebApp.Models.AdminMember;
using ASI.Basecode.Services.ServiceModels;
using ASI.Basecode.Services.Interfaces;
using ASI.Basecode.Services.Helpers;
using ASI.Basecode.WebApp.Models.Shared;
using AutoMapper;
using Microsoft.Extensions.Configuration;
using static ASI.Basecode.Resources.Constants.Enums;
using ASI.Basecode.Data;
using ASI.Basecode.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace ASI.Basecode.WebApp.Controllers
{
    public class AdminMemberController : Controller
    {
        private readonly IUserService _userService;
        private readonly IBookService _bookService;
        private readonly ILoanService _loanService;
        private readonly IFineService _fineService;
        private readonly IEmailService _emailService;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;
        private readonly AsiBasecodeDBContext _dbContext;
        private readonly IAdminLogService _adminLogService;

        public AdminMemberController(IUserService userService, IBookService bookService, ILoanService loanService, IFineService fineService, IEmailService emailService, IMapper mapper, IConfiguration configuration, AsiBasecodeDBContext dbContext, IAdminLogService adminLogService)
        {
            _userService = userService;
            _bookService = bookService;
            _loanService = loanService;
            _fineService = fineService;
            _emailService = emailService;
            _mapper = mapper;
            _configuration = configuration;
            _dbContext = dbContext;
            _adminLogService = adminLogService;
        }
        
        public IActionResult Index(string searchQuery = null, string statusFilter = null, int page = 1)
        {
            int pageSize = _configuration.GetValue<int>("AppSettings:PageSize", 10);
            var result = _userService.GetMembers(searchQuery, statusFilter, page, pageSize);
            
            var totalMembers = _dbContext.Users.Count(u => u.Role == UserRole.Member);
            var totalSuspended = _dbContext.Users.Count(u => u.Role == UserRole.Member && !u.IsActive);
            var totalUnverified = _dbContext.Users.Count(u => u.Role == UserRole.Member && u.IsActive && !u.IsEmailVerified);

            var memberListViewModel = new MemberListViewModel
            {
                Members = result.Data.ToList(),
                SearchQuery = searchQuery,
                StatusFilter = statusFilter,
                Pagination = new PaginationMeta
                {
                    CurrentPage = page,
                    TotalPages = result.TotalPages,
                    TotalItems = result.TotalCount,
                    ItemsPerPage = pageSize,
                    PageParameterName = "page"
                },
                TotalMembers = totalMembers,
                TotalSuspended = totalSuspended,
                TotalUnverified = totalUnverified
            };

            return View(memberListViewModel);
        }

        public IActionResult Details(Guid id, int loanPage = 1, int finePage = 1)
        {
            var member = _userService.GetUserById(id);
            if(member == null)
            {
                return NotFound();
            }

            int pageSize = _configuration.GetValue<int>("AppSettings:PageSize", 10);

            // Using "Current" tab for active loans (which gets Active + Overdue)
            var (activeLoans, totalLoans) = _loanService.GetLoansByUserIdPaginated(id, "Current", "All", loanPage, pageSize);
            
            // Fines
            var (fines, totalFines) = _fineService.GetFinesByUserIdPaginated(id, FineStatus.Unpaid, finePage, pageSize);

            // Note: TotalUnpaidFines requires calculating the sum. 
            // We can fetch just the sum from the service or just get all unpaid fines to sum them. 
            // For now, we will use a quick query or use the existing service.
            var allUnpaidFines = _fineService.GetFinesByUserId(id, FineStatus.Unpaid);
            var totalUnpaidFines = allUnpaidFines.Sum(f => f.Amount);

            var memberDetailViewModel = new MemberDetailViewModel
            {
                MemberInfo = _mapper.Map<UserViewModel>(member),
                ActiveLoans = activeLoans,
                Fines = fines,
                TotalUnpaidFines = totalUnpaidFines,
                LoanPagination = new PaginationMeta
                {
                    CurrentPage = loanPage,
                    TotalPages = (int)Math.Ceiling(totalLoans / (double)pageSize),
                    TotalItems = totalLoans,
                    ItemsPerPage = pageSize,
                    PageParameterName = "loanPage"
                },
                FinePagination = new PaginationMeta
                {
                    CurrentPage = finePage,
                    TotalPages = (int)Math.Ceiling(totalFines / (double)pageSize),
                    TotalItems = totalFines,
                    ItemsPerPage = pageSize,
                    PageParameterName = "finePage"
                }
            };

            return View(memberDetailViewModel);
        }

        [HttpPost]
        public async Task<IActionResult> MarkReturned(Guid id)
        {
            var loan = _loanService.GetLoanDetails(id);
            if (loan != null)
            {
                var wasOverdue = loan.DueDate.Date < DateTime.UtcNow.Date;

                loan.Status = LoanStatus.Returned;
                loan.ReturnDate = DateTime.UtcNow;
                _loanService.UpdateLoan(loan);

                // Send email notification
                var user = _userService.GetUserById(loan.UserId);
                if (user != null && !string.IsNullOrEmpty(user.Email))
                {
                    var currencySymbol = _configuration.GetValue<string>("AppSettings:CurrencySymbol", "₱");

                    if (wasOverdue)
                    {
                        // Ensure the fine is up to date before sending email
                        var systemSettings = _dbContext.SystemSettings.FirstOrDefault();
                        if (systemSettings != null)
                        {
                            var dbLoan = _dbContext.Loans
                                .Include(l => l.PhysicalBook)
                                .ThenInclude(pb => pb.Book)
                                .Include(l => l.Fines)
                                .FirstOrDefault(l => l.Id == loan.Id);

                            if (dbLoan != null)
                            {
                                int daysOverdue = (DateTime.UtcNow.Date - dbLoan.DueDate.Date).Days;
                                if (daysOverdue < 0) daysOverdue = 0;
                                
                                decimal calculatedFine = systemSettings.BaseFineAmount + (daysOverdue * systemSettings.DailyOverdueRate);
                                decimal replacementPrice = dbLoan.PhysicalBook?.Book?.ReplacementPrice ?? 0;
                                
                                if (calculatedFine >= replacementPrice && replacementPrice > 0)
                                {
                                    calculatedFine = replacementPrice;
                                }

                                var existingFine = dbLoan.Fines.FirstOrDefault(f => f.FineType == FineType.Overdue);
                                if (existingFine == null)
                                {
                                    existingFine = new Fine
                                    {
                                        Id = Guid.NewGuid(),
                                        UserId = dbLoan.UserId,
                                        LoanId = dbLoan.Id,
                                        Amount = calculatedFine,
                                        FineType = FineType.Overdue,
                                        Status = FineStatus.Unpaid,
                                        CreatedAt = DateTime.UtcNow,
                                        UpdatedAt = DateTime.UtcNow
                                    };
                                    _dbContext.Fines.Add(existingFine);
                                }
                                else
                                {
                                    existingFine.Amount = calculatedFine;
                                    existingFine.UpdatedAt = DateTime.UtcNow;
                                    _dbContext.Fines.Update(existingFine);
                                }
                                _dbContext.SaveChanges();
                            }
                        }

                        // Get updated fine
                        var loanFines = _fineService.GetFinesByLoanId(loan.Id);
                        var unpaidFine = loanFines.FirstOrDefault(f => f.Status == FineStatus.Unpaid);
                        var fineAmount = unpaidFine != null 
                            ? $"{currencySymbol}{unpaidFine.Amount:N2}" 
                            : "Pending calculation";

                        var details = new Dictionary<string, string>
                        {
                            { "Book Title", loan.BookTitle ?? "N/A" },
                            { "Due Date", loan.DueDate.ToString("MMMM dd, yyyy") },
                            { "Return Date", DateTime.UtcNow.ToString("MMMM dd, yyyy") },
                            { "Overdue Fine", fineAmount }
                        };

                        var emailBody = EmailTemplateHelper.GetStyledEmailTemplate(
                            "Book Returned — Overdue Fine Incurred",
                            $"Your borrowed book has been returned, but it was past the due date. An overdue fine has been applied to your account. Please settle the fine at the library to keep your borrowing privileges active.",
                            details,
                            "Please visit the librarian to pay your outstanding fine. Your borrowing privileges may be restricted until the fine is cleared."
                        );

                        await _emailService.SendEmailAsync(user.Email, "Book Returned — Overdue Fine Incurred — Project Minerva", emailBody);
                    }
                    else
                    {
                        var details = new Dictionary<string, string>
                        {
                            { "Book Title", loan.BookTitle ?? "N/A" },
                            { "Return Date", DateTime.UtcNow.ToString("MMMM dd, yyyy") }
                        };

                        var emailBody = EmailTemplateHelper.GetStyledEmailTemplate(
                            "Book Returned Successfully",
                            "Your borrowed book has been returned on time. Thank you for being a responsible borrower!",
                            details
                        );

                        await _emailService.SendEmailAsync(user.Email, "Book Returned Successfully — Project Minerva", emailBody);
                    }
                }

                if (Guid.TryParse(User.FindFirst("UserId")?.Value, out var adminId))
                {
                    _adminLogService.LogAction(
                        adminId, 
                        AdminAction.LoanMarkedReturned, 
                        user?.FirstName + " " + user?.LastName ?? "Unknown User", 
                        loan.Id.ToString()
                    );
                }

                return RedirectToAction("Details", new { id = loan.UserId });
            }
            return NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> MarkLost(Guid id)
        {
            var loan = _loanService.GetLoanDetails(id);
            if (loan != null)
            {
                loan.Status = LoanStatus.Lost;
                _loanService.UpdateLoan(loan);

                // Send email notification
                var user = _userService.GetUserById(loan.UserId);
                if (user != null && !string.IsNullOrEmpty(user.Email))
                {
                    var currencySymbol = _configuration.GetValue<string>("AppSettings:CurrencySymbol", "₱");

                    // Look up the fine that was just created/updated by LoanService.UpdateLoan
                    var loanFines = _fineService.GetFinesByLoanId(loan.Id);
                    var lostBookFine = loanFines.FirstOrDefault(f => f.FineType == FineType.LostBook);
                    var replacementPrice = lostBookFine != null
                        ? $"{currencySymbol}{lostBookFine.Amount:N2}"
                        : "To be determined";

                    var details = new Dictionary<string, string>
                    {
                        { "Book Title", loan.BookTitle ?? "N/A" },
                        { "Replacement Price", replacementPrice },
                        { "Fine Amount", replacementPrice },
                        { "Account Status", "Suspended" }
                    };

                    var emailBody = EmailTemplateHelper.GetStyledEmailTemplate(
                        "Book Marked as Lost",
                        $"The book you borrowed has been marked as lost. Your fine has been updated to the book's replacement price, and your borrowing privileges have been suspended until the fine is settled.",
                        details,
                        $"Please approach the librarian to pay the fine of {replacementPrice} and get your account reactivated. You will not be able to borrow books until this is resolved."
                    );

                    await _emailService.SendEmailAsync(user.Email, "Book Marked as Lost — Project Minerva", emailBody);
                }

                if (Guid.TryParse(User.FindFirst("UserId")?.Value, out var adminId))
                {
                    _adminLogService.LogAction(
                        adminId, 
                        AdminAction.LoanMarkedLost, 
                        user?.FirstName + " " + user?.LastName ?? "Unknown User", 
                        loan.Id.ToString()
                    );
                }

                return RedirectToAction("Details", new { id = loan.UserId });
            }
            return NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> ClearFines(Guid id)
        {
            var unpaidFines = _fineService.GetFinesByUserId(id, FineStatus.Unpaid);
            var totalAmount = unpaidFines.Sum(f => f.Amount);

            foreach (var fine in unpaidFines)
            {
                fine.Status = FineStatus.Paid;
                fine.PaidAt = DateTime.UtcNow;
                _fineService.UpdateFine(fine);
            }

            // Send email notification
            var user = _userService.GetUserById(id);
            if (user != null && !string.IsNullOrEmpty(user.Email))
            {
                var currencySymbol = _configuration.GetValue<string>("AppSettings:CurrencySymbol", "₱");

                var details = new Dictionary<string, string>
                {
                    { "Total Amount Cleared", $"{currencySymbol}{totalAmount:N2}" },
                    { "Number of Fines Settled", unpaidFines.Count.ToString() },
                    { "Date Cleared", DateTime.UtcNow.ToString("MMMM dd, yyyy") },
                    { "Account Status", "Active — Borrowing Restored" }
                };

                var emailBody = EmailTemplateHelper.GetStyledEmailTemplate(
                    "Fines Cleared — Account Reactivated",
                    "All your outstanding fines have been successfully settled. Your borrowing privileges have been fully restored — you can now borrow books again. This email serves as your receipt.",
                    details
                );

                await _emailService.SendEmailAsync(user.Email, "Fines Cleared & Account Reactivated — Project Minerva", emailBody);
            }

            if (Guid.TryParse(User.FindFirst("UserId")?.Value, out var adminId))
            {
                _adminLogService.LogAction(
                    adminId, 
                    AdminAction.MemberFinesCleared, 
                    user?.FirstName + " " + user?.LastName ?? "Unknown User", 
                    id.ToString()
                );
            }

            return RedirectToAction("Details", new { id });
        }
    }
}
