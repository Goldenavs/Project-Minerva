using ASI.Basecode.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Basecode.Data.Repositories;
using ASI.Basecode.Data.Interfaces;

namespace ASI.Basecode.Data.Repositories
{
    public class LoanRepository: BaseRepository, ILoanRepository
    {
        public LoanRepository(IUnitOfWork unitOfWork) : base(unitOfWork) 
        {

        }

        public IQueryable<Loan> GetLoans() 
        {
            return this.GetDbSet<Loan>();
        }

        public IQueryable<Loan> GetLoansByUserId(Guid userId) 
        {
            return this.GetDbSet<Loan>().Where(x => x.UserId == userId);
        }

        public Loan GetLoanById(Guid id) 
        {
            return this.GetDbSet<Loan>().FirstOrDefault(x => x.Id == id);
        }
        
        public void AddLoan(Loan loan) 
        {
            this.GetDbSet<Loan>().Add(loan);
            this.UnitOfWork.SaveChanges();
        }
        
        public void AddLoans(IEnumerable<Loan> loans) 
        {
            this.GetDbSet<Loan>().AddRange(loans);
            this.UnitOfWork.SaveChanges();
        }

        public bool HasActiveLoansForBook(int bookId)
        {
            return this.GetDbSet<Loan>().Any(l => l.PhysicalBook.BookId == bookId && 
                                             (l.Status == Resources.Constants.Enums.LoanStatus.Active || 
                                              l.Status == Resources.Constants.Enums.LoanStatus.Overdue));
        }

        public bool HasActiveLoanForCopy(Guid copyId)
        {
            return this.GetDbSet<Loan>().Any(l => l.BookCopyId == copyId && 
                                             (l.Status == Resources.Constants.Enums.LoanStatus.Active || 
                                              l.Status == Resources.Constants.Enums.LoanStatus.Overdue));
        }

        public bool HasUserBorrowedBook(Guid userId, int bookId)
        {
            return this.GetDbSet<Loan>().Any(l => l.UserId == userId && l.PhysicalBook.BookId == bookId);
        }

        public void UpdateLoan(Loan loan) 
        {
            this.GetDbSet<Loan>().Update(loan);
            this.UnitOfWork.SaveChanges();
        }

        public void UpdateLoans(IEnumerable<Loan> loans) 
        {
            this.GetDbSet<Loan>().UpdateRange(loans);
            this.UnitOfWork.SaveChanges();
        }

        public int GetActiveLoansCount()
        {
            return this.GetDbSet<Loan>().Count(l => l.Status == ASI.Basecode.Resources.Constants.Enums.LoanStatus.Active);
        }

        public int GetOverdueItemsCount()
        {
            return this.GetDbSet<Loan>().Count(l => l.Status == ASI.Basecode.Resources.Constants.Enums.LoanStatus.Overdue);
        }

        public List<(DateTime Date, int BorrowCount)> GetBorrowingTrends(DateTime startDate, DateTime endDate, string grouping)
        {
            var baseQuery = this.GetDbSet<Loan>()
                .Where(l => l.BorrowDate >= startDate && l.BorrowDate <= endDate);

            if (grouping.Equals("Monthly", StringComparison.OrdinalIgnoreCase))
            {
                var actuals = baseQuery
                    .GroupBy(l => new { l.BorrowDate.Year, l.BorrowDate.Month })
                    .Select(g => new { Year = g.Key.Year, Month = g.Key.Month, Count = g.Count() })
                    .ToList()
                    .ToDictionary(x => new DateTime(x.Year, x.Month, 1), x => x.Count);

                var result = new List<(DateTime Date, int BorrowCount)>();
                var cursor = new DateTime(startDate.Year, startDate.Month, 1);
                var lastMonth = new DateTime(endDate.Year, endDate.Month, 1);

                while (cursor <= lastMonth)
                {
                    result.Add((cursor, actuals.TryGetValue(cursor, out var count) ? count : 0));
                    cursor = cursor.AddMonths(1);
                }

                return result;
            }

            // Default to Daily
            var dailyActuals = baseQuery
                .GroupBy(l => l.BorrowDate.Date)
                .Select(g => new { Date = g.Key, Count = g.Count() })
                .ToList()
                .ToDictionary(x => x.Date, x => x.Count);

            var dailyResult = new List<(DateTime Date, int BorrowCount)>();
            var currentDay = startDate.Date;
            var lastDay = endDate.Date;

            while (currentDay <= lastDay)
            {
                dailyResult.Add((currentDay, dailyActuals.TryGetValue(currentDay, out var count) ? count : 0));
                currentDay = currentDay.AddDays(1);
            }

            return dailyResult;
        }
        
        public List<(int BookId, string Title, int BorrowCount)> GetTopBorrowedBooks(int topN)
        {
            return this.GetDbSet<Loan>()
                .GroupBy(l => new { BookId = (int?)l.PhysicalBook.BookId, Title = l.PhysicalBook.Book.Title })
                .Select(g => new { BookId = g.Key.BookId, Title = g.Key.Title, Count = g.Count() })
                .Where(x => x.BookId.HasValue)
                .OrderByDescending(x => x.Count)
                .Take(topN)
                .AsEnumerable()
                .Select(x => (x.BookId.Value, x.Title ?? "Unknown", x.Count))
                .ToList();
        }
    }
}