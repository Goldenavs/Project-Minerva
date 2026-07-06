using System;

namespace ASI.Basecode.WebApp.Models.Shared
{
    public class BookCardItem
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string CoverImageURL { get; set; }
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }
        public double AverageRating { get; set; }
        public DateTime? EarliestReturnDate { get; set; }
    }
}
