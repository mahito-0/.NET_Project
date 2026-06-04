using AutoMapper;
using BLL.DTOs;
using DAL.Interfaces;
using DAL.EF.Tables;

namespace BLL.Services
{
    public class CategoryService
    {
        ICategoryRepo repo;
        Mapper mapper;

        public CategoryService(ICategoryRepo repo)
        {
            this.repo = repo;
            mapper = MapperConfig.GetMapper();
        }

        public List<CategoryDTO> Get()
        {
            var data = repo.Get();
            return mapper.Map<List<CategoryDTO>>(data);
        }

        public CategoryDTO Get(int id)
        {
            var data = repo.Get(id);
            return mapper.Map<CategoryDTO>(data);
        }

        public bool AddCategory(CategoryDTO category)
        {
            var data = mapper.Map<Category>(category);
            return repo.AddCategory(data);
        }

        public bool UpdateCategory(CategoryDTO category)
        {
            var data = mapper.Map<Category>(category);
            return repo.UpdateCategory(data);
        }

        public bool DeleteCategory(int id)
        {
            return repo.DeleteCategory(id);
        }
    }
}
