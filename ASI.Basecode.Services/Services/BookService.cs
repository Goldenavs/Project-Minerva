using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using ASI.Basecode.Data.Interfaces;
using ASI.Basecode.Data.Models;
using ASI.Basecode.Services.Interfaces;
using ASI.Basecode.Services.ServiceModels;
using AutoMapper;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using NuGet.Protocol.Core.Types;
using static ASI.Basecode.Resources.Constants.Enums;

namespace ASI.Basecode.Services.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;
        private readonly IReviewRepository _reviewRepository;
        private readonly IGenreRepository _genreRepository;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
        private readonly ILoanService _loanService;
        private readonly ISystemSettingsService _systemSettingsService;
        private readonly IFineService _fineService;
        private readonly IUserRepository _userRepository;
        private readonly IEmailService _emailService;

        public BookService(IBookRepository bookRepository, IReviewRepository reviewRepository, IGenreRepository genreRepository, IConfiguration configuration, IMapper mapper, ILoanService loanService, ISystemSettingsService systemSettingsService, IFineService fineService, IUserRepository userRepository, IEmailService emailService)
        {
            _bookRepository = bookRepository;
            _reviewRepository = reviewRepository;
            _genreRepository = genreRepository;
            _configuration = configuration;
            _mapper = mapper;
            _loanService = loanService;
            _systemSettingsService = systemSettingsService;
            _fineService = fineService;
            _userRepository = userRepository;
            _emailService = emailService;
        }

        private IQueryable<Book> ApplyBookFilters(IQueryable<Book> query, string search, int? genreId, BookAvailabilityStatus? status)
        {
            if (!string.IsNullOrEmpty(search))
            {
                search = HttpUtility.UrlDecode(search).ToLower().Trim();
                query = query.Where(b =>
                    (b.Title != null && b.Title.ToLower().Contains(search)) ||
                    (b.Author != null && b.Author.ToLower().Contains(search)) ||
                    (b.ISBN != null && b.ISBN.ToLower().Contains(search))
                );
            }
            if (genreId.HasValue) { query = query.Where(b => b.GenreId == genreId); }
            if (status.HasValue)
            {
                if (status.Value == BookAvailabilityStatus.Available)
                {
                    query = query.Where(b => b.Copies.Any(c => c.Status == BookStatus.Available && !c.IsDeleted));
                }
                else if (status.Value == BookAvailabilityStatus.AllBorrowed)
                {
                    query = query.Where(b => b.Copies.Any(c => !c.IsDeleted) &&
                                             b.Copies.Where(c => !c.IsDeleted).All(c => c.Status == BookStatus.Borrowed));
                }
                else if (status.Value == BookAvailabilityStatus.Unavailable)
                {
                    query = query.Where(b => b.Copies.Any(c => !c.IsDeleted) &&
                                             b.Copies.Where(c => !c.IsDeleted).All(c => c.Status != BookStatus.Available));
                }
                else if (status.Value == BookAvailabilityStatus.Discontinued)
                {
                    query = query.Where(b => b.Copies.Any(c => !c.IsDeleted) &&
                                             b.Copies.Where(c => !c.IsDeleted).All(c => c.Status == BookStatus.Discontinued || c.Status == BookStatus.Lost));
                }
            }
            return query;
        }

        public BookListViewModel GetBookList(string search, int? genreId, BookAvailabilityStatus? status, int page, int? pageSize = null)
        {
            var booksQuery = _bookRepository.GetBooks().Include(b => b.Copies).Include(b => b.Genre).OrderByDescending(b => b.UpdatedAt).AsQueryable();

            booksQuery = ApplyBookFilters(booksQuery, search, genreId, status);

            var totalCount = booksQuery.Count();
            var resolvedPageSize = pageSize ?? int.Parse(_configuration["AppSettings:PageSize"] ?? "10");
            var totalPages = (int)Math.Ceiling(totalCount / (double)resolvedPageSize);
            var pageNumber = page < 1 ? 1 : (page > totalPages && totalPages > 0 ? totalPages : page);

            var pagedBooksList = booksQuery.Skip((pageNumber - 1) * resolvedPageSize).Take(resolvedPageSize).ToList();

            var bookViewModels = _mapper.Map<List<BookViewModel>>(pagedBooksList);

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

            var reviewsQuery = _reviewRepository.GetReviewsByBookId(bookId);
            var totalReviewCount = reviewsQuery.Count();
            var averageRating = totalReviewCount > 0 ? reviewsQuery.Average(r => (double)r.Rating) : 0;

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
            return _reviewRepository.GetReviewsByBookId(bookId)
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

            bool reviewExists = _reviewRepository.GetReviewByUserAndBook(model.UserId, model.BookId) != null;

            if (reviewExists)
            {
                return;
            }

            var reviewEntity = _mapper.Map<Review>(model);
            _reviewRepository.AddReview(reviewEntity);
        }

        public ReviewViewModel GetReviewByUserAndBook(Guid userId, int bookId)
        {
            var review = _reviewRepository.GetReviewByUserAndBook(userId, bookId);
            var reviewViewModel = _mapper.Map<ReviewViewModel>(review);
            return reviewViewModel;
        }

        public void UpdateReview(ReviewViewModel review)
        {
            if (review == null)
            {
                throw new ArgumentNullException(nameof(review));
            }
            var existingReview = _reviewRepository.GetReviewByUserAndBook(review.UserId, review.BookId);
            if (existingReview != null)
            {
                existingReview.Rating = review.Rating;
                existingReview.Comment = review.Comment;
                _reviewRepository.UpdateReview(existingReview);
            }
        }

        public async Task<BorrowBookResult> BorrowBook(int bookId, Guid userId)
        {
            var systemSettings = _systemSettingsService.GetSystemSettings();

            var user = _userRepository.GetUsers().FirstOrDefault(u => u.Id == userId);
            if (user == null)
            {
                return new BorrowBookResult { Success = false, ErrorMessage = "User not found." };
            }
            if (!user.IsActive)
            {
                return new BorrowBookResult { Success = false, ErrorMessage = "You cannot borrow books because your account is suspended." };
            }
            if (!user.IsEmailVerified)
            {
                return new BorrowBookResult { Success = false, ErrorMessage = "You must verify your email address before you can borrow books." };
            }

            var eligibility = _loanService.GetBorrowEligibility(userId);
            if (!eligibility.CanBorrow)
            {
                return new BorrowBookResult { Success = false, ErrorMessage = eligibility.RestrictionReason };
            }

            var book = _bookRepository.GetBooks()
                .Include(b => b.Copies)
                .FirstOrDefault(b => b.Id == bookId);

            if (book == null)
                return new BorrowBookResult { Success = false, ErrorMessage = "Book not found." };

            var availableCopy = book.Copies?
                .FirstOrDefault(c => c.Status == BookStatus.Available && !c.IsDeleted);

            if (availableCopy == null)
                return new BorrowBookResult { Success = false, ErrorMessage = "Sorry, this book is currently out of stock." };

            availableCopy.Status = BookStatus.Borrowed;
            availableCopy.UpdatedAt = DateTime.UtcNow;

            _bookRepository.UpdateBookCopy(availableCopy);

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

            if (!string.IsNullOrEmpty(user.Email))
            {
                await _emailService.SendBookBorrowedEmailAsync(user.Email, book.Title, loanModel.BorrowDate, loanModel.DueDate);
            }

            return new BorrowBookResult
            {
                Success = true,
                BookTitle = book.Title,
                BorrowDate = loanModel.BorrowDate,
                DueDate = loanModel.DueDate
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

        public (bool Success, string ErrorMessage) DeleteBook(int bookId)
        {
            var book = _bookRepository.GetBookById(bookId);
            if (book == null)
                return (false, "Book not found.");

            if (_loanService.HasActiveLoansForBook(bookId))
            {
                return (false, "Cannot delete this book — one or more copies are currently borrowed or overdue.");
            }

            _bookRepository.DeleteBook(book);

            var copies = book.Copies?.Where(c => !c.IsDeleted).ToList();
            if (copies != null && copies.Any())
            {
                foreach (var copy in copies)
                {
                    copy.IsDeleted = true;
                    copy.DeletedAt = DateTime.UtcNow;
                    copy.UpdatedAt = DateTime.UtcNow;
                }
                _bookRepository.UpdateBookCopies(copies);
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
                }
                _bookRepository.UpdateBookCopies(copies);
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

        public string UploadCoverImage(IFormFile file, string webRootPath)
        {
            if (file == null || file.Length == 0) return null;

            var allowedExtensionsString = _configuration["AppSettings:AllowedCoverImageExtensions"] ?? ".jpg,.jpeg,.png";
            var allowedExtensions = allowedExtensionsString.Split(',').Select(e => e.Trim().ToLowerInvariant()).ToArray();
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(extension))
            {
                throw new InvalidDataException($"Only {allowedExtensionsString} files are allowed.");
            }

            var allowedMimeTypesString = _configuration["AppSettings:AllowedCoverImageMimeTypes"] ?? "image/jpeg,image/png";
            var allowedMimeTypes = allowedMimeTypesString.Split(',').Select(e => e.Trim().ToLowerInvariant()).ToArray();
            if (!allowedMimeTypes.Contains(file.ContentType.ToLowerInvariant()))
            {
                throw new InvalidDataException("Invalid file type.");
            }

            int maxSizeMB = int.Parse(_configuration["AppSettings:MaxCoverImageSizeMB"] ?? "5");
            if (file.Length > maxSizeMB * 1024 * 1024)
            {
                throw new InvalidDataException($"File size exceeds the {maxSizeMB}MB limit.");
            }

            var uploadsFolder = Path.Combine(webRootPath, "images", "book-covers");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = Guid.NewGuid().ToString() + extension;
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                file.CopyTo(fileStream);
            }

            return "/images/book-covers/" + uniqueFileName;
        }



        public void BulkImportBooks(Stream csvStream)
        {
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true
            };

            using var reader = new StreamReader(csvStream);
            using var csv = new CsvReader(reader, config);

            List<BookCsvRecord> records;
            try
            {
                records = csv.GetRecords<BookCsvRecord>().ToList();
                
                int rowIndex = 2; // Assuming row 1 is header
                foreach (var record in records)
                {
                    if (string.IsNullOrWhiteSpace(record.Title)) throw new InvalidDataException($"Row {rowIndex}: 'Title' cannot be empty.");
                    if (string.IsNullOrWhiteSpace(record.Author)) throw new InvalidDataException($"Row {rowIndex}: 'Author' cannot be empty.");
                    if (string.IsNullOrWhiteSpace(record.ISBN)) throw new InvalidDataException($"Row {rowIndex}: 'ISBN' cannot be empty.");
                    if (string.IsNullOrWhiteSpace(record.Publisher)) throw new InvalidDataException($"Row {rowIndex}: 'Publisher' cannot be empty.");
                    if (record.PublicationYear == null) throw new InvalidDataException($"Row {rowIndex}: 'PublicationYear' cannot be empty.");
                    if (string.IsNullOrWhiteSpace(record.GenreName)) throw new InvalidDataException($"Row {rowIndex}: 'GenreName' cannot be empty.");
                    rowIndex++;
                }
            }
            catch (HeaderValidationException)
            {
                throw new InvalidDataException("Missing required column(s) in CSV header. Please ensure all mandatory columns are present.");
            }
            catch (CsvHelper.MissingFieldException ex)
            {
                throw new InvalidDataException($"Row {ex.Context?.Parser?.Row ?? -1}: Missing value for a required field.");
            }
            catch (CsvHelper.TypeConversion.TypeConverterException ex)
            {
                throw new InvalidDataException($"Row {ex.Context?.Parser?.Row ?? -1}: Invalid data format.");
            }
            catch (CsvHelperException ex)
            {
                throw new InvalidDataException($"CSV parsing error at row {ex.Context?.Parser?.Row ?? -1}. Please check the file format.");
            }

            if (!records.Any()) return;

            // Check for duplicates in the CSV
            var duplicateIsbnsInCsv = records
                .GroupBy(r => r.ISBN)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicateIsbnsInCsv.Any())
            {
                throw new InvalidDataException($"The CSV contains duplicate ISBNs: {string.Join(", ", duplicateIsbnsInCsv)}.");
            }

            // Check for existing ISBNs in the database
            var csvIsbns = records.Select(r => r.ISBN).Distinct().ToList();
            var existingIsbns = _bookRepository.GetBooks()
                .Where(b => csvIsbns.Contains(b.ISBN))
                .Select(b => b.ISBN)
                .ToList();

            if (existingIsbns.Any())
            {
                throw new InvalidDataException($"Books with the following ISBNs already exist in the database: {string.Join(", ", existingIsbns)}.");
            }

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

            books = ApplyBookFilters(books, search, genreId, status);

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