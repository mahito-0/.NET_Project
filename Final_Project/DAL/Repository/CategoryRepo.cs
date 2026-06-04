using DAL.EF;
using DAL.EF.Tables;
using DAL.Interfaces;

namespace DAL.Repository
{
    public class CategoryRepo : ICategoryRepo
    {
        ShobkaajDbContext db;

        public CategoryRepo(ShobkaajDbContext db)
        {
            this.db = db;
        }
         public bool AddCategory(Category category)
        {
            db.Categories.Add(category);
            return db.SaveChanges() > 0;
        }

        public List<Category> Get()
        {
            return db.Categories.ToList();
        }

        public Category Get(int id)
        {
            return db.Categories.Find(id);
        }

        public bool UpdateCategory(Category category)
        {
            var c = db.Categories.Find(category.Id);
            if (c != null)
            {
                c.Name = category.Name;
                c.Description = category.Description;
                return db.SaveChanges() > 0;
            }
            return false;
        }

        public bool DeleteCategory(int id)
        {
            var c = db.Categories.Find(id);
            if (c != null)
            {
                db.Categories.Remove(c);
                return db.SaveChanges() > 0;
            }
            return false;
        }
    }
}
