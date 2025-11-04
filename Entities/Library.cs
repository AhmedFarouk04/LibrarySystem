using System;
using System.Collections.Generic;

namespace LibraryManagementSystem.Entities
{
    public class Library
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public string Address { get; private set; }
        public string Phone { get; private set; }
        public string Email { get; private set; }

        private readonly List<Book> _books = new();
        private readonly List<Member> _members = new();

        public IReadOnlyCollection<Book> Books => _books.AsReadOnly();
        public IReadOnlyCollection<Member> Members => _members.AsReadOnly();

        public Library(int id, string name, string address, string phone, string email)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Library name cannot be empty.");

            Id = id;
            Name = name;
            Address = address;
            Phone = phone;
            Email = email;
        }

        public void AddBook(Book book)
        {
            if (!_books.Contains(book))
                _books.Add(book);
        }

        public void AddMember(Member member)
        {
            if (!_members.Contains(member))
                _members.Add(member);
        }
    }
}
