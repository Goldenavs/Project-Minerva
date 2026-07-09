using ASI.Basecode.Services.Interfaces;
using ASI.Basecode.Data.Interfaces;
using ASI.Basecode.Data.Models;
using ASI.Basecode.Services.ServiceModels;
using System.Linq;
using System;
using System.Collections.Generic;
using static ASI.Basecode.Resources.Constants.Enums;
using Microsoft.EntityFrameworkCore;
using AutoMapper;

namespace ASI.Basecode.Services.Services
{
    public class LoanService : ILoanService
    {
        private readonly ILoanRepository _loanRepository;
        private readonly IFineRepository _fineRepository;
        private readonly IMapper _mapper;

        public LoanService(ILoanRepository loanRepository, IFineRepository fineRepository, IMapper mapper)
        {
            _loanRepository = loanRepository;
            _fineRepository = fineRepository;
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
