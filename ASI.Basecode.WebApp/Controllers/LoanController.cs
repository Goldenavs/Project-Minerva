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
        private readonly ISystemSettingsService _systemSettingsService;
        private readonly IFineService _fineService;

        public LoanController(ILoanService loanService, ISystemSettingsService systemSettingsService, IFineService fineService)
        {
            _loanService = loanService;
            _systemSettingsService = systemSettingsService;
            _fineService = fineService;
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

            var loan = _loanService.GetLoanDetails(loanId);
            if (loan == null)
            {
                TempData["ErrorMessage"] = "Could not find the loan record.";
                return RedirectToAction("Index");
            }

            // Verify the loan belongs to the current user
            if (loan.UserId != userId)
            {
                return Unauthorized();
            }

            // Check for unpaid fines — cannot renew with pending fines
            var unpaidFines = _fineService.GetFinesByUserId(userId, Enums.FineStatus.Unpaid);
            if (unpaidFines.Any())
            {
                TempData["ErrorMessage"] = "You cannot renew loans while you have unpaid fines.";
                return RedirectToAction("Index");
            }

            // Check if loan is overdue — cannot renew an overdue loan
            if (loan.Status == Enums.LoanStatus.Overdue || loan.DueDate.Date < DateTime.UtcNow.Date)
            {
                TempData["ErrorMessage"] = "You cannot renew an overdue loan. Please contact the librarian.";
                return RedirectToAction("Index");
            }

            // Check if it is the last day of the loan — renewal is only allowed on the due date
            if (loan.DueDate.Date != DateTime.UtcNow.Date)
            {
                TempData["ErrorMessage"] = $"You can only renew on the last day of your loan ({loan.DueDate:MMMM dd, yyyy}).";
                return RedirectToAction("Index");
            }

            // Check renewal limit from system settings
            var systemSettings = _systemSettingsService.GetSystemSettings();
            if (loan.RenewalCount >= systemSettings.MaxRenewals)
            {
                TempData["ErrorMessage"] = $"Maximum renewal limit ({systemSettings.MaxRenewals}) reached for this loan.";
                return RedirectToAction("Index");
            }

            // Apply renewal using StandardLoanDays from system settings
            loan.RenewalCount += 1;
            loan.DueDate = loan.DueDate.AddDays(systemSettings.StandardLoanDays);

            _loanService.UpdateLoan(loan);

            TempData["SuccessMessage"] = "Loan renewed successfully.";
            return RedirectToAction("Index");
        }

        // NOTE: Return action intentionally removed.
        // Only admins can mark books as returned (via AdminMemberController.MarkReturned).
    }
}