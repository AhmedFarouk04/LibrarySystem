using System.Collections.Generic;
using System.Linq;
using LibraryManagementSystem.Entities;
using LibraryManagementSystem.Interfaces;

namespace LibraryManagementSystem.Services
{
    public class ReportService : IReportService
    {
        public IEnumerable<(Book Book, int BorrowCount)> GetMostBorrowedBooks(IEnumerable<Book> books, IEnumerable<BorrowRecord> records, int top = 5)
        {
            var query = records
                .GroupBy(r => r.BookId)
                .Select(g => new { BookId = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(top)
                .ToList();

            return query
                .Join(books, q => q.BookId, b => b.Id, (q, b) => (b, q.Count));
        }

        public IEnumerable<(Member Member, int BorrowCount)> GetTopReaders(IEnumerable<Member> members, IEnumerable<BorrowRecord> records, int top = 5)
        {
            var query = records
                .GroupBy(r => r.MemberId)
                .Select(g => new { MemberId = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(top)
                .ToList();

            return query
                .Join(members, q => q.MemberId, m => m.Id, (q, m) => (m, q.Count));
        }

        public int GetTotalBorrowedBooks(IEnumerable<BorrowRecord> records)
        {
            return records.Count(r => r.ReturnDate == null);
        }

        public double GetBorrowPercentage(IEnumerable<Book> books, IEnumerable<BorrowRecord> records)
        {
            int totalBooks = books.Sum(b => b.TotalCopies);
            int borrowedBooks = records.Count(r => r.ReturnDate == null);
            if (totalBooks == 0)
                return 0;

            return (double)borrowedBooks / totalBooks * 100;
        }
    }
}
