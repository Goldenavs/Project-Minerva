using ASI.Basecode.Services.ServiceModels;
using ASI.Basecode.WebApp.Models.Shared;
using System.Collections.Generic;

namespace ASI.Basecode.WebApp.Models
{
    public class MemberCatalogViewModel
    {
        // Holds the list of books to display on the grid
        public List<BookViewModel> Books { get; set; } = new();

        // Holds the genres to display on the left sidebar
        public List<GenreViewModel> Genres { get; set; } = new();

        // Pagination tracking properties
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public PaginationMeta Pagination { get; set; }
    }
}