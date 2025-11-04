using System;
using System.Collections.Generic;
using System.Linq;
using LibraryManagementSystem.Entities;
using LibraryManagementSystem.Interfaces;

namespace LibraryManagementSystem.Services
{
    public class BookService : IBookService
    {
        private readonly List<Book> _books;

        public BookService()
        {
            _books = new List<Book>();
        }

        public void AddBook(Book book)
        {
            if (book == null)
                throw new ArgumentNullException(nameof(book));

            if (_books.Any(b => b.Id == book.Id))
                throw new InvalidOperationException("Book with the same ID already exists.");

            _books.Add(book);
        }

        public bool RemoveBook(int bookId)
        {
            var book = _books.FirstOrDefault(b => b.Id == bookId);
            if (book == null)
                return false;

            _books.Remove(book);
            return true;
        }

        public bool UpdateBook(int bookId, string title, string author, Category category)
        {
            var book = _books.FirstOrDefault(b => b.Id == bookId);
            if (book == null)
                return false;

            book.UpdateInfo(title, author, category);
            return true;
        }

        public IEnumerable<Book> ListAllBooks()
        {
            return _books;
        }

        public Book? GetBookDetails(int bookId)
        {
            return _books.FirstOrDefault(b => b.Id == bookId);
        }

        public IEnumerable<Book> SearchBook(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return Enumerable.Empty<Book>();

            keyword = keyword.ToLower();
            return _books.Where(b =>
                b.Title.ToLower().Contains(keyword) ||
                b.Author.ToLower().Contains(keyword) ||
                b.ISBN.ToLower().Contains(keyword) ||
                b.Category.Name.ToLower().Contains(keyword));
        }

        public IEnumerable<Book> ListBooksByCategory(Category category)
        {
            if (category == null)
                return Enumerable.Empty<Book>();

            return _books.Where(b => b.Category == category);
        }

        public bool CheckAvailability(int bookId)
        {
            var book = _books.FirstOrDefault(b => b.Id == bookId);
            if (book == null)
                return false;

            return book.AvailableCopies > 0;
        }
    }
}
