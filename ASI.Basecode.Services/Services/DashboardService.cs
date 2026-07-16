using System;
using System.Linq;
using ASI.Basecode.Services.Interfaces;
using ASI.Basecode.Services.ServiceModels;

namespace ASI.Basecode.Services.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IBookService _bookService;
        private readonly ILoanService _loanService;
        private readonly IAdminLogService _adminLogService;

        public DashboardService(IBookService bookService, ILoanService loanService, IAdminLogService adminLogService)
        {
            _bookService = bookService;
            _loanService = loanService;
            _adminLogService = adminLogService;
        }

        public DashboardViewModel GetDashboardData(int topN = 5, int trendMonths = 6)
        {
            var inventoryOverview = _bookService.GetInventoryStatusOverview();

            var end = DateTime.UtcNow;
            var startTemp = end.AddMonths(-trendMonths + 1);
            var start = new DateTime(startTemp.Year, startTemp.Month, 1);
            var currentTrend = _loanService.GetBorrowingTrends(start, end, "Monthly");
            var currentTotal = currentTrend.Sum(t => t.BorrowCount);

            var previousStartTemp = start.AddMonths(-trendMonths);
            var previousStart = new DateTime(previousStartTemp.Year, previousStartTemp.Month, 1);
            var previousEnd = start.AddDays(-1);
            var previousTrend = _loanService.GetBorrowingTrends(previousStart, previousEnd, "Monthly");
            var previousTotal = previousTrend.Sum(t => t.BorrowCount);

            double percentageChange = 0;
            if (previousTotal > 0)
            {
                percentageChange = ((double)(currentTotal - previousTotal) / previousTotal) * 100;
            }
            else if (currentTotal > 0)
            {
                percentageChange = 100;
            }

            return new DashboardViewModel
            {
                TotalUniqueTitles = _bookService.GetTotalUniqueTitles(),
                TotalPhysicalCopies = _bookService.GetTotalPhysicalCopies(),
                ActiveLoans = _loanService.GetActiveLoansCount(),
                OverdueItems = _loanService.GetOverdueItemsCount(),

                InventoryStatus = new InventoryStatusStat
                {
                    AvailableCount = inventoryOverview.Available,
                    BorrowedCount = inventoryOverview.Borrowed
                },
                BorrowingTrend = currentTrend,
                BorrowingTrendPercentageChange = percentageChange,
                BorrowingTrendIsPositive = percentageChange >= 0,
                TopBorrowedBooks = _loanService.GetTopBorrowedBooks(topN),
                RecentActivity = _adminLogService.GetRecentActivity(5),

                SelectedTopN = topN,
                SelectedTrendMonths = trendMonths
            };
        }
    }
}
