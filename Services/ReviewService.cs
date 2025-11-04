using System;
using System.Collections.Generic;
using System.Linq;
using LibraryManagementSystem.Entities;
using LibraryManagementSystem.Interfaces;

namespace LibraryManagementSystem.Services
{
    public class ReviewService : IReviewService
    {
        private readonly List<BookReview> _reviews;
        private readonly List<Book> _books;
        private readonly List<Member> _members;

        public ReviewService(List<Book> books, List<Member> members)
        {
            _reviews = new List<BookReview>();
            _books = books;
            _members = members;
        }

        public void AddReview(BookReview review)
        {
            if (review == null)
                throw new ArgumentNullException(nameof(review));

            var member = _members.FirstOrDefault(m => m.Id == review.MemberId);
            var book = _books.FirstOrDefault(b => b.Id == review.BookId);

            if (member == null || book == null)
                throw new InvalidOperationException("Invalid member or book ID.");

            _reviews.Add(review);
        }

        public IEnumerable<BookReview> ListReviewsByBook(int bookId)
        {
            return _reviews.Where(r => r.BookId == bookId);
        }

        public double GetAverageRating(int bookId)
        {
            var reviews = _reviews.Where(r => r.BookId == bookId);
            if (!reviews.Any())
                return 0;

            return reviews.Average(r => r.Rating);
        }

        public IEnumerable<BookReview> ListReviewsByMember(int memberId)
        {
            return _reviews.Where(r => r.MemberId == memberId);
        }
    }
}
