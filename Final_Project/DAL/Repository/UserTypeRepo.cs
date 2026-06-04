using DAL.EF;
using DAL.EF.Tables;
using DAL.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace DAL.Repository
{
    public class UserTypeRepo : IUserTypeRepo
    {
        ShobkaajDbContext db;

        public UserTypeRepo(ShobkaajDbContext db)
        {
            this.db = db;
        }

        public List<UserType> GetAll()
        {
            return db.UserTypes.ToList();
        }

        public IQueryable<UserType> GetQueryable()
        {
            return db.UserTypes.AsQueryable();
        }
    }
}
