using System.Collections.Generic;
using ASI.Basecode.Services.ServiceModels;

namespace ASI.Basecode.WebApp.Models.Admin
{
    public class AdminDashboardViewModel
    {
        public int TotalUniqueTitles { get; set; }
        public int TotalPhysicalCopies { get; set; }
        public int ActiveLoans { get; set; }
        public int OverdueItems { get; set; }

        public InventoryStatusStat InventoryStatus { get; set; }
        public List<BorrowingTrendPoint> BorrowingTrend { get; set; }
        public List<TopBorrowedBook> TopBorrowedBooks { get; set; }
        public List<RecentActivityItem> RecentActivity { get; set; }

        public int SelectedTopN { get; set; }
        public int SelectedTrendMonths { get; set; }

        public double BorrowingTrendPercentageChange { get; set; }
        public bool BorrowingTrendIsPositive { get; set; }
    }
}
