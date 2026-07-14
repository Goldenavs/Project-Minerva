using ASI.Basecode.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ASI.Basecode.Data.Interfaces
{
    public interface IBookRepository
    {
        IQueryable<Book> GetBooks();
        Book GetBookById(int id);
        void AddBook(Book book);
        void AddBooks(IEnumerable<Book> books);
        void UpdateBook(Book book);
        void DeleteBook(Book book);
        void AddBookCopies(IEnumerable<BookCopy> copies);
        BookCopy GetBookCopyById(Guid id);
        void UpdateBookCopy(BookCopy copy);
        void UpdateBookCopies(IEnumerable<BookCopy> copies);

        // --- REVIEWS ---
        IQueryable<Review> GetReviewsByBookId(int bookId);
        void AddReview(Review review);
        Review GetReviewByUserAndBook(Guid userId, int bookId);
        void UpdateReview(Review review);

        // --- MY LOANS ---
        // Added this to allow fetching loan history
        IQueryable<Loan> GetLoans();

        // --- DASHBOARD ---
        int GetTotalUniqueTitles();
        int GetTotalPhysicalCopies();
        (int Available, int Borrowed) GetInventoryStatusOverview();
    }
}