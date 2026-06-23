using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using ASI.Basecode.WebApp.Models.AdminMember;
using ASI.Basecode.Services.ServiceModels;
using ASI.Basecode.Services.Interfaces;
using ASI.Basecode.WebApp.Models.Shared;
using AutoMapper;
using Microsoft.Extensions.Configuration;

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
        
        public IActionResult Index(string search = null, string statusFilter = null, int page = 1)
        {
            int pageSize = _configuration.GetValue<int>("AppSettings:PageSize", 10);
            var result = _userService.GetMembers(search, statusFilter, page, pageSize);
            
            var memberListViewModel = new MemberListViewModel
            {
                Members = result.Data.ToList(),
                SearchQuery = search,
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
            var fines = _fineService.GetFinesByUserId(id);

            var activeLoans = loans.Where(l => l.Status == ASI.Basecode.Resources.Constants.Enums.LoanStatus.Active || l.Status == ASI.Basecode.Resources.Constants.Enums.LoanStatus.Overdue).ToList();
            var loanHistory = loans.Where(l => l.Status == ASI.Basecode.Resources.Constants.Enums.LoanStatus.Returned || l.Status == ASI.Basecode.Resources.Constants.Enums.LoanStatus.Lost).ToList();

            var totalUnpaidFines = fines.Where(f => f.Status == ASI.Basecode.Resources.Constants.Enums.FineStatus.Unpaid).Sum(f => f.Amount);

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
    }
}
