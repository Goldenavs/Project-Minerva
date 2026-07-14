using System;
using System.Collections.Generic;
using ASI.Basecode.Data.Models;

namespace ASI.Basecode.Data.Interfaces
{
    public interface IReportRepository
    {
        BorrowingKPIs GetBorrowingKPIs(DateTime startDate, DateTime endDate);
        decimal GetFinesCollected(DateTime startDate, DateTime endDate);
        List<TopBookData> GetTopBorrowedBooks(DateTime startDate, DateTime endDate, int topN);
        List<TimeTrendData> GetBorrowingTrend(DateTime startDate, DateTime endDate, string timeBinning);
        List<RecentOverdueLoanData> GetRecentOverdueLoans(DateTime startDate, DateTime endDate, int limit = 5);

        int GetUniqueTitlesCount();
        int GetPhysicalCopiesCount();
        decimal GetAverageReplacementPrice();
        CopyStatusDistribution GetCopyStatusDistribution();
        List<GenreCountData> GetBooksPerGenre();
        List<DiscontinuedCopyItem> GetDiscontinuedCopies();
        List<RecentAdditionData> GetNewlyCatalogedBooks(int limit = 5);

        (int Active, int Suspended) GetMemberStatusDistribution();
        int GetNewRegistrations(DateTime startDate, DateTime endDate);
        List<TopMemberData> GetTopBorrowers(DateTime startDate, DateTime endDate, int topN);
        List<TimeTrendData> GetRegistrationTrend(DateTime startDate, DateTime endDate, string timeBinning);
        List<TopFinesData> GetTopUnpaidFines(int topN);
        List<RecentSuspensionData> GetRecentSuspensions(DateTime startDate, DateTime endDate, int limit = 5);
    }
}
