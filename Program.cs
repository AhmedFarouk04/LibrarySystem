using System;
using System.Collections.Generic;
using LibraryManagementSystem.Entities;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem
{
    public class Program
    {
        public static void Main()
        {
            var categories = new List<Category>
            {
                new Category(1, "Novel", "Fiction stories"),
                new Category(2, "Self-Help", "Personal development")
            };

            var books = new List<Book>
            {
                new Book(1, "The Alchemist", "Paulo Coelho", "ISBN-1111", categories[0], 3, 1),
                new Book(2, "Atomic Habits", "James Clear", "ISBN-2222", categories[1], 2, 1)
            };

            var members = new List<Member>
            {
                new Member(1, "Ahmed", "ahmed@email.com", "0100000001", 1),
                new Member(2, "Sara",  "sara@email.com",  "0100000002", 1)
            };

            var reservationService = new ReservationService(books, members);
            var borrowService = new BorrowService(books, members, reservationService);
            var notificationService = new NotificationService();

            borrowService.BookReturned += notificationService.OnBookReturned;
            borrowService.DueDateApproaching += notificationService.OnDueDateApproaching;

            borrowService.BorrowBook(1, 1, DateTime.Now.AddDays(-10));   
            borrowService.ReturnBook(1, 1, DateTime.Now);               

            borrowService.BorrowBook(2, 2, DateTime.Now.AddDays(-12)); 
            borrowService.CheckDueDates();                              
        }
    }
}
