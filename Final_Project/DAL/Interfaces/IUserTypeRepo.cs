using DAL.EF.Tables;

namespace DAL.Interfaces
{
    public interface IUserTypeRepo
    {
        List<UserType> GetAll();
        IQueryable<UserType> GetQueryable();
    }
}
