using ASI.Basecode.Data.Interfaces;
using ASI.Basecode.Data.Models;
using ASI.Basecode.Services.Interfaces;
using ASI.Basecode.Services.ServiceModels;
using AutoMapper;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using NuGet.Protocol.Core.Types;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using static ASI.Basecode.Resources.Constants.Enums;

namespace ASI.Basecode.Services.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;
        private readonly IGenreRepository _genreRepository;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
        private readonly ILoanService _loanService;
        private readonly ISystemSettingsService _systemSettingsService;
        private readonly IFineService _fineService;
        private readonly IUserRepository _userRepository;

        public BookService(IBookRepository bookRepository, IGenreRepository genreRepository, IConfiguration configuration, IMapper mapper, ILoanService loanService, ISystemSettingsService systemSettingsService, IFineService fineService, IUserRepository userRepository)
        {
            _bookRepository = bookRepository;
            _genreRepository = genreRepository;
            _configuration = configuration;
            _mapper = mapper;
            _loanService = loanService;
            _systemSettingsService = systemSettingsService;
            _fineService = fineService;
            _userRepository = userRepository;
        }

        public BookListViewModel GetBookList(string search, int? genreId, BookAvailabilityStatus? status, int page, int? pageSize = null)
        {
            var booksQuery = _bookRepository.GetBooks().Include(b => b.Copies).Include(b => b.Genre).AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                search = HttpUtility.UrlDecode(search).ToLower().Trim();
                booksQuery = booksQuery.Where(b =>
                    (b.Title != null && b.Title.ToLower().Contains(search)) ||
                    (b.Author != null && b.Author.ToLower().Contains(search)) ||
                    (b.ISBN != null && b.ISBN.ToLower().Contains(search))
                );
            }
            if (genreId.HasValue) { booksQuery = booksQuery.Where(b => b.GenreId == genreId); }
            if (status.HasValue)
            {
                if (status.Value == BookAvailabilityStatus.Available)
                {
                    booksQuery = booksQuery.Where(b => b.Copies.Any(c => c.Status == BookStatus.Available && !c.IsDeleted));
                }
                else if (status.Value == BookAvailabilityStatus.AllBorrowed)
                {
                    booksQuery = booksQuery.Where(b => b.Copies.Any(c => !c.IsDeleted) &&
                                             b.Copies.Where(c => !c.IsDeleted).All(c => c.Status == BookStatus.Borrowed));
                }
                else if (status.Value == BookAvailabilityStatus.Unavailable)
                {
                    booksQuery = booksQuery.Where(b => b.Copies.Any(c => !c.IsDeleted) &&
                                             b.Copies.Where(c => !c.IsDeleted).All(c => c.Status != BookStatus.Available));
                }
                else if (status.Value == BookAvailabilityStatus.Discontinued)
                {
                    booksQuery = booksQuery.Where(b => b.Copies.Any(c => !c.IsDeleted) &&
                                             b.Copies.Where(c => !c.IsDeleted).All(c => c.Status == BookStatus.Discontinued || c.Status == BookStatus.Lost));
                }
            }

            // 2. Count total BEFORE pagination (to get accurate page numbers)
            var totalCount = booksQuery.Count();
            var resolvedPageSize = pageSize ?? int.Parse(_configuration["AppSettings:PageSize"] ?? "10");
            var totalPages = (int)Math.Ceiling(totalCount / (double)resolvedPageSize);
            var pageNumber = page < 1 ? 1 : (page > totalPages && totalPages > 0 ? totalPages : page);

            // 3. Paginate the Queryable, THEN execute to list
            var pagedBooksList = booksQuery.Skip((pageNumber - 1) * resolvedPageSize).Take(resolvedPageSize).ToList();

            // 4. Map to ViewModels
            var bookViewModels = _mapper.Map<List<BookViewModel>>(pagedBooksList);

            // 5. Populate AvailableCopies (Logic remains, but now only runs on the small page set)
            foreach (var vm in bookViewModels)
            {
                var bookEntity = pagedBooksList.FirstOrDefault(b => b.Id == vm.Id);
                if (bookEntity?.Copies != null)
                {
                    vm.AvailableCopies = bookEntity.Copies.Count(c => c.Status == BookStatus.Available && !c.IsDeleted);
                    vm.Quantity = bookEntity.Copies.Count(c => !c.IsDeleted);
                    if (vm.AvailableCopies == 0)
                    {
                        vm.EarliestReturnDate = _loanService.GetEarliestReturnDateByBookId(vm.Id);
                    }
                }
            }

            return new BookListViewModel
            {
                Books = bookViewModels,
                CurrentPage = pageNumber,
                TotalPages = totalPages,
                TotalCount = totalCount,
                PageSize = resolvedPageSize,
                Genres = _mapper.Map<List<GenreViewModel>>(_genreRepository.GetGenres().ToList())
            };
        }
        public AdminBookDetailViewModel GetBookDetails(int bookId, int page = 1, int pageSize = 10)
        {
            var book = _bookRepository.GetBooks()
                .Include(b => b.Copies)
                .Include(b => b.Genre)
                .FirstOrDefault(b => b.Id == bookId);

            if (book == null) return null;

            // Compute aggregates directly from the database using IQueryable
            var reviewsQuery = _bookRepository.GetBooks().SelectMany(b => b.Reviews).Where(r => r.BookId == bookId);
            var totalReviewCount = reviewsQuery.Count();
            var averageRating = totalReviewCount > 0 ? reviewsQuery.Average(r => (double)r.Rating) : 0;

            // Load only the top 5 reviews
            var topReviews = reviewsQuery
                .Include(r => r.Student)
                .OrderByDescending(r => r.CreatedAt)
                .Take(5)
                .Select(r => new ReviewViewModel
                {
                    Id = r.Id,
                    BookId = r.BookId,
                    UserFullName = r.Student != null ? r.Student.FirstName : "Unknown",
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedAt = r.CreatedAt
                }).ToList();

            var activeCopies = book.Copies?.Where(c => !c.IsDeleted).ToList() ?? new List<BookCopy>();
            var paginatedCopies = activeCopies
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return new AdminBookDetailViewModel
            {
                Book = _mapper.Map<BookViewModel>(book),
                Copies = _mapper.Map<List<BookCopyViewModel>>(paginatedCopies),
                Reviews = topReviews,
                TotalCopies = activeCopies.Count,
                AvailableCopies = activeCopies.Count(c => c.Status == BookStatus.Available),
                TotalReviewCount = totalReviewCount,
                AverageRating = averageRating
            };
        }

        public List<ReviewViewModel> GetBookReviews(int bookId, int skip, int take)
        {
            return _bookRepository.GetBooks()
                .SelectMany(b => b.Reviews)
                .Where(r => r.BookId == bookId)
                .Include(r => r.Student)
                .OrderByDescending(r => r.CreatedAt)
                .ThenByDescending(r => r.Id)
                .Skip(skip)
                .Take(take)
                .Select(r => new ReviewViewModel
                {
                    Id = r.Id,
                    BookId = r.BookId,
                    UserFullName = r.Student != null ? r.Student.FirstName : "Unknown",
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedAt = r.CreatedAt
                })
                .ToList();
        }

        public void AddBookReview(ReviewViewModel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            bool reviewExists = _bookRepository.GetReviewByUserAndBook(model.UserId, model.BookId) != null;

            if(reviewExists)
            {
                return;
            }

            var reviewEntity = _mapper.Map<Review>(model);
            _bookRepository.AddReview(reviewEntity);
        }

        public ReviewViewModel GetReviewByUserAndBook(Guid userId, int bookId)
        {
            var review = _bookRepository.GetReviewByUserAndBook(userId, bookId);
            var reviewViewModel = _mapper.Map<ReviewViewModel>(review);
            return reviewViewModel;
        }

        public void UpdateReview(ReviewViewModel review)
        {
            if(review == null)
            {
                throw new ArgumentNullException(nameof(review));
            }
            var existingReview = _bookRepository.GetReviewByUserAndBook(review.UserId, review.BookId);
            if (existingReview != null)
            {
                existingReview.Rating = review.Rating;
                existingReview.Comment = review.Comment;
                _bookRepository.UpdateReview(existingReview);
            }
        }

        // --- NEW IMPLEMENTATION: BORROW BOOK TRANSACTION ---
        // --- NEW IMPLEMENTATION: BORROW BOOK TRANSACTION ---
        public (bool Success, string ErrorMessage) BorrowBook(int bookId, Guid userId)
        {
            var systemSettings = _systemSettingsService.GetSystemSettings();
            
            var user = _userRepository.GetUsers().FirstOrDefault(u => u.Id == userId);
            if (user == null)
            {
                return (false, "User not found.");
            }
            if (!user.IsActive)
            {
                return (false, "You cannot borrow books because your account is suspended.");
            }
            if (!user.IsEmailVerified)
            {
                return (false, "You must verify your email address before you can borrow books.");
            }
            
            // Check for unpaid fines
            var unpaidFines = _fineService.GetFinesByUserId(userId, FineStatus.Unpaid);
            if (unpaidFines.Any())
            {
                return (false, "You cannot borrow books while you have unpaid fines.");
            }

            // Check for overdue loans
            var overdueLoans = _loanService.GetLoansByUserId(userId, LoanStatus.Overdue);
            if (overdueLoans.Any())
            {
                return (false, "You cannot borrow books while you have overdue loans.");
            }

            // Check for active loan limit
            var activeLoans = _loanService.GetLoansByUserId(userId, LoanStatus.Active);
            if (activeLoans.Count >= systemSettings.MaxLoanLimit)
            {
                return (false, "You have reached your maximum active loan limit.");
            }

            var book = _bookRepository.GetBooks()
                .Include(b => b.Copies)
                .FirstOrDefault(b => b.Id == bookId);

            if (book == null)
                return (false, "Book not found.");

            var availableCopy = book.Copies?
                .FirstOrDefault(c => c.Status == BookStatus.Available && !c.IsDeleted);

            if (availableCopy == null)
                return (false, "Sorry, this book is currently out of stock.");

            availableCopy.Status = BookStatus.Borrowed;
            availableCopy.UpdatedAt = DateTime.UtcNow;

            _bookRepository.UpdateBookCopy(availableCopy);

            // Create the Loan record
            var loanModel = new LoanViewModel
            {
                UserId = userId,
                BookCopyId = availableCopy.Id,
                BorrowDate = DateTime.UtcNow,
                DueDate = DateTime.UtcNow.AddDays(systemSettings.StandardLoanDays),
                Status = LoanStatus.Active,
                ReminderStatus = ReminderStatus.None,
                RenewalCount = 0
            };
            
            _loanService.CreateLoan(loanModel);

            return (true, null);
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

        public (bool Success, string ErrorMessage) DeleteBook(int bookId)
        {
            var book = _bookRepository.GetBookById(bookId);
            if (book == null)
                return (false, "Book not found.");

            if (_loanService.HasActiveLoansForBook(bookId))
            {
                return (false, "Cannot delete this book — one or more copies are currently borrowed or overdue.");
            }

            // Soft-delete the book and all its copies
            _bookRepository.DeleteBook(book);
            
            var copies = book.Copies?.Where(c => !c.IsDeleted).ToList();
            if (copies != null && copies.Any())
            {
                foreach(var copy in copies)
                {
                    copy.IsDeleted = true;
                    copy.DeletedAt = DateTime.UtcNow;
                    copy.UpdatedAt = DateTime.UtcNow;
                    _bookRepository.UpdateBookCopy(copy);
                }
            }

            return (true, null);
        }

        public (bool Success, string ErrorMessage) DiscontinueBook(int bookId)
        {
            var book = _bookRepository.GetBookById(bookId);
            if (book == null)
                return (false, "Book not found.");

            if (_loanService.HasActiveLoansForBook(bookId))
            {
                return (false, "Cannot discontinue this book — one or more copies are currently borrowed or overdue. Please wait for them to be returned.");
            }

            var copies = book.Copies?.Where(c => !c.IsDeleted && (c.Status == BookStatus.Available || c.Status == BookStatus.Maintenance)).ToList();
            if (copies != null && copies.Any())
            {
                foreach (var copy in copies)
                {
                    copy.Status = BookStatus.Discontinued;
                    copy.UpdatedAt = DateTime.UtcNow;
                    _bookRepository.UpdateBookCopy(copy);
                }
            }

            return (true, null);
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

        public (bool Success, string ErrorMessage) UpdateBookCopyStatus(Guid copyId, BookStatus status)
        {
            if (_loanService.HasActiveLoanForCopy(copyId))
            {
                return (false, "Cannot change status — this copy is currently borrowed or overdue.");
            }

            var copy = _bookRepository.GetBookCopyById(copyId);
            if (copy != null)
            {
                copy.Status = status;
                copy.UpdatedAt = DateTime.UtcNow;
                _bookRepository.UpdateBookCopy(copy);
            }
            return (true, null);
        }

        public void UpdateBookCopyRemarks(Guid copyId, string conditionRemarks)
        {
            var copy = _bookRepository.GetBookCopyById(copyId);
            if (copy != null)
            {
                copy.ConditionRemarks = conditionRemarks;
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
                                             b.Copies.Where(c => !c.IsDeleted).All(c => c.Status == BookStatus.Borrowed));
                }
                else if (status.Value == BookAvailabilityStatus.Unavailable)
                {
                    books = books.Where(b => b.Copies.Any(c => !c.IsDeleted) &&
                                             b.Copies.Where(c => !c.IsDeleted).All(c => c.Status != BookStatus.Available));
                }
                else if (status.Value == BookAvailabilityStatus.Discontinued)
                {
                    books = books.Where(b => b.Copies.Any(c => !c.IsDeleted) &&
                                             b.Copies.Where(c => !c.IsDeleted).All(c => c.Status == BookStatus.Discontinued || c.Status == BookStatus.Lost));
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

        // --- DASHBOARD ---
        public int GetTotalUniqueTitles()
        {
            return _bookRepository.GetTotalUniqueTitles();
        }

        public int GetTotalPhysicalCopies()
        {
            return _bookRepository.GetTotalPhysicalCopies();
        }

        public (int Available, int Borrowed) GetInventoryStatusOverview()
        {
            return _bookRepository.GetInventoryStatusOverview();
        }
        public List<FeaturedBookViewModel> GetFeaturedBooks(int count)
        {
            return _bookRepository.GetBooks()
                .Where(b => !b.IsDeleted)
                .OrderByDescending(b => b.CreatedAt)
                .Take(count)
                .Select(b => new FeaturedBookViewModel
                {
                    Title = b.Title,
                    Author = b.Author,
                    CoverImageURL = b.CoverImageURL,
                    Rating = b.Reviews.Any() ? Math.Round(b.Reviews.Average(r => r.Rating), 1) : 0
                })
                .ToList();
        }
    }
}