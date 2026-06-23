using System.Collections.Generic;
using ASI.Basecode.WebApp.Models.Shared;

namespace ASI.Basecode.WebApp.Models
{
    public class MemberCatalogViewModel
    {
        public string SearchTerm { get; set; }
        public int? SelectedGenreId { get; set; }
        public List<BookCardItem> Books { get; set; } = new();
        public PaginationMeta Pagination { get; set; } = new();
    }
}