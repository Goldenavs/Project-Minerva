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

namespace ASI.Basecode.Services.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;
        private readonly IGenreRepository _genreRepository;
        private readonly IConfiguration _configuration;

        public BookService(IBookRepository bookRepository, IGenreRepository genreRepository, IConfiguration configuration)
        {
            _bookRepository = bookRepository;
            _genreRepository = genreRepository;
            _configuration = configuration;
        }

        public BookListViewModel GetBookList(string search, int? genreId, BookAvailabilityStatus? status, int page)
        {
            // Includes are required here to evaluate copies properly. Assuming the repo returns an IQueryable<Book>
            var books = _bookRepository.GetBooks().Include(b => b.Copies).Include(b => b.Genre).AsQueryable();
            
            if (!string.IsNullOrEmpty(search))
            {
                search = HttpUtility.UrlDecode(search).ToLower();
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

            var booksList = books.ToList();
            var bookViewModels = booksList.Select(b => new BookViewModel
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author,
                ISBN = b.ISBN,
                Edition = b.Edition,
                PublicationYear = b.PublicationYear,
                Genre = b.Genre?.Name,
                GenreId = b.GenreId,
                Price = b.ReplacementPrice,
                IsAvailable = b.Copies.Any(c => c.Status == BookStatus.Available && !c.IsDeleted),
                Quantity = b.Copies.Count(c => !c.IsDeleted),
                AvailableCopies = b.Copies.Count(c => c.Status == BookStatus.Available && !c.IsDeleted),
                Description = b.Description,
                Publisher = b.Publisher,
                CoverImageURL = b.CoverImageURL
            }).ToList();

            var genres = _genreRepository.GetGenres().ToList();

            var pageNumber = page < 1 ? 1 : page;
            var pageSize = int.Parse(_configuration["AppSettings:PageSize"] ?? "10");
            var totalPages = (int)Math.Ceiling(bookViewModels.Count / (double)pageSize);
            var pagedBooks = bookViewModels.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();

            return new BookListViewModel
            {
                Books = pagedBooks,
                CurrentPage = pageNumber,
                TotalPages = totalPages,
                TotalCount = bookViewModels.Count,
                PageSize = pageSize,
                Genres = genres.Select(g => new GenreViewModel
                {
                    Id = g.Id,
                    Name = g.Name
                }).ToList()
            };  
        }

        public AdminBookDetailViewModel GetBookDetails(int bookId)
        {
            var book = _bookRepository.GetBooks().Include(b => b.Copies).Include(b => b.Genre).FirstOrDefault(b => b.Id == bookId);
            if (book == null)
                return null;

            var totalCopies = book.Copies?.Count(c => !c.IsDeleted) ?? 0;
            var availableCopies = book.Copies?.Count(c => c.Status == BookStatus.Available && !c.IsDeleted) ?? 0;

            return new AdminBookDetailViewModel
            {
                Book = book,
                TotalCopies = totalCopies,
                AvailableCopies = availableCopies
            };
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
                    Genre = genre, // EF Core will map by reference if new or existing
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
