using System;
using System.Collections.Generic;
using System.Linq;
using ASI.Basecode.Data.Interfaces;
using ASI.Basecode.Data.Models;
using ASI.Basecode.Resources.Constants;
using Basecode.Data.Repositories;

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
            var available = copies.Count(x => x.Status == Enums.BookStatus.Available);
            var borrowed = copies.Count(x => x.Status == Enums.BookStatus.Borrowed);

            return (available, borrowed);
        }
    }
}