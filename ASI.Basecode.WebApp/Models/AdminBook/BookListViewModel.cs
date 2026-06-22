using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using ASI.Basecode.Resources.Constants;
using ASI.Basecode.WebApp.Models.Shared;

namespace ASI.Basecode.WebApp.Models.AdminBook
{
    public class BookListViewModel
    {
        public List<BookSummaryItem> Books { get; set; }
        public string SearchQuery { get; set; }
        public int? GenreFilterId { get; set; }
        public Enums.BookAvailabilityStatus? StatusFilter { get; set; }
        public List<SelectListItem> GenreOptions { get; set; }
        public PaginationMeta Pagination { get; set; }
    }
}
