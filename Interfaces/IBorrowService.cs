using System;
using System.Collections.Generic;
using LibraryManagementSystem.Entities;

namespace LibraryManagementSystem.Interfaces
{
    public interface IBorrowService
    {
        bool BorrowBook(int memberId, int bookId, DateTime borrowDate);
        bool ReturnBook(int memberId, int bookId, DateTime returnDate);
        bool RenewBook(int memberId, int bookId, int extraDays);
        bool CheckAvailability(int bookId);
        IEnumerable<BorrowRecord> GetBorrowHistory(int memberId);
        IEnumerable<BorrowRecord> ListAllBorrowedBooks();
    }
}
