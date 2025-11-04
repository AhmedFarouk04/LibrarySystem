using System;
using System.Collections.Generic;
using System.Linq;
using LibraryManagementSystem.Entities;
using LibraryManagementSystem.Interfaces;

namespace LibraryManagementSystem.Services
{
    public delegate void BookEventHandler(Book book, Member member);

    public class BorrowService : IBorrowService
    {
        private readonly List<BorrowRecord> _borrowRecords;
        private readonly List<Book> _books;
        private readonly List<Member> _members;
        private readonly IReservationService _reservationService;

        public event BookEventHandler? BookReturned;
        public event BookEventHandler? DueDateApproaching;

        public BorrowService(List<Book> books, List<Member> members, IReservationService reservationService)
        {
            _borrowRecords = new List<BorrowRecord>();
            _books = books;
            _members = members;
            _reservationService = reservationService;
        }

        public bool BorrowBook(int memberId, int bookId, DateTime borrowDate)
        {
            var member = _members.FirstOrDefault(m => m.Id == memberId);
            if (member == null)
                return false;

            var book = _books.FirstOrDefault(b => b.Id == bookId);
            if (book == null || book.AvailableCopies <= 0)
                return false;

            book.Borrow();
            var record = new BorrowRecord(_borrowRecords.Count + 1, bookId, memberId, book.LibraryId, borrowDate);
            _borrowRecords.Add(record);
            return true;
        }

        public bool ReturnBook(int memberId, int bookId, DateTime returnDate)
        {
            var record = _borrowRecords.FirstOrDefault(r => r.BookId == bookId && r.MemberId == memberId && r.ReturnDate == null);
            if (record == null)
                return false;

            record.MarkAsReturned(returnDate);

            var book = _books.FirstOrDefault(b => b.Id == bookId);
            var member = _members.FirstOrDefault(m => m.Id == memberId);

            if (book != null)
                book.Return();

            if (book != null && member != null)
                BookReturned?.Invoke(book, member);

            _reservationService.NotifyAvailability(bookId);

            return true;
        }

        public bool RenewBook(int memberId, int bookId, int extraDays)
        {
            var record = _borrowRecords.FirstOrDefault(r => r.BookId == bookId && r.MemberId == memberId && r.ReturnDate == null);
            if (record == null)
                return false;

            var newDueDate = record.DueDate.AddDays(extraDays);
            typeof(BorrowRecord)
                .GetProperty("DueDate")?
                .SetValue(record, newDueDate);

            return true;
        }

        public bool CheckAvailability(int bookId)
        {
            var book = _books.FirstOrDefault(b => b.Id == bookId);
            if (book == null)
                return false;

            return book.AvailableCopies > 0;
        }

        public IEnumerable<BorrowRecord> GetBorrowHistory(int memberId)
        {
            return _borrowRecords.Where(r => r.MemberId == memberId);
        }

        public IEnumerable<BorrowRecord> ListAllBorrowedBooks()
        {
            return _borrowRecords;
        }

        public void CheckDueDates()
        {
            foreach (var record in _borrowRecords)
            {
                if (record.ReturnDate != null)
                    continue;

                var book = _books.FirstOrDefault(b => b.Id == record.BookId);
                var member = _members.FirstOrDefault(m => m.Id == record.MemberId);
                if (book == null || member == null)
                    continue;

                var daysLeft = (record.DueDate - DateTime.Now).TotalDays;
                if (daysLeft <= 2 && daysLeft > 0)
                    DueDateApproaching?.Invoke(book, member);
            }
        }
    }
}
