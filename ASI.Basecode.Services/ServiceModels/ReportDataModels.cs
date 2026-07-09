using System;

namespace ASI.Basecode.Services.ServiceModels
{
    // For Bar/Donut Charts
    public class TopBookData { public string Title { get; set; } public int BorrowCount { get; set; } }
    public class TopMemberData { public string MemberName { get; set; } public int TotalLoans { get; set; } }
    public class GenreCountData { public string Genre { get; set; } public int TitleCount { get; set; } }
    public class TopFinesData { public string MemberName { get; set; } public decimal UnpaidAmount { get; set; } }

    // For Donut Distributions
    public class LoanStatusDistribution { public int Returned { get; set; } public int Active { get; set; } public int Overdue { get; set; } public int Lost { get; set; } }
    public class CopyStatusDistribution { public int Available { get; set; } public int Borrowed { get; set; } public int Maintenance { get; set; } public int Discontinued { get; set; } public int Lost { get; set; } }

    // For Time/Line Charts
    public class TimeTrendData { public string Label { get; set; } public int Count { get; set; } }

    // For Data Tables
    public class DiscontinuedCopyItem { public string Title { get; set; } public string AccessionNumber { get; set; } public string ConditionRemarks { get; set; } }
}
