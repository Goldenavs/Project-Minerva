using System;
using ASI.Basecode.Services.ServiceModels;
using System.Collections.Generic;

namespace ASI.Basecode.WebApp.Models
{
    public class MemberBookDetailViewModel
    {
        // Holds the core details of the book (Title, Author, CoverImageURL, etc.)
        public BookViewModel BookDetails { get; set; }

        // Whether the book has any available copies for borrowing
        public bool IsAvailable { get; set; }

        // Holds the historical community reviews list
        public List<ReviewViewModel> Reviews { get; set; } = new();

        // Inventory copy variables
        public int AvailableCopies { get; set; }
        public int TotalCopies { get; set; }

        // Loan constraint variables
        public string BorrowRestrictionReason { get; set; }

        public int TotalReviewCount { get; set; }
        public double AverageRating { get; set; }

        // The review left by the current logged-in user, if any
        public ReviewViewModel UserReview { get; set; }

        public DateTime? EarliestReturnDate { get; set; }
        public int? LoansAvailable { get; set; }
        
        // Indicates if the user has borrowed the book and can leave a review
        public bool HasBorrowedBook { get; set; }
    }
}