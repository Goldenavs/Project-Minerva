using ASI.Basecode.Data.Interfaces;
using ASI.Basecode.Data.Models;
using Basecode.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ASI.Basecode.Data.Repositories
{
    public class BookRepository : BaseRepository, IBookRepository
    {
        public BookRepository(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public IQueryable<Book> GetBooks()
        {
            return this.GetDbSet<Book>().Where(x => !x.IsDeleted);
        }

        public Book GetBookById(int id)
        {
            return this.GetDbSet<Book>().FirstOrDefault(x => x.Id == id && !x.IsDeleted);
        }

        public void AddBook(Book book)
        {
            this.GetDbSet<Book>().Add(book);
            UnitOfWork.SaveChanges();
        }

        public void AddBooks(IEnumerable<Book> books)
        {
            this.GetDbSet<Book>().AddRange(books);
            UnitOfWork.SaveChanges();
        }

        public void UpdateBook(Book book)
        {
            this.GetDbSet<Book>().Update(book);
            UnitOfWork.SaveChanges();
        }

        public void DeleteBook(Book book)
        {
            book.IsDeleted = true;
            book.DeletedAt = DateTime.UtcNow;
            this.GetDbSet<Book>().Update(book);
            UnitOfWork.SaveChanges();
        }

        public void AddBookCopies(IEnumerable<BookCopy> copies)
        {
            this.GetDbSet<BookCopy>().AddRange(copies);
            UnitOfWork.SaveChanges();
        }

        public BookCopy GetBookCopyById(Guid id)
        {
            return this.GetDbSet<BookCopy>().FirstOrDefault(x => x.Id == id && !x.IsDeleted);
        }

        public void UpdateBookCopy(BookCopy copy)
        {
            this.GetDbSet<BookCopy>().Update(copy);
            UnitOfWork.SaveChanges();
        }

        public void UpdateBookCopies(IEnumerable<BookCopy> copies)
        {
            this.GetDbSet<BookCopy>().UpdateRange(copies);
            this.UnitOfWork.SaveChanges();
        }

        // --- REVIEWS ---
        public IQueryable<Review> GetReviewsByBookId(int bookId)
        {
            return this.GetDbSet<Review>().Where(x => x.BookId == bookId);
        }

        public void AddReview(Review review)
        {
            this.GetDbSet<Review>().Add(review);
            UnitOfWork.SaveChanges();
        }

        public Review GetReviewByUserAndBook(Guid userId, int bookId)
        {
            return this.GetDbSet<Review>().FirstOrDefault(x => x.UserId == userId && x.BookId == bookId);
        }

        public void UpdateReview(Review review)
        {
            this.GetDbSet<Review>().Update(review);
            UnitOfWork.SaveChanges();
        }

        // --- MY LOANS ---
        public IQueryable<Loan> GetLoans()
        {
            // Returns the collection of loans from your DbContext
            return this.GetDbSet<Loan>();
        }

        // --- DASHBOARD ---
        public int GetTotalUniqueTitles()
        {
            return this.GetDbSet<Book>().Count(x => !x.IsDeleted);
        }

        public int GetTotalPhysicalCopies()
        {
            return this.GetDbSet<BookCopy>().Count(x => !x.IsDeleted);
        }

        public (int Available, int Borrowed) GetInventoryStatusOverview()
        {
            var copies = this.GetDbSet<BookCopy>().Where(x => !x.IsDeleted);
            var available = copies.Count(x => x.Status == ASI.Basecode.Resources.Constants.Enums.BookStatus.Available);
            var borrowed = copies.Count(x => x.Status == ASI.Basecode.Resources.Constants.Enums.BookStatus.Borrowed);
            
            return (available, borrowed);
        }
    }
}