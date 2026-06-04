using DAL.EF.Tables;

namespace DAL.Interfaces
{
    public interface IApplicationRepo
    {
        List<Application> Get();
        Application Get(int id);
        Application Get(int jobId, int workerId);
        bool Add(Application app);
        bool Update(Application app);
        bool Delete(int id);
        IQueryable<Application> GetQueryable();
    }
}
