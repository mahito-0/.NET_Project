using System.Linq;
using DAL.EF;
using DAL.EF.Tables;
using DAL.Interfaces;

namespace DAL.Repository
{
    public class ApplicationRepo : IApplicationRepo
    {
        ShobkaajDbContext db;
        public ApplicationRepo(ShobkaajDbContext db)
        {
            this.db = db;
        }

        public List<Application> Get()
        {
            return db.Applications.ToList();
        }

        public Application Get(int id)
        {
            return db.Applications.Find(id);
        }

        public Application Get(int jobId, int workerId)
        {
            return db.Applications.FirstOrDefault(a => a.JobId == jobId && a.WorkerId == workerId);
        }

        public bool Add(Application app)
        {
            db.Applications.Add(app);
            return db.SaveChanges() > 0;
        }

        public bool Update(Application app)
        {
            var existing = db.Applications.Find(app.Id);
            if (existing != null)
            {
                existing.BidAmount = app.BidAmount;
                existing.CoverLetter = app.CoverLetter;
                existing.Status = app.Status;
                return db.SaveChanges() > 0;
            }
            return false;
        }

        public bool Delete(int id)
        {
            var existing = db.Applications.Find(id);
            if (existing != null)
            {
                db.Applications.Remove(existing);
                return db.SaveChanges() > 0;
            }
            return false;
        }

        public IQueryable<Application> GetQueryable()
        {
            return db.Applications.AsQueryable();
        }
    }
}
