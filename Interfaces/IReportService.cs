using System.Collections.Generic;
using LibraryManagementSystem.Entities;

namespace LibraryManagementSystem.Interfaces
{
    public interface IReportService
    {
        IEnumerable<(Book Book, int BorrowCount)> GetMostBorrowedBooks(IEnumerable<Book> books, IEnumerable<BorrowRecord> records, int top = 5);
        IEnumerable<(Member Member, int BorrowCount)> GetTopReaders(IEnumerable<Member> members, IEnumerable<BorrowRecord> records, int top = 5);
        int GetTotalBorrowedBooks(IEnumerable<BorrowRecord> records);
        double GetBorrowPercentage(IEnumerable<Book> books, IEnumerable<BorrowRecord> records);
    }
}
