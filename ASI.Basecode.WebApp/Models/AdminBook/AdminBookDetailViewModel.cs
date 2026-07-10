using System.Collections.Generic;
using ASI.Basecode.Services.ServiceModels;

namespace ASI.Basecode.WebApp.Models.AdminBook
{
    public class AdminBookDetailViewModel
    {
        public BookViewModel BookDetails { get; set; }
        public List<BookCopyViewModel> Copies { get; set; }
        public int AvailableCopies { get; set; }
        public int TotalCopies { get; set; }
        public Shared.PaginationMeta Pagination { get; set; }
    }
}
