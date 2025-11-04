using System.Collections.Generic;
using LibraryManagementSystem.Entities;

namespace LibraryManagementSystem.Interfaces
{
    public interface IReviewService
    {
        void AddReview(BookReview review);
        IEnumerable<BookReview> ListReviewsByBook(int bookId);
        double GetAverageRating(int bookId);
        IEnumerable<BookReview> ListReviewsByMember(int memberId);
    }
}
