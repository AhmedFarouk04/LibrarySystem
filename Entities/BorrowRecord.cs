using System;

namespace LibraryManagementSystem.Entities
{
    public class BorrowRecord
    {
        public int Id { get; private set; }
        public int BookId { get; private set; }
        public int MemberId { get; private set; }
        public int LibraryId { get; private set; }
        public DateTime BorrowDate { get; private set; }
        public DateTime DueDate { get; private set; }
        public DateTime? ReturnDate { get; private set; }
        public decimal Fine { get; private set; }

        public BorrowRecord(int id, int bookId, int memberId, int libraryId, DateTime borrowDate, int days = 14)
        {
            Id = id;
            BookId = bookId;
            MemberId = memberId;
            LibraryId = libraryId;
            BorrowDate = borrowDate;
            DueDate = borrowDate.AddDays(days);
        }

        public void MarkAsReturned(DateTime returnDate)
        {
            ReturnDate = returnDate;
            if (ReturnDate > DueDate)
                Fine = (decimal)(ReturnDate.Value - DueDate).TotalDays * 5; // 5 units/day
        }
    }
}
