using ASI.Basecode.Resources.Constants;
using ASI.Basecode.Services.Interfaces;
using ASI.Basecode.Services.ServiceModels;
using ASI.Basecode.WebApp.Models;
using ASI.Basecode.WebApp.Models.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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

        public CatalogController(IBookService bookService)
        {
            _bookService = bookService;
        }

        // GET: /Catalog
        [HttpGet]
        public IActionResult Index(string search, int? genreId, int page = 1)
        {
            // Debug: Check if the value is null or empty here
            System.Diagnostics.Debug.WriteLine("Search term received: " + search);

            var catalogData = _bookService.GetBookList(search, genreId, null, page);
            // ...
        var viewModel = new MemberCatalogViewModel
            {
                Books = catalogData.Books,
                Genres = catalogData.Genres,
                Pagination = new PaginationMeta // Use your actual class name
                {
                    CurrentPage = catalogData.CurrentPage,
                    TotalPages = catalogData.TotalPages
                }
            };

            // Keep the values in the view so the dropdown stays selected
            ViewBag.SelectedGenreId = genreId;
            ViewBag.CurrentSearch = search;

            return View(viewModel);
        }

        // GET: /Catalog/Details/{id}
        [HttpGet]
        public IActionResult Details(int id)
        {
            // 1. Fetch details from service
            var adminBookDetail = _bookService.GetBookDetails(id);

            if (adminBookDetail == null)
            {
                return NotFound();
            }

            // 2. Map the data to your View Model
            var memberDetailModel = new MemberBookDetailViewModel
            {
                Book = adminBookDetail.Book,
                Reviews = adminBookDetail.Reviews,
                AvailableCopies = adminBookDetail.AvailableCopies,
                TotalCopies = adminBookDetail.TotalCopies
            };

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
                    Book = adminBookDetail.Book,
                    Reviews = adminBookDetail.Reviews,
                    AvailableCopies = adminBookDetail.AvailableCopies,
                    TotalCopies = adminBookDetail.TotalCopies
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

            bool isSuccess = _bookService.BorrowBook(bookId, loggedInUserId);

            if (!isSuccess)
            {
                // Set the error message for the UI to display
                TempData["ErrorMessage"] = "Sorry, this book is currently out of stock or unavailable.";
                return RedirectToAction(nameof(Details), new { id = bookId });
            }

            TempData["SuccessMessage"] = "Book successfully borrowed! Enjoy your read.";

            // Redirect back to details page for now. 
            // Once you create the "MyLoans" view, you can change this to:
            // return RedirectToAction("MyLoans", "Catalog");
            return RedirectToAction(nameof(Details), new { id = bookId });
        }
    }
}