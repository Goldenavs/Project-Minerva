using ASI.Basecode.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASI.Basecode.Data.Interfaces
{
    public interface ILoanRepository
    {
        IQueryable<Loan> GetLoans();
        IQueryable<Loan> GetLoansByUserId(Guid userId);
        Loan GetLoanById(Guid id);
        void AddLoan(Loan loan);
        void AddLoans(IEnumerable<Loan> loans);
        bool HasActiveLoansForBook(int bookId);
        bool HasActiveLoanForCopy(Guid copyId);
        bool HasUserBorrowedBook(Guid userId, int bookId);
        void UpdateLoan(Loan loan);
        void UpdateLoans(IEnumerable<Loan> loans);

        // --- DASHBOARD ---
        int GetActiveLoansCount();
        int GetOverdueItemsCount();
        List<(DateTime Date, int BorrowCount)> GetBorrowingTrends(DateTime startDate, DateTime endDate, string grouping);
        List<(int BookId, string Title, int BorrowCount)> GetTopBorrowedBooks(int topN);
    }
}