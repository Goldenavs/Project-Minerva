using System;
using System.Collections.Generic;
using ASI.Basecode.Data.Models; // For the ReportDTOs I created earlier

namespace ASI.Basecode.Services.ServiceModels
{
    public class BorrowingReportViewModel
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        // KPIs
        public int TotalLoans { get; set; }
        public double OnTimeReturnRate { get; set; }
        public double OverdueRate { get; set; }
        public decimal FinesCollected { get; set; }
        // Chart Data
        public List<TopBookData> TopBorrowedBooks { get; set; }
        public LoanStatusDistribution LoanStatusDistribution { get; set; }
        public List<TimeTrendData> BorrowingTrend { get; set; }
        public List<RecentOverdueLoanData> RecentOverdueLoans { get; set; }
    }

    public class InventoryReportViewModel
    {
        public DateTime GeneratedAt { get; set; }
        // KPIs
        public int UniqueTitles { get; set; }
        public int PhysicalCopies { get; set; }
        public double AvailabilityRate { get; set; }
        public decimal AverageReplacementPrice { get; set; }
        // Chart Data
        public CopyStatusDistribution StatusDistribution { get; set; }
        public List<GenreCountData> BooksPerGenre { get; set; }
        public List<DiscontinuedCopyItem> DiscontinuedCopies { get; set; }
        public List<RecentAdditionData> RecentAdditions { get; set; }
    }

    public class MemberReportViewModel
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        // KPIs
        public int TotalMembers { get; set; }
        public int ActiveMembers { get; set; }
        public int SuspendedMembers { get; set; }
        public int NewRegistrations { get; set; }
        // Chart Data
        public List<TopMemberData> TopBorrowers { get; set; }
        public List<TimeTrendData> RegistrationTrend { get; set; }
        public List<TopFinesData> TopUnpaidFines { get; set; }
        public List<RecentSuspensionData> RecentSuspensions { get; set; }
    }
}
