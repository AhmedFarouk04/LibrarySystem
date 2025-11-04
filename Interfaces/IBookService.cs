using LibraryManagementSystem.Entities;
using System.Collections.Generic;

namespace LibraryManagementSystem.Interfaces
{
    public interface IBookService
    {
        void AddBook(Book book);
        bool RemoveBook(int bookId);
        bool UpdateBook(int bookId, string title, string author, Category category);

        IEnumerable<Book> ListAllBooks();
        Book? GetBookDetails(int bookId);
        IEnumerable<Book> SearchBook(string keyword); 

        IEnumerable<Book> ListBooksByCategory(Category category);
        bool CheckAvailability(int bookId);
    }
}
