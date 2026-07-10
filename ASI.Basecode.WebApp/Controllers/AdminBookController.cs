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
        private readonly IAdminLogService _adminLogService;

        public AdminBookController(IBookService bookService, IGenreService genreService, Microsoft.AspNetCore.Hosting.IWebHostEnvironment env, IAdminLogService adminLogService)
        {
            _bookService = bookService;
            _genreService = genreService;
            _env = env;
            _adminLogService = adminLogService;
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

        public IActionResult Details(int id, int page = 1)
        {
            // Note: _configuration is not injected here directly? Wait, I saw _env in the constructor. Let's use a hardcoded 10 or try to get it.
            // Ah, wait, in Index it used _bookService.GetBookList which handles PageSize. Here we can pass 10.
            int pageSize = 10;
            var serviceModel = _bookService.GetBookDetails(id, page, pageSize);
            if (serviceModel == null || serviceModel.Book == null)
            {
                return NotFound();
            }

            var viewModel = new AdminBookDetailViewModel
            {
                BookDetails = serviceModel.Book,
                Copies = serviceModel.Copies,
                TotalCopies = serviceModel.TotalCopies,
                AvailableCopies = serviceModel.AvailableCopies,
                Pagination = new PaginationMeta
                {
                    CurrentPage = page,
                    TotalPages = (int)Math.Ceiling(serviceModel.TotalCopies / (double)pageSize),
                    TotalItems = serviceModel.TotalCopies,
                    ItemsPerPage = pageSize,
                    PageParameterName = "page"
                }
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
                viewModel.Price = book.Price;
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
                    if (Guid.TryParse(User.FindFirst("UserId")?.Value, out var adminId))
                    {
                        _adminLogService.LogAction(adminId, Enums.AdminAction.BookUpdated, model.Title, model.Id.Value.ToString());
                    }
                }
                else
                {
                    _bookService.CreateBook(serviceModel);
                    if (Guid.TryParse(User.FindFirst("UserId")?.Value, out var adminId))
                    {
                        _adminLogService.LogAction(adminId, Enums.AdminAction.BookCreated, model.Title, "N/A");
                    }
                }
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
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
            var bookTitle = _bookService.GetBookDetails(id)?.Book?.Title ?? "Unknown Book";
            var result = _bookService.DeleteBook(id);
            
            if (result.Success)
            {
                if (Guid.TryParse(User.FindFirst("UserId")?.Value, out var adminId))
                {
                    _adminLogService.LogAction(adminId, Enums.AdminAction.BookDeleted, bookTitle, id.ToString());
                }
                TempData["SuccessMessage"] = "Book deleted successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = result.ErrorMessage;
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Discontinue(int id)
        {
            var bookTitle = _bookService.GetBookDetails(id)?.Book?.Title ?? "Unknown Book";
            var result = _bookService.DiscontinueBook(id);

            if (result.Success)
            {
                if (Guid.TryParse(User.FindFirst("UserId")?.Value, out var adminId))
                {
                    _adminLogService.LogAction(adminId, Enums.AdminAction.BookStatusChanged, $"{bookTitle} (Discontinued)", id.ToString());
                }
                TempData["SuccessMessage"] = "Book copies successfully marked as Discontinued.";
            }
            else
            {
                TempData["ErrorMessage"] = result.ErrorMessage;
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult AddCopies(int bookId, int addCopiesCount)
        {
            if (addCopiesCount > 0)
            {
                var bookTitle = _bookService.GetBookDetails(bookId)?.Book?.Title ?? "Unknown Book";
                _bookService.AddBookCopies(bookId, addCopiesCount);
                if (Guid.TryParse(User.FindFirst("UserId")?.Value, out var adminId))
                {
                    _adminLogService.LogAction(adminId, Enums.AdminAction.CopiesAdded, $"{bookTitle} ({addCopiesCount} copies)", bookId.ToString());
                }
            }
            return RedirectToAction("Details", new { id = bookId });
        }

        [HttpPost]
        public IActionResult ChangeCopyStatus(Guid copyId, int bookId, Enums.BookStatus status)
        {
            var bookTitle = _bookService.GetBookDetails(bookId)?.Book?.Title ?? "Unknown Book";
            var result = _bookService.UpdateBookCopyStatus(copyId, status);
            
            if (result.Success)
            {
                if (Guid.TryParse(User.FindFirst("UserId")?.Value, out var adminId))
                {
                    _adminLogService.LogAction(adminId, Enums.AdminAction.BookStatusChanged, bookTitle, copyId.ToString());
                }
                TempData["SuccessMessage"] = "Copy status updated successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = result.ErrorMessage;
            }
            return RedirectToAction("Details", new { id = bookId });
        }

        [HttpPost]
        public IActionResult UpdateConditionRemarks(Guid copyId, int bookId, string conditionRemarks)
        {
            _bookService.UpdateBookCopyRemarks(copyId, conditionRemarks);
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
                    if (Guid.TryParse(User.FindFirst("UserId")?.Value, out var adminId))
                    {
                        _adminLogService.LogAction(adminId, Enums.AdminAction.BulkBooksImported, file.FileName, "N/A");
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
                if (Guid.TryParse(User.FindFirst("UserId")?.Value, out var adminId))
                {
                    _adminLogService.LogAction(adminId, Enums.AdminAction.CatalogExported, fileName, "N/A");
                }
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
