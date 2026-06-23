using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using ASI.Basecode.WebApp.Models.AdminMember;
using ASI.Basecode.Services.ServiceModels;
using ASI.Basecode.Services.Interfaces;
using ASI.Basecode.WebApp.Models.Shared;
using AutoMapper;
using Microsoft.Extensions.Configuration;
using static ASI.Basecode.Resources.Constants.Enums;

namespace ASI.Basecode.WebApp.Controllers
{
    public class AdminMemberController : Controller
    {
        private readonly IUserService _userService;
        private readonly IBookService _bookService;
        private readonly ILoanService _loanService;
        private readonly IFineService _fineService;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;

        public AdminMemberController(IUserService userService, IBookService bookService, ILoanService loanService, IFineService fineService, IMapper mapper, IConfiguration configuration)
        {
            _userService = userService;
            _bookService = bookService;
            _loanService = loanService;
            _fineService = fineService;
            _mapper = mapper;
            _configuration = configuration;
        }
        
        public IActionResult Index(string searchQuery = null, string statusFilter = null, int page = 1)
        {
            int pageSize = _configuration.GetValue<int>("AppSettings:PageSize", 10);
            var result = _userService.GetMembers(searchQuery, statusFilter, page, pageSize);
            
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
                    ItemsPerPage = pageSize
                }
            };

            return View(memberListViewModel);
        }

        public IActionResult Details(Guid id)
        {
            var member = _userService.GetUserById(id);
            if(member == null)
            {
                return NotFound();
            }

            var loans = _loanService.GetLoansByUserId(id);
            var fines = _fineService.GetFinesByUserId(id, FineStatus.Unpaid);

            var activeLoans = loans.Where(l => l.Status == LoanStatus.Active || l.Status == LoanStatus.Overdue).ToList();
            var loanHistory = loans.Where(l => l.Status == LoanStatus.Returned || l.Status == LoanStatus.Lost).ToList();

            var totalUnpaidFines = fines.Where(f => f.Status == FineStatus.Unpaid).Sum(f => f.Amount);

            var memberDetailViewModel = new MemberDetailViewModel
            {
                MemberInfo = _mapper.Map<UserViewModel>(member),
                ActiveLoans = activeLoans,
                LoanHistory = loanHistory,
                Fines = fines,
                TotalUnpaidFines = totalUnpaidFines
            };

            return View(memberDetailViewModel);
        }

        [HttpPost]
        public IActionResult MarkReturned(Guid id)
        {
            var loan = _loanService.GetLoanDetails(id);
            if (loan != null)
            {
                loan.Status = LoanStatus.Returned;
                loan.ReturnDate = DateTime.UtcNow;
                _loanService.UpdateLoan(loan);
                return RedirectToAction("Details", new { id = loan.UserId });
            }
            return NotFound();
        }

        [HttpPost]
        public IActionResult MarkLost(Guid id)
        {
            var loan = _loanService.GetLoanDetails(id);
            if (loan != null)
            {
                loan.Status = LoanStatus.Lost;
                _loanService.UpdateLoan(loan);
                return RedirectToAction("Details", new { id = loan.UserId });
            }
            return NotFound();
        }

        [HttpPost]
        public IActionResult ClearFines(Guid id)
        {
            var unpaidFines = _fineService.GetFinesByUserId(id, FineStatus.Unpaid);
            foreach (var fine in unpaidFines)
            {
                fine.Status = FineStatus.Paid;
                fine.PaidAt = DateTime.UtcNow;
                _fineService.UpdateFine(fine);
            }
            return RedirectToAction("Details", new { id });
        }
    }
}
