using System;
using Microsoft.AspNetCore.Mvc;
using ASI.Basecode.Services.Interfaces;
using ASI.Basecode.WebApp.Models.AdminBook;
using ASI.Basecode.WebApp.Models.Shared;
using System.Linq;
using ASI.Basecode.Resources.Constants;

namespace ASI.Basecode.WebApp.Controllers
{
    public class AdminBookController : Controller
    {
        private readonly IBookService _bookService;
        private readonly IGenreService _genreService;
        private readonly Microsoft.AspNetCore.Hosting.IWebHostEnvironment _env;

        public AdminBookController(IBookService bookService, IGenreService genreService, Microsoft.AspNetCore.Hosting.IWebHostEnvironment env)
        {
            _bookService = bookService;
            _genreService = genreService;
            _env = env;
        }

        public IActionResult Index(string searchQuery, int? genreFilterId, Enums.BookAvailabilityStatus? statusFilter, int page = 1)
        {
            var serviceModel = _bookService.GetBookList(searchQuery, genreFilterId, statusFilter, page);

            var viewModel = new BookListViewModel
            {
                Books = serviceModel.Books.Select(b => new BookSummaryItem
                {
                    BookId = b.Id,
                    Title = b.Title,
                    Author = b.Author,
                    Genre = b.Genre,
                    ISBN = b.ISBN,
                    TotalCopies = b.Quantity,
                    AvailableCopies = b.AvailableCopies
                }).ToList(),
                SearchQuery = searchQuery,
                GenreFilterId = genreFilterId,
                StatusFilter = statusFilter,
                GenreOptions = serviceModel.Genres.Select(g => new ASI.Basecode.WebApp.Models.SelectListItem 
                { 
                    Value = g.Id.ToString(), 
                    Label = g.Name 
                }).ToList(),
                Pagination = new PaginationMeta
                {
                    CurrentPage = serviceModel.CurrentPage,
                    TotalPages = serviceModel.TotalPages,
                    TotalItems = serviceModel.TotalCount,
                    ItemsPerPage = serviceModel.PageSize
                }
            };

            return View(viewModel);
        }

        public IActionResult Details(int id)
        {
            var serviceModel = _bookService.GetBookDetails(id);
            if (serviceModel == null || serviceModel.Book == null)
            {
                return NotFound();
            }

            var book = serviceModel.Book;
            
            var viewModel = new AdminBookDetailViewModel
            {
                BookDetails = new ASI.Basecode.Services.ServiceModels.BookViewModel
                {
                    Id = book.Id,
                    Title = book.Title,
                    Author = book.Author,
                    ISBN = book.ISBN,
                    Edition = book.Edition,
                    Description = book.Description,
                    Publisher = book.Publisher,
                    PublicationYear = book.PublicationYear,
                    Price = book.ReplacementPrice,
                    CoverImageURL = book.CoverImageURL,
                    Genre = book.Genre?.Name,
                    GenreId = book.GenreId,
                    IsAvailable = book.Copies.Any(c => c.Status == Enums.BookStatus.Available && !c.IsDeleted),
                    Quantity = book.Copies.Count(c => !c.IsDeleted),
                    AvailableCopies = book.Copies.Count(c => c.Status == Enums.BookStatus.Available && !c.IsDeleted)
                },
                Copies = book.Copies.Select(c => new ASI.Basecode.Services.ServiceModels.BookCopyViewModel
                {
                    Id = c.Id,
                    BookId = c.BookId,
                    AccessionNumber = c.AccessionNumber,
                    Status = c.Status,
                    ConditionRemarks = c.ConditionRemarks
                }).ToList(),
                TotalCopies = serviceModel.TotalCopies,
                AvailableCopies = serviceModel.AvailableCopies
            };

            return View(viewModel);
        }

