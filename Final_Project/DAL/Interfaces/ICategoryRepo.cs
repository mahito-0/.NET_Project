using DAL.EF.Tables;

namespace DAL.Interfaces
{
    public interface ICategoryRepo
    {
        bool AddCategory(Category category);
        List<Category> Get();
        Category Get(int id);
        bool UpdateCategory(Category category);
        bool DeleteCategory(int id);
    }
}
