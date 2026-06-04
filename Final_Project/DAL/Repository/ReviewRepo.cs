using System.Linq;
using DAL.EF;
using DAL.EF.Tables;
using DAL.Interfaces;

namespace DAL.Repository
{
    public class ReviewRepo : IReviewRepo
    {
        ShobkaajDbContext db;

        public ReviewRepo(ShobkaajDbContext db)
        {
            this.db = db;
        }

        public bool AddReview(Review review)
        {
            db.Reviews.Add(review);
            return db.SaveChanges() > 0;
        }

        public List<Review> Get()
        { 
            return db.Reviews.ToList();
        }

        public Review Get(int id)
        {
            return db.Reviews.Find(id);
        }

        public List<Review> GetByRevieweeId(int revieweeId)
        {
            return db.Reviews.Where(r => r.RevieweeId == revieweeId).ToList();
        }

        public IQueryable<Review> GetQueryable()
        {
            return db.Reviews.AsQueryable();
        }
    } 
}
