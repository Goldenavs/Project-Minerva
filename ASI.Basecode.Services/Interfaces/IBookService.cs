using ASI.Basecode.Data.Models;
using ASI.Basecode.Services.ServiceModels;
using System;
using System.Collections.Generic;
using static ASI.Basecode.Resources.Constants.Enums;

namespace ASI.Basecode.Services.Interfaces
{
    public interface IBookService
    {
        BookListViewModel GetBookList(string search, int? genreId, BookAvailabilityStatus? status, int page, int? pageSize = null);
        AdminBookDetailViewModel GetBookDetails(int bookId, int page = 1, int pageSize = 10);
        List<FeaturedBookViewModel> GetFeaturedBooks(int count);
        void CreateBook(EditBookViewModel model);
        void UpdateBook(EditBookViewModel model);
        (bool Success, string ErrorMessage) DeleteBook(int bookId);
        (bool Success, string ErrorMessage) DiscontinueBook(int bookId);
        void AddBookCopies(int bookId, int numberOfCopies);
        (bool Success, string ErrorMessage) UpdateBookCopyStatus(Guid copyId, BookStatus status);
        void UpdateBookCopyRemarks(Guid copyId, string conditionRemarks);
        void BulkImportBooks(System.IO.Stream csvStream);
        byte[] ExportBooksCsv(string search, int? genreId, BookAvailabilityStatus? status);

        // --- ADDED FOR THE REVIEWS BACKEND COMPONENT ---
        List<ReviewViewModel> GetBookReviews(int bookId, int skip, int take);
        void AddBookReview(ReviewViewModel model);
        ReviewViewModel GetReviewByUserAndBook(Guid userId, int bookId);
        void UpdateReview(ReviewViewModel review);

        // --- ADDED FOR THE BORROWING SYSTEM TRANSCRIPTIONS ---
        (bool Success, string ErrorMessage) BorrowBook(int bookId, Guid userId);

        // --- DASHBOARD ---
        int GetTotalUniqueTitles();
        int GetTotalPhysicalCopies();
        (int Available, int Borrowed) GetInventoryStatusOverview();
    }
}