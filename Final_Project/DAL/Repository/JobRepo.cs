using DAL.EF;
using DAL.EF.Tables;
using DAL.Interfaces;

namespace DAL.Repository
{
    public class JobRepo : IJobRepo
    {
        ShobkaajDbContext db;

        public JobRepo(ShobkaajDbContext db)
        {
            this.db = db;
        }

        public bool AddJob(Job job)
        {
            db.Jobs.Add(job);
            return db.SaveChanges() > 0;
        }

        public List<Job> Get()
        { 
            return db.Jobs.ToList();
        }

        public Job Get(int id)
        {
            return db.Jobs.Find(id);
        }

        public bool UpdateJob(Job job)
        {
            var j = db.Jobs.Find(job.Id);
            if (j != null)
            {
                j.Title = job.Title;
                j.Description = job.Description;
                j.CategoryId = job.CategoryId;
                j.ClientId = job.ClientId;
                j.Budget = job.Budget;
                j.Status = job.Status;
                j.Deadline = job.Deadline;
                return db.SaveChanges() > 0;
            }
            return false;
        }

        public bool DeleteJob(int id)
        {
            var j = db.Jobs.Find(id);
            if (j != null)
            {
                db.Jobs.Remove(j);
                return db.SaveChanges() > 0;
            }
            return false;
        }

        public IQueryable<Job> GetQueryable()
        {
            return db.Jobs.AsQueryable();
        }
    } 
}
