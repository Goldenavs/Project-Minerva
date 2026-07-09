using System;
using System.Collections.Generic;

namespace ASI.Basecode.Services.ServiceModels
{
    public class AdminBookDetailViewModel
    {
        public BookViewModel Book { get; set; }
        public List<BookCopyViewModel> Copies { get; set; }
        public List<ReviewViewModel> Reviews { get; set; } = new();
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }
        public int TotalReviewCount { get; set; }
        public double AverageRating { get; set; }
    }
}
