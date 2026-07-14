using ASI.Basecode.Services.Interfaces;
using ASI.Basecode.Data.Interfaces;
using ASI.Basecode.Data.Models;
using ASI.Basecode.Services.ServiceModels;
using System.Linq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using static ASI.Basecode.Resources.Constants.Enums;
using ASI.Basecode.Services.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using AutoMapper;

namespace ASI.Basecode.Services.Services
{
    public class LoanService : ILoanService
    {
        private readonly ILoanRepository _loanRepository;
        private readonly IFineRepository _fineRepository;
        private readonly ISystemSettingsRepository _systemSettingsRepository;
        private readonly IConfiguration _configuration;
        private readonly IUserRepository _userRepository;
        private readonly IEmailService _emailService;
        private readonly IMapper _mapper;

        public LoanService(ILoanRepository loanRepository, IFineRepository fineRepository, ISystemSettingsRepository systemSettingsRepository, IConfiguration configuration, IUserRepository userRepository, IEmailService emailService, IMapper mapper)
        {
            _loanRepository = loanRepository;
            _fineRepository = fineRepository;
            _systemSettingsRepository = systemSettingsRepository;
            _configuration = configuration;
            _userRepository = userRepository;
            _emailService = emailService;
            _mapper = mapper;
        }

        public List<LoanViewModel> GetLoansByUserId(Guid userId, LoanStatus? status = null)
        {
            var loans = _loanRepository.GetLoansByUserId(userId)
                .IgnoreQueryFilters()
                .Include(l => l.PhysicalBook).ThenInclude(pb => pb.Book)
                .AsQueryable();

            if (status.HasValue)
            {
                loans = loans.Where(l => l.Status == status.Value);
            }

            var loanList = loans.ToList();
            var loanViewModels = _mapper.Map<List<LoanViewModel>>(loanList);

            foreach (var vm in loanViewModels)
            {
                var loan = loanList.First(l => l.Id == vm.Id);
                if (loan.PhysicalBook != null)
                {
                    vm.AccessionNumber = loan.PhysicalBook.AccessionNumber;
                    if (loan.PhysicalBook.Book != null)
                    {
                        vm.BookTitle = loan.PhysicalBook.Book.Title;
                        vm.BookAuthor = loan.PhysicalBook.Book.Author;
                    }
                }
            }

            return loanViewModels;
        }

        public (int CurrentCount, int HistoryCount) GetLoanCountsByUserId(Guid userId)
        {
            var query = _loanRepository.GetLoans().Where(l => l.UserId == userId);
            
            int currentCount = query.Count(l => l.Status == LoanStatus.Active || l.Status == LoanStatus.Overdue);
            int historyCount = query.Count(l => l.Status == LoanStatus.Returned || l.Status == LoanStatus.Lost);
            
            return (currentCount, historyCount);
        }

