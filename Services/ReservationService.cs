using System;
using System.Collections.Generic;
using System.Linq;
using LibraryManagementSystem.Entities;
using LibraryManagementSystem.Interfaces;

namespace LibraryManagementSystem.Services
{
    public class ReservationService : IReservationService
    {
        private readonly List<Reservation> _reservations;
        private readonly List<Book> _books;
        private readonly List<Member> _members;

        public ReservationService(List<Book> books, List<Member> members)
        {
            _reservations = new List<Reservation>();
            _books = books;
            _members = members;
        }

        public bool ReserveBook(int memberId, int bookId)
        {
            var member = _members.FirstOrDefault(m => m.Id == memberId);
            var book = _books.FirstOrDefault(b => b.Id == bookId);

            if (member == null || book == null)
                return false;

            if (book.AvailableCopies > 0)
                return false;

            if (_reservations.Any(r => r.BookId == bookId && r.MemberId == memberId))
                return false;

            var reservation = new Reservation(_reservations.Count + 1, bookId, memberId);
            _reservations.Add(reservation);
            return true;
        }

        public bool CancelReservation(int reservationId)
        {
            var reservation = _reservations.FirstOrDefault(r => r.Id == reservationId);
            if (reservation == null)
                return false;

            _reservations.Remove(reservation);
            return true;
        }

        public IEnumerable<Reservation> GetReservationsByMember(int memberId)
        {
            return _reservations.Where(r => r.MemberId == memberId);
        }

        public IEnumerable<Reservation> GetReservationsByBook(int bookId)
        {
            return _reservations.Where(r => r.BookId == bookId);
        }

        public void NotifyAvailability(int bookId)
        {
            var pendingReservations = _reservations
                .Where(r => r.BookId == bookId && !r.IsNotified)
                .ToList();

            foreach (var reservation in pendingReservations)
            {
                var member = _members.FirstOrDefault(m => m.Id == reservation.MemberId);
                if (member != null)
                    Console.WriteLine($"Notification: Book '{bookId}' is now available for {member.Name}.");

                reservation.MarkNotified();
            }
        }
    }
}
