using System;
using System.Collections.Generic;
using ASI.Basecode.Data.Models;

namespace ASI.Basecode.Data.Interfaces
{
    public interface IReportRepository
    {
        // Borrowing Queries
        int GetTotalLoans(DateTime startDate, DateTime endDate);
        (int OnTime, int Overdue) GetLoanReturnStats(DateTime startDate, DateTime endDate);
        decimal GetFinesCollected(DateTime startDate, DateTime endDate);
        List<TopBookData> GetTopBorrowedBooks(DateTime startDate, DateTime endDate, int topN);
        LoanStatusDistribution GetLoanStatusDistribution(DateTime startDate, DateTime endDate);
        List<TimeTrendData> GetBorrowingTrend(DateTime startDate, DateTime endDate, string timeBinning);
        List<RecentOverdueLoanData> GetRecentOverdueLoans(DateTime startDate, DateTime endDate, int limit = 5);

        // Inventory Queries
        int GetUniqueTitlesCount();
        int GetPhysicalCopiesCount();
        decimal GetAverageReplacementPrice();
        CopyStatusDistribution GetCopyStatusDistribution();
        List<GenreCountData> GetBooksPerGenre(); // Handles Top 10 + Others logic
        List<DiscontinuedCopyItem> GetDiscontinuedCopies();
        List<RecentAdditionData> GetNewlyCatalogedBooks(int limit = 5);

        // Member Queries
        (int Active, int Suspended) GetMemberStatusDistribution();
        int GetNewRegistrations(DateTime startDate, DateTime endDate);
        List<TopMemberData> GetTopBorrowers(DateTime startDate, DateTime endDate, int topN);
        List<TimeTrendData> GetRegistrationTrend(DateTime startDate, DateTime endDate, string timeBinning);
        List<TopFinesData> GetTopUnpaidFines(int topN);
        List<RecentSuspensionData> GetRecentSuspensions(DateTime startDate, DateTime endDate, int limit = 5);
    }
}