        public IActionResult Edit(int? id)
        {
            var viewModel = new EditBookViewModel
            {
                GenreOptions = _genreService.GetGenres().Select(g => new ASI.Basecode.WebApp.Models.SelectListItem 
                { 
                    Value = g.Id.ToString(), 
                    Label = g.Name 
                }).ToList()
            };

            if (id.HasValue)
            {
                var serviceModel = _bookService.GetBookDetails(id.Value);
                if (serviceModel == null || serviceModel.Book == null)
                {
                    return NotFound();
                }

                var book = serviceModel.Book;
                viewModel.Id = book.Id;
                viewModel.Title = book.Title;
                viewModel.Author = book.Author;
                viewModel.Description = book.Description;
                viewModel.ISBN = book.ISBN;
                viewModel.Edition = book.Edition;
                viewModel.Publisher = book.Publisher;
                viewModel.PublicationYear = book.PublicationYear ?? System.DateTime.Now.Year;
                viewModel.GenreId = book.GenreId;
                viewModel.CoverImageURL = book.CoverImageURL;
                viewModel.Price = book.ReplacementPrice;
            }

            return View(viewModel);
        }

        [HttpPost]
        public IActionResult Edit(EditBookViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.GenreOptions = _genreService.GetGenres().Select(g => new ASI.Basecode.WebApp.Models.SelectListItem 
                { 
                    Value = g.Id.ToString(), 
                    Label = g.Name 
                }).ToList();
                return View(model);
            }

            if (model.CoverImageFile != null && model.CoverImageFile.Length > 0)
            {
                var uploadsFolder = System.IO.Path.Combine(_env.WebRootPath, "images", "book-covers");
                if (!System.IO.Directory.Exists(uploadsFolder))
                {
                    System.IO.Directory.CreateDirectory(uploadsFolder);
                }

                var uniqueFileName = Guid.NewGuid().ToString() + System.IO.Path.GetExtension(model.CoverImageFile.FileName);
                var filePath = System.IO.Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new System.IO.FileStream(filePath, System.IO.FileMode.Create))
                {
                    model.CoverImageFile.CopyTo(fileStream);
                }

                model.CoverImageURL = "/images/book-covers/" + uniqueFileName;
            }

            var serviceModel = new ASI.Basecode.Services.ServiceModels.EditBookViewModel
            {
                BookId = model.Id ?? 0,
                Title = model.Title,
                Author = model.Author,
                ISBN = model.ISBN,
                Edition = model.Edition,
                GenreId = model.GenreId,
                PublicationYear = model.PublicationYear,
                Publisher = model.Publisher,
                CoverImageURL = model.CoverImageURL,
                Price = model.Price,
                Description = model.Description,
                InitialCopyCount = model.InitialCopyCount
            };

            try
            {
                if (model.Id.HasValue && model.Id.Value > 0)
                {
                    _bookService.UpdateBook(serviceModel);
                }
                else
                {
                    _bookService.CreateBook(serviceModel);
                }
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                // Handle error
                model.GenreOptions = _genreService.GetGenres().Select(g => new ASI.Basecode.WebApp.Models.SelectListItem 
                { 
                    Value = g.Id.ToString(), 
                    Label = g.Name 
                }).ToList();
                ModelState.AddModelError("", "An error occurred while saving the book.");
                return View(model);
            }
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            _bookService.DeleteBook(id);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult AddCopies(int bookId, int addCopiesCount)
        {
            if (addCopiesCount > 0)
            {
                _bookService.AddBookCopies(bookId, addCopiesCount);
            }
            return RedirectToAction("Details", new { id = bookId });
        }

        [HttpPost]
        public IActionResult ChangeCopyStatus(Guid copyId, int bookId, Enums.BookStatus status)
        {
            _bookService.UpdateBookCopyStatus(copyId, status);
            return RedirectToAction("Details", new { id = bookId });
        }

        [HttpPost]
        public IActionResult BulkImport(Microsoft.AspNetCore.Http.IFormFile file)
        {
            if (file != null && file.Length > 0)
            {
                try
                {
                    using (var stream = file.OpenReadStream())
                    {
                        _bookService.BulkImportBooks(stream);
                    }
                    TempData["SuccessMessage"] = "Books imported successfully.";
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = $"Error importing books: {ex.Message}";
                }
            }
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult ExportCsv(string searchQuery, int? genreFilterId, Enums.BookAvailabilityStatus? statusFilter)
        {
            try
            {
                var fileBytes = _bookService.ExportBooksCsv(searchQuery, genreFilterId, statusFilter);
                var fileName = $"BookInventory_{DateTime.UtcNow:yyyyMMddHHmmss}.csv";
                return File(fileBytes, "text/csv", fileName);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error exporting books: {ex.Message}";
                return RedirectToAction("Index");
            }
        }
    }
}
