using System.Collections.Generic;
using LibraryManagementSystem.Entities;

namespace LibraryManagementSystem.Interfaces
{
    public interface IReservationService
    {
        bool ReserveBook(int memberId, int bookId);
        bool CancelReservation(int reservationId);
        IEnumerable<Reservation> GetReservationsByMember(int memberId);
        IEnumerable<Reservation> GetReservationsByBook(int bookId);
        void NotifyAvailability(int bookId);
    }
}
