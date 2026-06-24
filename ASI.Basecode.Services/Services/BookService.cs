using ASI.Basecode.Services.Interfaces;
using ASI.Basecode.Data.Interfaces;
using ASI.Basecode.Data.Models;
using ASI.Basecode.Services.ServiceModels;
using Microsoft.Extensions.Configuration;
using System.Web;
using System.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using static ASI.Basecode.Resources.Constants.Enums;
using Microsoft.EntityFrameworkCore;
using AutoMapper;

namespace ASI.Basecode.Services.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;
        private readonly IGenreRepository _genreRepository;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;

        public BookService(IBookRepository bookRepository, IGenreRepository genreRepository, IConfiguration configuration, IMapper mapper)
        {
            _bookRepository = bookRepository;
            _genreRepository = genreRepository;
            _configuration = configuration;
            _mapper = mapper;
        }

        public BookListViewModel GetBookList(string search, int? genreId, BookAvailabilityStatus? status, int page)
        {
            var booksQuery = _bookRepository.GetBooks().Include(b => b.Copies).Include(b => b.Genre).AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToLower().Trim(); // Trim whitespace too
                booksQuery = booksQuery.Where(b =>
                    (b.Title != null && b.Title.ToLower().Contains(search)) ||
                    (b.Author != null && b.Author.ToLower().Contains(search)) ||
                    (b.ISBN != null && b.ISBN.ToLower().Contains(search))
                );
            }
            if (genreId.HasValue) { booksQuery = booksQuery.Where(b => b.GenreId == genreId); }
            if (status.HasValue) { /* ... status filtering ... */ }

            // 2. Count total BEFORE pagination (to get accurate page numbers)
            var totalCount = booksQuery.Count();
            var pageSize = int.Parse(_configuration["AppSettings:PageSize"] ?? "10");
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            var pageNumber = page < 1 ? 1 : (page > totalPages && totalPages > 0 ? totalPages : page);

            // 3. Paginate the Queryable, THEN execute to list
            var pagedBooksList = booksQuery.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();

            // 4. Map to ViewModels
            var bookViewModels = _mapper.Map<List<BookViewModel>>(pagedBooksList);

            // 5. Populate AvailableCopies (Logic remains, but now only runs on the small page set)
            foreach (var vm in bookViewModels)
            {
                var bookEntity = pagedBooksList.FirstOrDefault(b => b.Id == vm.Id);
                if (bookEntity?.Copies != null)
                {
                    vm.AvailableCopies = bookEntity.Copies.Count(c => c.Status == BookStatus.Available && !c.IsDeleted);
                }
            }

            return new BookListViewModel
            {
                Books = bookViewModels,
                CurrentPage = pageNumber,
                TotalPages = totalPages,
                TotalCount = totalCount,
                PageSize = pageSize,
                Genres = _mapper.Map<List<GenreViewModel>>(_genreRepository.GetGenres().ToList())
            };
        }
        public AdminBookDetailViewModel GetBookDetails(int bookId)
        {
            var book = _bookRepository.GetBooks()
                .Include(b => b.Copies)
                .Include(b => b.Genre)
                .Include(b => b.Reviews)
                    .ThenInclude(r => r.Student) // Ensure Student is loaded!
                .FirstOrDefault(b => b.Id == bookId);

            if (book == null) return null;

            // Map manually to ensure UserFullName is captured from the Student object
            var reviewViewModels = book.Reviews?
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new ReviewViewModel
                {
                    Id = r.Id,
                    BookId = r.BookId,
                    // Grab the name from the linked Student entity
                    UserFullName = r.Student != null ? r.Student.FirstName : "Unknown",
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedAt = r.CreatedAt
                }).ToList() ?? new List<ReviewViewModel>();

            return new AdminBookDetailViewModel
            {
                Book = _mapper.Map<BookViewModel>(book),
                Copies = _mapper.Map<List<BookCopyViewModel>>(book.Copies),
                Reviews = reviewViewModels, // Use our manually mapped list
                TotalCopies = book.Copies?.Count(c => !c.IsDeleted) ?? 0,
                AvailableCopies = book.Copies?.Count(c => c.Status == BookStatus.Available && !c.IsDeleted) ?? 0
            };
        }

        public void AddBookReview(ReviewViewModel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            var reviewEntity = _mapper.Map<Review>(model);
            _bookRepository.AddReview(reviewEntity);
        }

        // --- NEW IMPLEMENTATION: BORROW BOOK TRANSACTION ---
        // --- NEW IMPLEMENTATION: BORROW BOOK TRANSACTION ---
        public bool BorrowBook(int bookId, Guid userId)
        {
            // 1. Fetch the book and include copies to check inventory status
            var book = _bookRepository.GetBooks()
                .Include(b => b.Copies)
                .FirstOrDefault(b => b.Id == bookId);

            if (book == null)
                return false;

            // 2. Select the first available copy that is not soft-deleted
            var availableCopy = book.Copies?
                .FirstOrDefault(c => c.Status == BookStatus.Available && !c.IsDeleted);

            if (availableCopy == null)
                return false; // Out of stock!

            // 3. Update the Book Copy status to Unavailable (since it is now checked out)
            availableCopy.Status = BookStatus.Unavailable;
            availableCopy.UpdatedAt = DateTime.UtcNow;

            // 4. Save state change using your existing repository structure
            _bookRepository.UpdateBookCopy(availableCopy);

            // Note: If you have a separate entity like a Loan log, you can also 
            // instantiate and add it here, setting its status to LoanStatus.Active!

            return true;
        }

        public void CreateBook(EditBookViewModel model)
        {
            var book = new Book
            {
                Title = model.Title,
                Author = model.Author,
                ISBN = model.ISBN,
                Edition = model.Edition,
                PublicationYear = model.PublicationYear,
                GenreId = model.GenreId,
                ReplacementPrice = model.Price,
                Description = model.Description,
                Publisher = model.Publisher,
                CoverImageURL = model.CoverImageURL,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsDeleted = false
            };

            _bookRepository.AddBook(book);

            if (model.InitialCopyCount > 0)
            {
                this.AddBookCopies(book.Id, model.InitialCopyCount);
            }
        }

        public void UpdateBook(EditBookViewModel model)
        {
            var book = _bookRepository.GetBookById(model.BookId);
            if (book == null)
                return;

            book.Title = model.Title;
            book.Author = model.Author;
            book.ISBN = model.ISBN;
            book.Edition = model.Edition;
            book.PublicationYear = model.PublicationYear;
            book.GenreId = model.GenreId;
            book.ReplacementPrice = model.Price;
            book.Description = model.Description;
            book.Publisher = model.Publisher;
            book.CoverImageURL = model.CoverImageURL;
            book.UpdatedAt = DateTime.UtcNow;

            _bookRepository.UpdateBook(book);

            if (model.InitialCopyCount > 0)
            {
                this.AddBookCopies(book.Id, model.InitialCopyCount);
            }
        }

        public void DeleteBook(int bookId)
        {
            var book = _bookRepository.GetBookById(bookId);
            if (book == null)
                return;

            _bookRepository.DeleteBook(book);
        }

        public void AddBookCopies(int bookId, int numberOfCopies)
        {
            var copies = new List<BookCopy>();
            for (int i = 0; i < numberOfCopies; i++)
            {
                copies.Add(new BookCopy
                {
                    BookId = bookId,
                    AccessionNumber = Guid.NewGuid().ToString().Substring(0, 8).ToUpper(),
                    Status = BookStatus.Available,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    IsDeleted = false
                });
            }
            _bookRepository.AddBookCopies(copies);
        }

        public void UpdateBookCopyStatus(Guid copyId, BookStatus status)
        {
            var copy = _bookRepository.GetBookCopyById(copyId);
            if (copy != null)
            {
                copy.Status = status;
                copy.UpdatedAt = DateTime.UtcNow;
                _bookRepository.UpdateBookCopy(copy);
            }
        }

        public void BulkImportBooks(Stream csvStream)
        {
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true,
                HeaderValidated = null,
                MissingFieldFound = null,
            };

            using var reader = new StreamReader(csvStream);
            using var csv = new CsvReader(reader, config);

            var records = csv.GetRecords<BookCsvRecord>().ToList();
            if (!records.Any()) return;

            var existingGenres = _genreRepository.GetGenres().ToList();
            var booksToAdd = new List<Book>();

            foreach (var record in records)
            {
                var genre = existingGenres.FirstOrDefault(g => g.Name.Equals(record.GenreName, StringComparison.OrdinalIgnoreCase));
                if (genre == null)
                {
                    genre = new Genre
                    {
                        Name = record.GenreName,
                        Description = $"{record.GenreName} books",
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    };
                    _genreRepository.AddGenre(genre);
                    existingGenres.Add(genre);
                }

                var book = new Book
                {
                    Title = record.Title,
                    Author = record.Author,
                    ISBN = record.ISBN,
                    Edition = record.Edition,
                    Publisher = record.Publisher,
                    PublicationYear = record.PublicationYear,
                    Description = record.Description,
                    ReplacementPrice = record.ReplacementPrice,
                    CoverImageURL = record.CoverImageURL,
                    Genre = genre,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    IsDeleted = false,
                    Copies = new List<BookCopy>()
                };

                int initialCopies = record.InitialCopyCount > 0 ? record.InitialCopyCount : 1;
                for (int i = 0; i < initialCopies; i++)
                {
                    book.Copies.Add(new BookCopy
                    {
                        AccessionNumber = Guid.NewGuid().ToString().Substring(0, 8).ToUpper(),
                        Status = BookStatus.Available,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        IsDeleted = false
                    });
                }

                booksToAdd.Add(book);
            }

            _bookRepository.AddBooks(booksToAdd);
        }

        public byte[] ExportBooksCsv(string search, int? genreId, BookAvailabilityStatus? status)
        {
            var books = _bookRepository.GetBooks().Include(b => b.Copies).Include(b => b.Genre).AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                search = System.Web.HttpUtility.UrlDecode(search).ToLower();
                books = books.Where(b => b.Title.ToLower().Contains(search) ||
                                         b.Author.ToLower().Contains(search) ||
                                         (b.ISBN != null && b.ISBN.Contains(search)));
            }

            if (genreId.HasValue)
            {
                books = books.Where(b => b.GenreId == genreId);
            }

            if (status.HasValue)
            {
                if (status.Value == BookAvailabilityStatus.Available)
                {
                    books = books.Where(b => b.Copies.Any(c => c.Status == BookStatus.Available && !c.IsDeleted));
                }
                else if (status.Value == BookAvailabilityStatus.AllBorrowed)
                {
                    books = books.Where(b => b.Copies.Any(c => !c.IsDeleted) &&
                                             b.Copies.Where(c => !c.IsDeleted).All(c => c.Status != BookStatus.Available));
                }
                else if (status.Value == BookAvailabilityStatus.Discontinued)
                {
                    books = books.Where(b => b.Copies.Any(c => !c.IsDeleted) &&
                                             b.Copies.Where(c => !c.IsDeleted).All(c => c.Status == BookStatus.Discontinued));
                }
            }

            var exportRecords = books.ToList().Select(b => new BookExportCsvRecord
            {
                Title = b.Title,
                Author = b.Author,
                ISBN = b.ISBN,
                Edition = b.Edition,
                Publisher = b.Publisher,
                PublicationYear = b.PublicationYear,
                Description = b.Description,
                ReplacementPrice = b.ReplacementPrice,
                GenreName = b.Genre?.Name,
                CoverImageURL = b.CoverImageURL,
                TotalQuantity = b.Copies.Count(c => !c.IsDeleted),
                AvailableQuantity = b.Copies.Count(c => c.Status == BookStatus.Available && !c.IsDeleted)
            }).ToList();

            using var memoryStream = new MemoryStream();
            using var writer = new StreamWriter(memoryStream);
            using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);

            csv.WriteRecords(exportRecords);
            writer.Flush();
            return memoryStream.ToArray();
        }
    }
}