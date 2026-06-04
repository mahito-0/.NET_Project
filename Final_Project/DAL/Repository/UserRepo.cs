using DAL.EF;
using DAL.EF.Tables;
using DAL.Interfaces;

namespace DAL.Repository
{
    public class UserRepo : IUserRepo
    {
        ShobkaajDbContext db;

        public UserRepo(ShobkaajDbContext db)
        {
            this.db = db;
        }

        public bool AddUser(User user)
        {
            db.Users.Add(user);
            return db.SaveChanges() > 0;
        }

        public List<User> Get()
        {
            return db.Users.ToList();

        }

        public User Get(int id) 
        {
            return db.Users.Find(id);
        }

        public bool Update(User user)
        {
            var u = db.Users.Find(user.Id);
            if (u != null)
            {
                u.UserName = user.UserName;
                u.Email = user.Email;
                u.PhoneNumber = user.PhoneNumber;
                u.Address = user.Address;
                u.City = user.City;
                u.UserType = user.UserType;
                return db.SaveChanges() > 0;
            }
            return false;
        }

        public bool UpdatePassword(User user)
        {
           var u = db.Users.Find(user.Id);
           if (u != null)
            {
                u.Password = user.Password;
                return db.SaveChanges() > 0;

            }
           return false;
        }

        public bool DeleteUser(int id)
        {
            var u = db.Users.Find(id);
            if (u != null)
            {
                db.Users.Remove(u);
                return db.SaveChanges() > 0;
            }
            return false;
        }

        public bool ValidateUser(User user)
        {
            var u = db.Users.FirstOrDefault(i => i.UserName.Equals(user.UserName) && i.Password.Equals(user.Password));
            if (u != null)
            {
                return true;
            }
            return false;
        }

        public IQueryable<User> GetQueryable()
        {
            return db.Users.AsQueryable();
        }
    }
}
