using System;

namespace LibraryManagementSystem.Entities
{
    public class Reservation
    {
        public int Id { get; private set; }
        public int BookId { get; private set; }
        public int MemberId { get; private set; }
        public DateTime ReservationDate { get; private set; }
        public bool IsNotified { get; private set; }

        public Reservation(int id, int bookId, int memberId)
        {
            Id = id;
            BookId = bookId;
            MemberId = memberId;
            ReservationDate = DateTime.Now;
            IsNotified = false;
        }

        public void MarkNotified()
        {
            IsNotified = true;
        }
    }
}
