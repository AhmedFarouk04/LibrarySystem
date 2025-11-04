using System;
using System.Collections.Generic;

namespace LibraryManagementSystem.Entities
{
    public class Category
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public string Description { get; private set; }

        private readonly List<Book> _books = new();
        public IReadOnlyCollection<Book> Books => _books.AsReadOnly();

        public Category(int id, string name, string description = "")
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Category name cannot be empty.");

            Id = id;
            Name = name;
            Description = description;
        }

        public void AddBook(Book book)
        {
            if (!_books.Contains(book))
                _books.Add(book);
        }

        public void RemoveBook(Book book)
        {
            if (_books.Contains(book))
                _books.Remove(book);
        }

        public void UpdateInfo(string name, string description)
        {
            if (!string.IsNullOrWhiteSpace(name))
                Name = name;
            Description = description;
        }
    }
}
