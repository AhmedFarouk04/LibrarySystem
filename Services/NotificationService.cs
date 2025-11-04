using System;
using LibraryManagementSystem.Entities;

namespace LibraryManagementSystem.Services
{
    public class NotificationService
    {
        public void OnBookReturned(Book book, Member member)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($" Notification: '{member.Name}' has returned '{book.Title}'.");
            Console.ResetColor();
        }

        public void OnDueDateApproaching(Book book, Member member)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($" Reminder: '{member.Name}', please return '{book.Title}' soon. Due in less than 2 days!");
            Console.ResetColor();
        }
    }
}
