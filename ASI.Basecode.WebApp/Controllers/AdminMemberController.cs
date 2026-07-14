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
            var result = await _loanService.MarkAsReturned(id);
            if (!result.Success)
            {
                return NotFound();
            }

            if (Guid.TryParse(User.FindFirst("UserId")?.Value, out var adminId))
            {
                _adminLogService.LogAction(
                    adminId, 
                    AdminAction.LoanMarkedReturned, 
                    result.UserFullName, 
                    id.ToString()
                );
            }

            return RedirectToAction("Details", new { id = result.UserId });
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
            var result = await _fineService.ClearFines(id);
            if (!result.Success)
            {
                return NotFound();
            }

            if (Guid.TryParse(User.FindFirst("UserId")?.Value, out var adminId))
            {
                _adminLogService.LogAction(
                    adminId, 
                    AdminAction.MemberFinesCleared, 
                    result.UserFullName, 
                    id.ToString()
                );
            }

            return RedirectToAction("Details", new { id });
        }
    }
}
