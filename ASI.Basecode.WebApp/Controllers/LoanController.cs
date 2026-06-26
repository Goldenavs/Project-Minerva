using ASI.Basecode.Resources.Constants;
using ASI.Basecode.Services.Interfaces;
using ASI.Basecode.Services.ServiceModels;
using ASI.Basecode.WebApp.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;

namespace ASI.Basecode.WebApp.Controllers
{
    public class LoanController : Controller
    {
        private readonly ILoanService _loanService;

        public LoanController(ILoanService loanService)
        {
            _loanService = loanService;
        }

        public IActionResult Index()
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdString) || !Guid.TryParse(userIdString, out Guid userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var allLoans = _loanService.GetLoansByUserId(userId) ?? new List<LoanViewModel>();

            var viewModel = new MemberLoansViewModel
            {
                CurrentLoans = allLoans.Where(l => l.Status != Enums.LoanStatus.Returned).ToList(),
                LoanHistory = allLoans.Where(l => l.Status == Enums.LoanStatus.Returned).ToList()
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Renew(Guid loanId)
        {
            var loan = _loanService.GetLoanDetails(loanId);

            if (loan != null)
            {
                loan.RenewalCount += 1;
                loan.DueDate = loan.DueDate.AddDays(7);

                _loanService.UpdateLoan(loan);

                TempData["SuccessMessage"] = "Loan renewed successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Could not find the loan record.";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Return(Guid loanId)
        {
            var loan = _loanService.GetLoanDetails(loanId);

            if (loan != null)
            {
                loan.Status = Enums.LoanStatus.Returned;
                loan.ReturnDate = DateTime.UtcNow;

                _loanService.UpdateLoan(loan);

                TempData["SuccessMessage"] = "Book returned successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Could not find the loan record.";
            }

            return RedirectToAction("Index");
        }
    }
}