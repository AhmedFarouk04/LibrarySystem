using System.Collections.Generic;
using LibraryManagementSystem.Entities;

namespace LibraryManagementSystem.Interfaces
{
    public interface IFineService
    {
        decimal CalculateFine(BorrowRecord record);
        decimal GetTotalFineForMember(int memberId, IEnumerable<BorrowRecord> records);
        IEnumerable<BorrowRecord> ListFines(IEnumerable<BorrowRecord> records);
    }
}
