using ASI.Basecode.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
    }
}
