using ASI.Basecode.Services.Interfaces;
using ASI.Basecode.WebApp.Models;
using ASI.Basecode.WebApp.Models.Shared;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using static ASI.Basecode.Resources.Constants.Enums;

namespace ASI.Basecode.WebApp.Controllers
{
    public class CatalogController : Controller
    {
        private readonly IBookService _bookService;

        public CatalogController(IBookService bookService)
        {
            _bookService = bookService;
        }

        public IActionResult Index(string search, int? genreId, BookAvailabilityStatus? status, int page = 1)
        {
            var result = _bookService.GetBookList(search, genreId, status, page);

            var model = new MemberCatalogViewModel
            {
                SearchTerm = search,
                SelectedGenreId = genreId,
                Books = result.Books.Select(b => new BookCardItem
                {
                    BookId = b.Id,
                    Title = b.Title,
                    Author = b.Author,
                    Genre = b.Genre,
                    CoverImageURL = b.CoverImageURL,
                    IsAvailable = b.IsAvailable,
                    AvailableCopies = b.AvailableCopies,
                    TotalCopies = b.Quantity
                }).ToList(),
                Pagination = new PaginationMeta
                {
                    CurrentPage = result.CurrentPage,
                    TotalPages = result.TotalPages,
                    TotalItems = result.TotalCount,
                    ItemsPerPage = result.PageSize
                }
            };

            return View(model);
        }

        public IActionResult Details(int id)
        {
            return View();
        }
    }
}