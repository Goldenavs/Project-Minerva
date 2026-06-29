using ASI.Basecode.Resources.Constants;
using ASI.Basecode.Services.Interfaces;
using ASI.Basecode.Services.ServiceModels;
using ASI.Basecode.WebApp.Models;
using ASI.Basecode.WebApp.Models.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Linq;
using System.Security.Claims; // Required for User Identity
using static ASI.Basecode.Resources.Constants.Enums;

namespace ASI.Basecode.WebApp.Controllers
{
    [Authorize]
    public class CatalogController : Controller
    {
        private readonly IBookService _bookService;
        private readonly ILoanService _loanService;
        private readonly ISystemSettingsService _systemSettingsService;
        private readonly IFineService _fineService;
        private readonly IConfiguration _configuration;

        public CatalogController(IBookService bookService, ILoanService loanService, ISystemSettingsService systemSettingsService, IFineService fineService, IConfiguration configuration)
        {
            _bookService = bookService;
            _loanService = loanService;
            _systemSettingsService = systemSettingsService;
            _fineService = fineService;
            _configuration = configuration;
        }

        // GET: /Catalog
        [HttpGet]
        public IActionResult Index(string search, int? genreId, int page = 1)
        {
            int pageSize = int.TryParse(_configuration["AppSettings:CatalogPageSize"], out int parsedSize) ? parsedSize : 20;

            var catalogData = _bookService.GetBookList(search, genreId, null, page, pageSize);

            var viewModel = new MemberCatalogViewModel
            {
                Books = catalogData.Books.Select(b => new BookCardItem
                {
                    BookId = b.Id,
                    Title = b.Title,
                    Author = b.Author,
                    CoverImageURL = b.CoverImageURL,
                    TotalCopies = b.Quantity,
                    AvailableCopies = b.AvailableCopies,
                    AverageRating = 0 // Not fully implemented yet
                }).ToList(),
                Genres = catalogData.Genres,
                SearchQuery = search,
                ActiveGenreId = genreId,
                Pagination = new PaginationMeta
                {
                    CurrentPage = catalogData.CurrentPage,
                    TotalPages = catalogData.TotalPages,
                    TotalItems = catalogData.TotalCount,
                    ItemsPerPage = catalogData.PageSize
                }
            };

            return View(viewModel);
        }

        // GET: /Catalog/Details/{id}
        [HttpGet]
        public IActionResult Details(int id)
        {
            var adminBookDetail = _bookService.GetBookDetails(id);

            if (adminBookDetail == null)
            {
                return NotFound();
            }

            var isAvailable = adminBookDetail.AvailableCopies > 0;

            var memberDetailModel = new MemberBookDetailViewModel
            {
                BookDetails = adminBookDetail.Book,
                Reviews = adminBookDetail.Reviews,
                AvailableCopies = adminBookDetail.AvailableCopies,
                TotalCopies = adminBookDetail.TotalCopies,
                IsAvailable = isAvailable,
                BorrowRestrictionReason = null
            };

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!string.IsNullOrEmpty(userIdClaim) && Guid.TryParse(userIdClaim, out Guid loggedInUserId))
            {
                var systemSettings = _systemSettingsService.GetSystemSettings();
                var activeLoans = _loanService.GetLoansByUserId(loggedInUserId, LoanStatus.Active);
                var overdueLoans = _loanService.GetLoansByUserId(loggedInUserId, LoanStatus.Overdue);
                var unpaidFines = _fineService.GetFinesByUserId(loggedInUserId, FineStatus.Unpaid);
                
                if (unpaidFines.Any())
                {
                    memberDetailModel.BorrowRestrictionReason = "You have unpaid fines.";
                }
                else if (overdueLoans.Any())
                {
                    memberDetailModel.BorrowRestrictionReason = "You have overdue loans.";
                }
                else if (activeLoans.Count >= systemSettings.MaxLoanLimit)
                {
                    memberDetailModel.BorrowRestrictionReason = "You have reached your maximum active loan limit.";
                }
            }

            return View(memberDetailModel);
        }

        // POST: /Catalog/AddReview
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddReview(ReviewViewModel model)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out Guid loggedInUserId))
            {
                return Unauthorized();
            }

            model.UserId = loggedInUserId;
            model.CreatedAt = DateTime.UtcNow;

            if (!ModelState.IsValid)
            {
                var adminBookDetail = _bookService.GetBookDetails(model.BookId);
                if (adminBookDetail == null) return NotFound();

                var memberDetailModel = new MemberBookDetailViewModel
                {
                    BookDetails = adminBookDetail.Book,
                    Reviews = adminBookDetail.Reviews,
                    AvailableCopies = adminBookDetail.AvailableCopies,
                    TotalCopies = adminBookDetail.TotalCopies,
                    IsAvailable = adminBookDetail.AvailableCopies > 0
                };

                return View("Details", memberDetailModel);
            }

            _bookService.AddBookReview(model);
            return RedirectToAction(nameof(Details), new { id = model.BookId });
        }

        // POST: /Catalog/Borrow
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Borrow(int bookId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out Guid loggedInUserId))
            {
                return Unauthorized();
            }

            var borrowResult = _bookService.BorrowBook(bookId, loggedInUserId);

            if (!borrowResult.Success)
            {
                TempData["ErrorMessage"] = borrowResult.ErrorMessage ?? "Sorry, this book is currently out of stock, or you have reached your loan limit.";
                return RedirectToAction(nameof(Details), new { id = bookId });
            }

            TempData["SuccessMessage"] = "Book successfully borrowed! Enjoy your read.";

            return RedirectToAction(nameof(Details), new { id = bookId });
        }
    }
}