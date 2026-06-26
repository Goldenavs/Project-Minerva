using System;

namespace ASI.Basecode.Services.ServiceModels
{
    public class BorrowingTrendPoint
    {
        public DateTime Date { get; set; }
        public int BorrowCount { get; set; }
    }

    public class InventoryStatusStat
    {
        public int AvailableCount { get; set; }
        public int BorrowedCount { get; set; }
    }

    public class TopBorrowedBook
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public int BorrowCount { get; set; }
    }

    public class RecentActivityItem
    {
        public string Description { get; set; }
        public DateTime Timestamp { get; set; }
        public string IconClass { get; set; }
    }
}
