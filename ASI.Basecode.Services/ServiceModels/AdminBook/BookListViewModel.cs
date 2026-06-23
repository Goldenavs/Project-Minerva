using System.Collections.Generic;

namespace ASI.Basecode.Services.ServiceModels
{
    public class BookListViewModel
    {
        public List<BookViewModel> Books { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int TotalCount { get; set; }
        public int PageSize { get; set; }
        public List<GenreViewModel> Genres { get; set; }
    }
}
