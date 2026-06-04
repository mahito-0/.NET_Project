using DAL.EF.Tables;

namespace DAL.Interfaces
{
    public interface IReviewRepo
    {
        bool AddReview(Review review);
        List<Review> Get();
        Review Get(int id);
        List<Review> GetByRevieweeId(int revieweeId);
        IQueryable<Review> GetQueryable();
    }
}
