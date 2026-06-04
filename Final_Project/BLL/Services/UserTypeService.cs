using BLL.DTOs;
using DAL.Interfaces;

namespace BLL.Services
{
    public class UserTypeService
    {
        IUserTypeRepo repo;

        public UserTypeService(IUserTypeRepo repo)
        {
            this.repo = repo;
        }

        public List<UserTypeDTO> GetAll()
        {
            var data = repo.GetAll();
            return data.Select(x => new UserTypeDTO
            {
                Id = x.Id,
                Name = x.UserType1
            }).ToList();
        }

        public List<UserTypeDTO> GetAllExceptAdmin()
        {
            return repo.GetAll()
                .Where(ut => !string.Equals(ut.UserType1?.Trim(), "Admin", System.StringComparison.OrdinalIgnoreCase))
                .Select(x => new UserTypeDTO { Id = x.Id, Name = x.UserType1 })
                .ToList();
        }

        public string GetRoleName(int? userTypeId)
        {
            if (userTypeId == null) return string.Empty;
            var found = repo.GetAll().FirstOrDefault(ut => ut.Id == userTypeId);
            return found?.UserType1?.Trim() ?? string.Empty;
        }
    }
}
