using System;

namespace LibraryManagementSystem.Entities
{
    public class BookReview
    {
        public int Id { get; private set; }
        public int BookId { get; private set; }
        public int MemberId { get; private set; }
        public int Rating { get; private set; }
        public string Comment { get; private set; }
        public DateTime ReviewDate { get; private set; }

        public BookReview(int id, int bookId, int memberId, int rating, string comment)
        {
            if (rating < 1 || rating > 5)
                throw new ArgumentOutOfRangeException(nameof(rating), "Rating must be between 1 and 5.");

            Id = id;
            BookId = bookId;
            MemberId = memberId;
            Rating = rating;
            Comment = comment;
            ReviewDate = DateTime.Now;
        }
    }
}
