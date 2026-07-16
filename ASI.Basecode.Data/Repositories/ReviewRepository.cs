using ASI.Basecode.Data.Interfaces;
using ASI.Basecode.Data.Models;
using Basecode.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ASI.Basecode.Data.Repositories
{
    public class ReviewRepository : BaseRepository, IReviewRepository
    {
        public ReviewRepository(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public IQueryable<Review> GetReviewsByBookId(int bookId)
        {
            return this.GetDbSet<Review>().Where(x => x.BookId == bookId);
        }

        public void AddReview(Review review)
        {
            this.GetDbSet<Review>().Add(review);
            UnitOfWork.SaveChanges();
        }

        public Review GetReviewByUserAndBook(Guid userId, int bookId)
        {
            return this.GetDbSet<Review>().FirstOrDefault(x => x.UserId == userId && x.BookId == bookId);
        }

        public void UpdateReview(Review review)
        {
            this.GetDbSet<Review>().Update(review);
            UnitOfWork.SaveChanges();
        }
    }
}