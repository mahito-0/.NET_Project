using DAL.EF;
using DAL.EF.Tables;
using DAL.Interfaces;
using System.Linq;

namespace DAL.Repository
{
    public class WorkerProfileRepo : IWorkerProfileRepo
    {
        ShobkaajDbContext db;

        public WorkerProfileRepo(ShobkaajDbContext db)
        {
            this.db = db;
        }

        public WorkerProfile GetByUserId(int userId)
        {
            return db.WorkerProfiles.FirstOrDefault(wp => wp.UserId == userId);
        }

        public IQueryable<WorkerProfile> GetQueryable()
        {
            return db.WorkerProfiles.AsQueryable();
        }
    }
}
