using System;
using System.Collections.Generic;
using ASI.Basecode.Services.ServiceModels;
using static ASI.Basecode.Resources.Constants.Enums;

namespace ASI.Basecode.Services.Interfaces
{
    public interface ILoanService
    {
        List<LoanViewModel> GetLoansByUserId(Guid userId, LoanStatus? status = null);
        LoanViewModel GetLoanDetails(Guid loanId);
        bool HasActiveLoansForBook(int bookId);
        bool HasActiveLoanForCopy(Guid copyId);
        bool HasUserBorrowedBook(Guid userId, int bookId);
        void CreateLoan(LoanViewModel model);
        void UpdateLoan(LoanViewModel model);
        DateTime? GetEarliestReturnDateByBookId(int bookId);

        // --- DASHBOARD ---
        int GetActiveLoansCount();
        int GetOverdueItemsCount();
        List<BorrowingTrendPoint> GetBorrowingTrends(DateTime? startDate, DateTime? endDate, string grouping = "Monthly");
        List<TopBorrowedBook> GetTopBorrowedBooks(int topN = 5);
    }
}