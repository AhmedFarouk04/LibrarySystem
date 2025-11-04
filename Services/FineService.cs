using System;
using System.Collections.Generic;
using System.Linq;
using LibraryManagementSystem.Entities;
using LibraryManagementSystem.Interfaces;

namespace LibraryManagementSystem.Services
{
    public class FineService : IFineService
    {
        public decimal CalculateFine(BorrowRecord record)
        {
            if (record.ReturnDate == null)
                return 0;

            if (record.ReturnDate <= record.DueDate)
                return 0;

            var daysLate = (decimal)(record.ReturnDate.Value - record.DueDate).TotalDays;
            return daysLate * 5;
        }

        public decimal GetTotalFineForMember(int memberId, IEnumerable<BorrowRecord> records)
        {
            return records
                .Where(r => r.MemberId == memberId && r.Fine > 0)
                .Sum(r => r.Fine);
        }

        public IEnumerable<BorrowRecord> ListFines(IEnumerable<BorrowRecord> records)
        {
            return records.Where(r => r.Fine > 0);
        }
    }
}
