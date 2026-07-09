using ASI.Basecode.Services.ServiceModels;
using ASI.Basecode.WebApp.Models.Shared;
using System.Collections.Generic;

namespace ASI.Basecode.WebApp.Models
{
    public class MemberCatalogViewModel
    {
        // Holds the list of books to display on the grid
        public List<BookCardItem> Books { get; set; } = new();

        // Holds the genres to display on the sidebar/dropdown
        public List<GenreViewModel> Genres { get; set; } = new();

        // Search and filter state
        public string SearchQuery { get; set; }
        public int? ActiveGenreId { get; set; }

        // Pagination tracking
        public PaginationMeta Pagination { get; set; }

        // User loan tracking
        public int? LoansAvailable { get; set; }
        public string BorrowRestrictionReason { get; set; }
    }
}