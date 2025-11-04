using System.Collections.Generic;
using System.Linq;
using LibraryManagementSystem.Entities;
using LibraryManagementSystem.Interfaces;

namespace LibraryManagementSystem.Services
{
    public class RecommendationService : IRecommendationService
    {
        public IEnumerable<Book> RecommendByCategory(int memberId, IEnumerable<Book> allBooks, IEnumerable<BorrowRecord> borrowRecords)
        {
            var borrowedBookIds = borrowRecords
                .Where(r => r.MemberId == memberId)
                .Select(r => r.BookId)
                .ToHashSet();

            var borrowedCategories = allBooks
                .Where(b => borrowedBookIds.Contains(b.Id))
                .Select(b => b.Category.Id)
                .Distinct()
                .ToHashSet();

            return allBooks
                .Where(b => borrowedCategories.Contains(b.Category.Id) && !borrowedBookIds.Contains(b.Id))
                .Take(5);
        }

        public IEnumerable<Book> RecommendByAuthor(int memberId, IEnumerable<Book> allBooks, IEnumerable<BorrowRecord> borrowRecords)
        {
            var borrowedBookIds = borrowRecords
                .Where(r => r.MemberId == memberId)
                .Select(r => r.BookId)
                .ToHashSet();

            var borrowedAuthors = allBooks
                .Where(b => borrowedBookIds.Contains(b.Id))
                .Select(b => b.Author.ToLower())
                .Distinct()
                .ToHashSet();

            return allBooks
                .Where(b => borrowedAuthors.Contains(b.Author.ToLower()) && !borrowedBookIds.Contains(b.Id))
                .Take(5);
        }
    }
}
