using System.Collections.Generic;
using LibraryManagementSystem.Entities;

namespace LibraryManagementSystem.Interfaces
{
    public interface IRecommendationService
    {
        IEnumerable<Book> RecommendByCategory(int memberId, IEnumerable<Book> allBooks, IEnumerable<BorrowRecord> borrowRecords);
        IEnumerable<Book> RecommendByAuthor(int memberId, IEnumerable<Book> allBooks, IEnumerable<BorrowRecord> borrowRecords);
    }
}
