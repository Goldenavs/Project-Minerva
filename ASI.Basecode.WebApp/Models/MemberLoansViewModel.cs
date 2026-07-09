using ASI.Basecode.Services.ServiceModels;
using System.Collections.Generic;

namespace ASI.Basecode.WebApp.Models
{
    public class MemberLoansViewModel
    {
        public List<LoanViewModel> CurrentLoans { get; set; } = new();
        public List<LoanViewModel> LoanHistory { get; set; } = new();
        public string ActiveTab { get; set; } = "Current"; // "Current" or "History"
        public string ActiveFilter { get; set; } = "All"; // e.g., "Active", "Overdue", etc.
        public int TotalCurrentLoansCount { get; set; }
        public int TotalHistoryLoansCount { get; set; }
        public Shared.PaginationMeta Pagination { get; set; }
    }
}