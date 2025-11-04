using System;

namespace LibraryManagementSystem.Entities
{
    public class Book
    {
        public int Id { get; private set; }
        public string Title { get; private set; }
        public string Author { get; private set; }
        public string ISBN { get; private set; }
        public Category Category { get; private set; }
        public int TotalCopies { get; private set; }
        public int AvailableCopies { get; private set; }
        public int LibraryId { get; private set; }

        public Book(int id, string title, string author, string isbn, Category category, int totalCopies, int libraryId)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Book title cannot be empty.");

            Id = id;
            Title = title;
            Author = author;
            ISBN = isbn;
            Category = category;
            TotalCopies = totalCopies;
            AvailableCopies = totalCopies;
            LibraryId = libraryId;
        }

        public void Borrow()
        {
            if (AvailableCopies <= 0)
                throw new InvalidOperationException($"No available copies for '{Title}'.");
            AvailableCopies--;
        }

        public void Return()
        {
            if (AvailableCopies < TotalCopies)
                AvailableCopies++;
        }

        public void UpdateInfo(string title, string author, Category category)
        {
            if (!string.IsNullOrWhiteSpace(title))
                Title = title;
            if (!string.IsNullOrWhiteSpace(author))
                Author = author;
            Category = category;
        }

        public void AssignCategory(Category category)
        {
            Category = category;
        }
    }
}
