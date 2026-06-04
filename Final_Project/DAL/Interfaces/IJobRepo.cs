using DAL.EF.Tables;

namespace DAL.Interfaces
{
    public interface IJobRepo
    {
        bool AddJob(Job job);
        List<Job> Get();
        Job Get(int id);
        bool UpdateJob(Job job);
        bool DeleteJob(int id);
        IQueryable<Job> GetQueryable();
    }
}