        public (List<LoanViewModel> Loans, int TotalCount) GetLoansByUserIdPaginated(Guid userId, string tab, string filter, int page, int pageSize)
        {
            var query = _loanRepository.GetLoans()
                .Include(l => l.PhysicalBook)
                .ThenInclude(pb => pb.Book)
                .Where(l => l.UserId == userId);

            // Filter by Tab
            if (tab.Equals("Current", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(l => l.Status == LoanStatus.Active || l.Status == LoanStatus.Overdue);
                // Sub-filter
                if (!string.IsNullOrEmpty(filter) && filter != "All")
                {
                    if (Enum.TryParse<LoanStatus>(filter, true, out var statusEnum))
                    {
                        query = query.Where(l => l.Status == statusEnum);
                    }
                }
            }
            else // History
            {
                query = query.Where(l => l.Status == LoanStatus.Returned || l.Status == LoanStatus.Lost);
                // Sub-filter
                if (!string.IsNullOrEmpty(filter) && filter != "All")
                {
                    if (Enum.TryParse<LoanStatus>(filter, true, out var statusEnum))
                    {
                        query = query.Where(l => l.Status == statusEnum);
                    }
                }
            }

            var totalCount = query.Count();
            
            // Order by most recently created/borrowed
            query = query.OrderByDescending(l => l.CreatedAt);

            var loans = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var mappedLoans = _mapper.Map<List<LoanViewModel>>(loans);

            foreach (var vm in mappedLoans)
            {
                var loan = loans.First(l => l.Id == vm.Id);
                if (loan.PhysicalBook != null)
                {
                    vm.AccessionNumber = loan.PhysicalBook.AccessionNumber;
                    if (loan.PhysicalBook.Book != null)
                    {
                        vm.BookTitle = loan.PhysicalBook.Book.Title;
                        vm.BookAuthor = loan.PhysicalBook.Book.Author;
                    }
                }
            }

            return (mappedLoans, totalCount);
        }

        public LoanViewModel GetLoanDetails(Guid loanId)
        {
            var loan = _loanRepository.GetLoans()
                .IgnoreQueryFilters()
                .Include(l => l.PhysicalBook).ThenInclude(pb => pb.Book)
                .FirstOrDefault(l => l.Id == loanId);

            if (loan == null)
                return null;

            var vm = _mapper.Map<LoanViewModel>(loan);
            if (loan.PhysicalBook != null)
            {
                vm.AccessionNumber = loan.PhysicalBook.AccessionNumber;
                if (loan.PhysicalBook.Book != null)
                {
                    vm.BookTitle = loan.PhysicalBook.Book.Title;
                    vm.BookAuthor = loan.PhysicalBook.Book.Author;
                }
            }
            return vm;
        }

        public async Task<MarkReturnedResult> MarkAsReturned(Guid loanId)
        {
            var loan = _loanRepository.GetLoans()
                .IgnoreQueryFilters()
                .Include(l => l.PhysicalBook).ThenInclude(pb => pb.Book)
                .Include(l => l.Fines)
                .Include(l => l.Student)
                .FirstOrDefault(l => l.Id == loanId);

            if (loan == null)
            {
                return new MarkReturnedResult { Success = false, ErrorMessage = "Loan not found." };
            }

            var currencySymbol = _configuration.GetValue<string>("AppSettings:CurrencySymbol", "₱");
            var wasOverdue = loan.DueDate.Date < DateTime.UtcNow.Date;
            decimal? fineAmount = null;

            // 1. Mark the loan as returned
            loan.Status = LoanStatus.Returned;
            loan.ReturnDate = DateTime.UtcNow;
            loan.UpdatedAt = DateTime.UtcNow;

            // 2. Set the physical book copy back to Available
            if (loan.PhysicalBook != null)
            {
                loan.PhysicalBook.Status = BookStatus.Available;
                loan.PhysicalBook.UpdatedAt = DateTime.UtcNow;
            }

            // 3. If overdue, calculate and create/update the fine
            if (wasOverdue)
            {
                var systemSettings = _systemSettingsRepository.GetSystemSettings().FirstOrDefault();
                if (systemSettings != null)
                {
                    int daysOverdue = (DateTime.UtcNow.Date - loan.DueDate.Date).Days;
                    if (daysOverdue < 0) daysOverdue = 0;

                    decimal calculatedFine = systemSettings.BaseFineAmount + (daysOverdue * systemSettings.DailyOverdueRate);
                    decimal replacementPrice = loan.PhysicalBook?.Book?.ReplacementPrice ?? 0;

                    // Cap the fine at the book's replacement price
                    if (replacementPrice > 0 && calculatedFine >= replacementPrice)
                    {
                        calculatedFine = replacementPrice;
                    }

                    var existingFine = loan.Fines?.FirstOrDefault(f => f.FineType == FineType.Overdue);
                    if (existingFine == null)
                    {
                        var newFine = new Fine
                        {
                            Id = Guid.NewGuid(),
                            UserId = loan.UserId,
                            LoanId = loan.Id,
                            Amount = calculatedFine,
                            FineType = FineType.Overdue,
                            Status = FineStatus.Unpaid,
                            CreatedAt = DateTime.UtcNow,
                            UpdatedAt = DateTime.UtcNow
                        };
                        _fineRepository.AddFine(newFine);
                    }
                    else
                    {
                        existingFine.Amount = calculatedFine;
                        existingFine.UpdatedAt = DateTime.UtcNow;
                        _fineRepository.UpdateFine(existingFine);
                    }

                    fineAmount = calculatedFine;
                }
            }

            // 4. Save the loan updates
            _loanRepository.UpdateLoan(loan);

            var bookTitle = loan.PhysicalBook?.Book?.Title ?? "N/A";
            var userEmail = loan.Student?.Email;

            // 5. Send email notification
            if (!string.IsNullOrEmpty(userEmail))
            {
                if (wasOverdue)
                {
                    var formattedFine = fineAmount.HasValue 
                        ? $"{currencySymbol}{fineAmount.Value:N2}" 
                        : "Pending calculation";

                    var details = new Dictionary<string, string>
                    {
                        { "Book Title", bookTitle },
                        { "Due Date", loan.DueDate.ToString("MMMM dd, yyyy") },
                        { "Return Date", (loan.ReturnDate ?? DateTime.UtcNow).ToString("MMMM dd, yyyy") },
                        { "Overdue Fine", formattedFine }
                    };

                    var emailBody = EmailTemplateHelper.GetStyledEmailTemplate(
                        "Book Returned — Overdue Fine Incurred",
                        $"Your borrowed book has been returned, but it was past the due date. An overdue fine has been applied to your account. Please settle the fine at the library to keep your borrowing privileges active.",
                        details,
                        "Please visit the librarian to pay your outstanding fine. Your borrowing privileges may be restricted until the fine is cleared."
                    );

                    await _emailService.SendEmailAsync(userEmail, "Book Returned — Overdue Fine Incurred — Project Minerva", emailBody);
                }
                else
                {
                    var details = new Dictionary<string, string>
                    {
                        { "Book Title", bookTitle },
                        { "Return Date", (loan.ReturnDate ?? DateTime.UtcNow).ToString("MMMM dd, yyyy") }
                    };

                    var emailBody = EmailTemplateHelper.GetStyledEmailTemplate(
                        "Book Returned Successfully",
                        "Your borrowed book has been returned on time. Thank you for being a responsible borrower!",
                        details
                    );

                    await _emailService.SendEmailAsync(userEmail, "Book Returned Successfully — Project Minerva", emailBody);
                }
            }

            // 6. Build and return the result
            return new MarkReturnedResult
            {
                Success = true,
                WasOverdue = wasOverdue,
                UserId = loan.UserId,
                UserEmail = userEmail,
                UserFullName = loan.Student != null 
                    ? $"{loan.Student.FirstName} {loan.Student.LastName}" 
                    : "Unknown User",
                BookTitle = bookTitle,
                DueDate = loan.DueDate,
                ReturnDate = loan.ReturnDate ?? DateTime.UtcNow,
                FineAmount = fineAmount,
                CurrencySymbol = currencySymbol
            };
        }

        public async Task<MarkLostResult> MarkAsLost(Guid loanId)
        {
            var loan = _loanRepository.GetLoans()
                .IgnoreQueryFilters()
                .Include(l => l.PhysicalBook).ThenInclude(pb => pb.Book)
                .Include(l => l.Student)
                .FirstOrDefault(l => l.Id == loanId);

            if (loan != null)
            {
                var loanVm = _mapper.Map<LoanViewModel>(loan);
                loanVm.Status = LoanStatus.Lost;
                UpdateLoan(loanVm);

                var userEmail = loan.Student?.Email;
                var bookTitle = loan.PhysicalBook?.Book?.Title ?? "N/A";
                var userFullName = loan.Student != null ? $"{loan.Student.FirstName} {loan.Student.LastName}" : "Unknown User";
                decimal? fineAmount = loan.PhysicalBook?.Book?.ReplacementPrice;

                // Send email notification
                if (!string.IsNullOrEmpty(userEmail))
                {
                    var currencySymbol = _configuration.GetValue<string>("AppSettings:CurrencySymbol", "₱");

                    var replacementPrice = fineAmount.HasValue
                        ? $"{currencySymbol}{fineAmount.Value:N2}"
                        : "To be determined";

                    var details = new Dictionary<string, string>
                    {
                        { "Book Title", bookTitle },
                        { "Replacement Price", replacementPrice },
                        { "Fine Amount", replacementPrice },
                        { "Account Status", "Suspended" }
                    };

                    var emailBody = EmailTemplateHelper.GetStyledEmailTemplate(
                        "Book Marked as Lost",
                        $"The book you borrowed has been marked as lost. Your fine has been updated to the book's replacement price, and your borrowing privileges have been suspended until the fine is settled.",
                        details,
                        $"Please approach the librarian to pay the fine of {replacementPrice} and get your account reactivated. You will not be able to borrow books until this is resolved."
                    );

                    await _emailService.SendEmailAsync(userEmail, "Book Marked as Lost — Project Minerva", emailBody);
                }

                return new MarkLostResult
                {
                    Success = true,
                    ErrorMessage = "",
                    UserId = loan.UserId,
                    UserEmail = userEmail,
                    UserFullName = userFullName,
                    BookTitle = bookTitle,
                    ReplacementPrice = fineAmount
                };
            }
            else 
            {
                return new MarkLostResult
                {
                    Success = false,
                    ErrorMessage = "Loan not found.",
                    UserId = Guid.Empty
                };
            }
        }

        public bool HasActiveLoansForBook(int bookId)
        {
            return _loanRepository.HasActiveLoansForBook(bookId);
        }

        public bool HasActiveLoanForCopy(Guid copyId)
        {
            return _loanRepository.HasActiveLoanForCopy(copyId);
        }

        public bool HasUserBorrowedBook(Guid userId, int bookId)
        {
            return _loanRepository.HasUserBorrowedBook(userId, bookId);
        }

        public BorrowEligibilityResult GetBorrowEligibility(Guid userId)
        {
            var systemSettings = _systemSettingsRepository.GetSystemSettings().FirstOrDefault();

            var activeCount = _loanRepository.GetLoans()
                .Count(l => l.UserId == userId && l.Status == LoanStatus.Active);
            var hasOverdue = _loanRepository.GetLoans()
                .Any(l => l.UserId == userId && l.Status == LoanStatus.Overdue);
            var hasUnpaidFines = _fineRepository.GetFines()
                .Any(f => f.UserId == userId && f.Status == FineStatus.Unpaid);

            if (hasUnpaidFines)
                return new BorrowEligibilityResult { LoansAvailable = 0, RestrictionReason = "You have unpaid fines." };
            if (hasOverdue)
                return new BorrowEligibilityResult { LoansAvailable = 0, RestrictionReason = "You have overdue loans." };
            if (systemSettings != null && activeCount >= systemSettings.MaxLoanLimit)
                return new BorrowEligibilityResult { LoansAvailable = 0, RestrictionReason = "You have reached your maximum active loan limit." };

            return new BorrowEligibilityResult { LoansAvailable = systemSettings != null ? systemSettings.MaxLoanLimit - activeCount : 0 };
        }

        public RenewLoanResult RenewLoan(Guid loanId, Guid userId)
        {
            var loan = _loanRepository.GetLoans()
                .IgnoreQueryFilters()
                .FirstOrDefault(l => l.Id == loanId);

            if (loan == null)
            {
                return new RenewLoanResult { Success = false, ErrorMessage = "Could not find the loan record." };
            }

            if (loan.UserId != userId)
            {
                return new RenewLoanResult { Success = false, ErrorMessage = "Unauthorized to renew this loan." };
            }

            var hasUnpaidFines = _fineRepository.GetFines()
                .Any(f => f.UserId == userId && f.Status == FineStatus.Unpaid);
            
            if (hasUnpaidFines)
            {
                return new RenewLoanResult { Success = false, ErrorMessage = "You cannot renew loans while you have unpaid fines." };
            }

            if (loan.Status == LoanStatus.Overdue || loan.DueDate.Date < DateTime.UtcNow.Date)
            {
                return new RenewLoanResult { Success = false, ErrorMessage = "You cannot renew an overdue loan. Please contact the librarian." };
            }

            if (loan.DueDate.Date != DateTime.UtcNow.Date)
            {
                return new RenewLoanResult { Success = false, ErrorMessage = $"You can only renew on the last day of your loan ({loan.DueDate:MMMM dd, yyyy})." };
            }

            var systemSettings = _systemSettingsRepository.GetSystemSettings().FirstOrDefault();
            if (systemSettings == null)
            {
                 return new RenewLoanResult { Success = false, ErrorMessage = "System settings not found." };
            }

            if (loan.RenewalCount >= systemSettings.MaxRenewals)
            {
                return new RenewLoanResult { Success = false, ErrorMessage = $"Maximum renewal limit ({systemSettings.MaxRenewals}) reached for this loan." };
            }

            loan.RenewalCount += 1;
            loan.DueDate = loan.DueDate.AddDays(systemSettings.StandardLoanDays);
            loan.UpdatedAt = DateTime.UtcNow;

            _loanRepository.UpdateLoan(loan);

            return new RenewLoanResult { Success = true };
        }



        public void CreateLoan(LoanViewModel model)
        {
            var loan = new Loan
            {
                Id = Guid.NewGuid(),
                UserId = model.UserId,
                BookCopyId = model.BookCopyId,
                BorrowDate = model.BorrowDate,
                DueDate = model.DueDate,
                ReturnDate = model.ReturnDate,
                RenewalCount = model.RenewalCount,
                Status = model.Status,
                ReminderStatus = model.ReminderStatus,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _loanRepository.AddLoan(loan);
        }

        public void UpdateLoan(LoanViewModel model)
        {
            var loan = _loanRepository.GetLoans()
                .IgnoreQueryFilters()
                .Include(l => l.Fines)
                .Include(l => l.PhysicalBook)
                .ThenInclude(pb => pb.Book)
                .FirstOrDefault(l => l.Id == model.Id);

            if (loan == null)
                return;

            if (loan.Status != LoanStatus.Lost && model.Status == LoanStatus.Lost)
            {
                var bookPrice = loan.PhysicalBook?.Book?.ReplacementPrice ?? 0;

                if (loan.PhysicalBook != null)
                {
                    loan.PhysicalBook.IsDeleted = true;
                    loan.PhysicalBook.UpdatedAt = DateTime.UtcNow;
                    loan.PhysicalBook.DeletedAt = DateTime.UtcNow;
                }

                if (loan.Fines != null && loan.Fines.Any())
                {
                    foreach (var fine in loan.Fines)
                    {
                        fine.FineType = FineType.LostBook;
                        fine.Amount = bookPrice;
                        fine.UpdatedAt = DateTime.UtcNow;
                    }
                }
                else
                {
                    _fineRepository.AddFine(new Fine 
                    {
                        Id = Guid.NewGuid(),
                        UserId = loan.UserId,
                        LoanId = loan.Id,
                        Amount = bookPrice,
                        FineType = FineType.LostBook,
                        Status = FineStatus.Unpaid,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    });
                }
            }

            if (loan.Status != LoanStatus.Returned && model.Status == LoanStatus.Returned)
            {
                if (loan.PhysicalBook != null)
                {
                    loan.PhysicalBook.Status = BookStatus.Available;
                    loan.PhysicalBook.UpdatedAt = DateTime.UtcNow;
                }
            }

            loan.UserId = model.UserId;
            loan.BookCopyId = model.BookCopyId;
            loan.BorrowDate = model.BorrowDate;
            loan.DueDate = model.DueDate;
            loan.ReturnDate = model.ReturnDate;
            loan.RenewalCount = model.RenewalCount;
            loan.Status = model.Status;
            loan.ReminderStatus = model.ReminderStatus;
            loan.UpdatedAt = DateTime.UtcNow;

            _loanRepository.UpdateLoan(loan);
        }

        public DateTime? GetEarliestReturnDateByBookId(int bookId)
        {
            var today = DateTime.UtcNow.Date;

            return _loanRepository.GetLoans()
                .Where(l => l.PhysicalBook.BookId == bookId
                            && l.Status == LoanStatus.Active
                            && l.DueDate >= today)
                .Min(l => (DateTime?)l.DueDate);
        }

        // --- DASHBOARD ---
        public int GetActiveLoansCount()
        {
            return _loanRepository.GetActiveLoansCount();
        }

        public int GetOverdueItemsCount()
        {
            return _loanRepository.GetOverdueItemsCount();
        }

        public List<BorrowingTrendPoint> GetBorrowingTrends(DateTime? startDate, DateTime? endDate, string grouping = "Monthly")
        {
            var end = endDate ?? DateTime.UtcNow;
            var start = startDate ?? end.AddMonths(-6);

            var data = _loanRepository.GetBorrowingTrends(start, end, grouping);
            
            return data.Select(d => new BorrowingTrendPoint 
            { 
                Date = d.Date, 
                BorrowCount = d.BorrowCount 
            }).ToList();
        }

        public List<TopBorrowedBook> GetTopBorrowedBooks(int topN = 5)
        {
            var data = _loanRepository.GetTopBorrowedBooks(topN);
            
            return data.Select(d => new TopBorrowedBook 
            { 
                BookId = d.BookId, 
                Title = d.Title, 
                BorrowCount = d.BorrowCount 
            }).ToList();
        }
    }
}
