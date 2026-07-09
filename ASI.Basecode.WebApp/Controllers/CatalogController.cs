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
using System.Threading.Tasks;
using System.Collections.Generic;
using ASI.Basecode.Services.Helpers;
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
        private readonly IUserService _userService;
        private readonly IEmailService _emailService;

        public CatalogController(
            IBookService bookService, 
            ILoanService loanService, 
            ISystemSettingsService systemSettingsService, 
            IFineService fineService, 
            IConfiguration configuration,
            IUserService userService,
            IEmailService emailService)
        {
            _bookService = bookService;
            _loanService = loanService;
            _systemSettingsService = systemSettingsService;
            _fineService = fineService;
            _configuration = configuration;
            _userService = userService;
            _emailService = emailService;
        }

        // GET: /Catalog
        [HttpGet]
        public IActionResult Index(string search, int? genreId, int page = 1)
        {
            int pageSize = int.TryParse(_configuration["AppSettings:CatalogPageSize"], out int parsedSize) ? parsedSize : 20;

            var catalogData = _bookService.GetBookList(search, genreId, null, page, pageSize);

            int? loansAvailable = null;
            string borrowRestrictionReason = null;
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!string.IsNullOrEmpty(userIdClaim) && Guid.TryParse(userIdClaim, out Guid loggedInUserId))
            {
                var systemSettings = _systemSettingsService.GetSystemSettings();
                var activeLoans = _loanService.GetLoansByUserId(loggedInUserId, LoanStatus.Active);
                var overdueLoans = _loanService.GetLoansByUserId(loggedInUserId, LoanStatus.Overdue);
                var unpaidFines = _fineService.GetFinesByUserId(loggedInUserId, FineStatus.Unpaid);

                if (unpaidFines.Any())
                {
                    borrowRestrictionReason = "You have unpaid fines.";
                    loansAvailable = 0;
                }
                else if (overdueLoans.Any())
                {
                    borrowRestrictionReason = "You have overdue loans.";
                    loansAvailable = 0;
                }
                else if (activeLoans.Count >= systemSettings.MaxLoanLimit)
                {
                    borrowRestrictionReason = "You have reached your maximum active loan limit.";
                    loansAvailable = 0;
                }
                else
                {
                    loansAvailable = Math.Max(0, systemSettings.MaxLoanLimit - activeLoans.Count);
                }
            }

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
                    AverageRating = 0, // Not fully implemented yet
                    EarliestReturnDate = b.EarliestReturnDate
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
                },
                LoansAvailable = loansAvailable,
                BorrowRestrictionReason = borrowRestrictionReason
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
                BorrowRestrictionReason = null,
                TotalReviewCount = adminBookDetail.TotalReviewCount,
                AverageRating = adminBookDetail.AverageRating
            };

            if (!isAvailable)
            {
                memberDetailModel.EarliestReturnDate = _loanService.GetEarliestReturnDateByBookId(id);
            }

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
                    memberDetailModel.LoansAvailable = 0;
                }
                else if (overdueLoans.Any())
                {
                    memberDetailModel.BorrowRestrictionReason = "You have overdue loans.";
                    memberDetailModel.LoansAvailable = 0;
                }
                else if (activeLoans.Count >= systemSettings.MaxLoanLimit)
                {
                    memberDetailModel.BorrowRestrictionReason = "You have reached your maximum active loan limit.";
                    memberDetailModel.LoansAvailable = 0;
                }
                else
                {
                    memberDetailModel.LoansAvailable = Math.Max(0, systemSettings.MaxLoanLimit - activeLoans.Count);
                }

                memberDetailModel.UserReview = _bookService.GetReviewByUserAndBook(loggedInUserId, id);
                memberDetailModel.HasBorrowedBook = _loanService.HasUserBorrowedBook(loggedInUserId, id);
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

            if (!_loanService.HasUserBorrowedBook(loggedInUserId, model.BookId))
            {
                TempData["ErrorMessage"] = "You can only review books you have borrowed.";
                return RedirectToAction(nameof(Details), new { id = model.BookId });
            }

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
                    IsAvailable = adminBookDetail.AvailableCopies > 0,
                    UserReview = _bookService.GetReviewByUserAndBook(loggedInUserId, model.BookId)
                };

                return View("Details", memberDetailModel);
            }

            var existingReview = _bookService.GetReviewByUserAndBook(loggedInUserId, model.BookId);
            if (existingReview != null)
            {
                model.Id = existingReview.Id;
                _bookService.UpdateReview(model);
            }
            else
            {
                model.CreatedAt = DateTime.UtcNow;
                _bookService.AddBookReview(model);
            }

            return RedirectToAction(nameof(Details), new { id = model.BookId });
        }

        [HttpGet]
        public IActionResult GetReviewsPartial(int bookId, int skip, int take = 5)
        {
            var reviews = _bookService.GetBookReviews(bookId, skip, take);
            return PartialView("~/Views/Shared/Components/ReviewList/_ReviewCardsPartial.cshtml", reviews);
        }

        // POST: /Catalog/Borrow
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Borrow(int bookId)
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

            // --- EMAIL NOTIFICATION logic ---
            var user = _userService.GetUserById(loggedInUserId);
            if (user != null && !string.IsNullOrEmpty(user.Email))
            {
                var systemSettings = _systemSettingsService.GetSystemSettings();
                var dueDate = DateTime.UtcNow.AddDays(systemSettings.StandardLoanDays);
                var bookDetails = _bookService.GetBookDetails(bookId);
                var bookTitle = bookDetails?.Book?.Title ?? "N/A";

                var details = new Dictionary<string, string>
                {
                    { "Book Title", bookTitle },
                    { "Borrow Date", DateTime.UtcNow.ToString("MMMM dd, yyyy") },
                    { "Due Date", dueDate.ToString("MMMM dd, yyyy") }
                };

                var emailBody = EmailTemplateHelper.GetStyledEmailTemplate(
                    "Book Borrowed Successfully",
                    "You have successfully borrowed a book. Please remember to return it on or before the due date to avoid fines.",
                    details
                );

                await _emailService.SendEmailAsync(user.Email, "Book Borrowed Successfully — Project Minerva", emailBody);
            }

            TempData["SuccessMessage"] = "Book successfully borrowed! Enjoy your read.";

            return RedirectToAction(nameof(Details), new { id = bookId });
        }
    }
}