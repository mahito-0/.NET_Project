using DAL.EF.Tables;

namespace DAL.Interfaces
{
    public interface IWorkerProfileRepo
    {
        WorkerProfile GetByUserId(int userId);
        IQueryable<WorkerProfile> GetQueryable();
    }
}
