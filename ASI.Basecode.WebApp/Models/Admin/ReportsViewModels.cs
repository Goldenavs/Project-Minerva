using ASI.Basecode.Services.ServiceModels;
using System;
using System.Collections.Generic;

namespace ASI.Basecode.WebApp.Models.Admin
{
    public class ReportsHubViewModel
    {
        public ReportRequestModel BorrowingRequest { get; set; }
        public ReportRequestModel MemberRequest { get; set; }
    }

    public class ReportRequestModel
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }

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
        public List<RecentActivityData> RecentActivity { get; set; }
    }
    
    public class RecentActivityData
    {
        public string Action { get; set; }
        public string Description { get; set; }
        public string ActionType { get; set; } // e.g. "Deleted", "Waived", "Created"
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
        public List<InventoryHealthData> HealthIssues { get; set; }
        public List<RecentAdditionData> RecentAdditions { get; set; }
    }
    
    public class InventoryHealthData
    {
        public string Issue { get; set; }
        public string ItemsAffected { get; set; }
    }
    
    public class RecentAdditionData
    {
        public string Title { get; set; }
        public int Quantity { get; set; }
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
    
    public class RecentSuspensionData
    {
        public string MemberName { get; set; }
        public string Reason { get; set; }
    }
}
