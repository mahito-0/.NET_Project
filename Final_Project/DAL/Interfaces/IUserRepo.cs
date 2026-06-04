using DAL.EF.Tables;

namespace DAL.Interfaces
{
    public interface IUserRepo
    {
        bool AddUser(User user);
        List<User> Get();
        User Get(int id);
        bool Update(User user);
        bool UpdatePassword(User user);
        bool DeleteUser(int id);
        bool ValidateUser(User user);
        IQueryable<User> GetQueryable();
    }
}
