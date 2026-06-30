using System;

namespace ASI.Basecode.Data.Models
{
    public class TopBookData
    {
        public string Title { get; set; }
        public int BorrowCount { get; set; }
    }

    public class LoanStatusDistribution
    {
        public int Active { get; set; }
        public int Returned { get; set; }
        public int Overdue { get; set; }
    }

    public class BorrowingKPIs
    {
        public int TotalLoans { get; set; }
        public int ActiveLoans { get; set; }
        public int ReturnedLoans { get; set; }
        public int OverdueLoans { get; set; }
        public int OnTimeReturns { get; set; }
        public int LateReturns { get; set; }
    }

    public class TimeTrendData
    {
        public string TimeLabel { get; set; } // e.g., "Jan 2026", "2026-06-01"
        public int Count { get; set; }
    }

    public class CopyStatusDistribution
    {
        public int Available { get; set; }
        public int Loaned { get; set; }
        public int Maintenance { get; set; }
        public int Lost { get; set; }
    }

    public class GenreCountData
    {
        public string GenreName { get; set; }
        public int BookCount { get; set; }
    }

    public class DiscontinuedCopyItem
    {
        public string Title { get; set; }
        public string Barcode { get; set; }
        public string Notes { get; set; }
    }

    public class TopMemberData
    {
        public string FullName { get; set; }
        public int BorrowCount { get; set; }
    }

    public class TopFinesData
    {
        public string FullName { get; set; }
        public decimal UnpaidAmount { get; set; }
    }

    public class RecentOverdueLoanData
    {
        public string Title { get; set; }
        public string BorrowerName { get; set; }
        public int DaysOverdue { get; set; }
    }

    public class RecentAdditionData
    {
        public string Title { get; set; }
        public DateTime DateAdded { get; set; }
    }

    public class RecentSuspensionData
    {
        public string MemberName { get; set; }
        public string Reason { get; set; }
    }
}
