using ASI.Basecode.Resources.Constants;
using ASI.Basecode.Services.Interfaces;
using ASI.Basecode.Services.ServiceModels;
using ASI.Basecode.WebApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;

namespace ASI.Basecode.WebApp.Controllers
{
    [Authorize]
    public class LoanController : Controller
    {
        private readonly ILoanService _loanService;

        public LoanController(ILoanService loanService)
        {
            _loanService = loanService;
        }

        public IActionResult Index(string tab = "Current", string filter = "All", int page = 1)
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdString) || !Guid.TryParse(userIdString, out Guid userId))
            {
                return RedirectToAction("Login", "Account");
            }

            int pageSize = 10;
            var (loans, totalCount) = _loanService.GetLoansByUserIdPaginated(userId, tab, filter, page, pageSize);
            var (currentCount, historyCount) = _loanService.GetLoanCountsByUserId(userId);

            var viewModel = new MemberLoansViewModel
            {
                ActiveTab = tab,
                ActiveFilter = filter,
                TotalCurrentLoansCount = currentCount,
                TotalHistoryLoansCount = historyCount,
                Pagination = new Models.Shared.PaginationMeta
                {
                    CurrentPage = page,
                    ItemsPerPage = pageSize,
                    TotalItems = totalCount,
                    TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
                }
            };

            if (tab.Equals("Current", StringComparison.OrdinalIgnoreCase))
            {
                viewModel.CurrentLoans = loans;
            }
            else
            {
                viewModel.LoanHistory = loans;
            }

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Renew(Guid loanId)
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdString) || !Guid.TryParse(userIdString, out Guid userId))
            {
                return Unauthorized();
            }

            var result = _loanService.RenewLoan(loanId, userId);
            
            if (result.Success)
            {
                TempData["SuccessMessage"] = "Loan renewed successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = result.ErrorMessage;
            }

            return RedirectToAction("Index");
        }

        // NOTE: Return action intentionally removed.
        // Only admins can mark books as returned (via AdminMemberController.MarkReturned).
    }
}