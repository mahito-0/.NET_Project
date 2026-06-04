using AutoMapper;
using BLL.DTOs;
using DAL.EF.Tables;
using DAL.Interfaces;

namespace BLL.Services
{
    public class UserService
    {
        IUserRepo userRepo;
        IWorkerProfileRepo workerProfileRepo;
        ICategoryRepo categoryRepo;
        IPaymentRepo paymentRepo;
        IReviewRepo reviewRepo;
        IJobRepo jobRepo;
        Mapper mapper;

        public UserService(IUserRepo userRepo,IWorkerProfileRepo workerProfileRepo,ICategoryRepo categoryRepo,IPaymentRepo paymentRepo,IReviewRepo reviewRepo,IJobRepo jobRepo)
        {
            this.userRepo = userRepo;
            this.workerProfileRepo = workerProfileRepo;
            this.categoryRepo = categoryRepo;
            this.paymentRepo = paymentRepo;
            this.reviewRepo = reviewRepo;
            this.jobRepo = jobRepo;
            mapper = MapperConfig.GetMapper();
        }

        public WorkerProfileDTO GetWorkerProfile(int userId)
        {
            var user = userRepo.Get(userId);
            if (user == null) return null;

            var profile = workerProfileRepo.GetByUserId(userId);
            var category = profile != null ? categoryRepo.Get(profile.CategoryId) : null;

            // Calculate total earnings
            var totalEarnings = paymentRepo.GetQueryable()
                .Where(p => p.WorkerId == userId)
                .Sum(p => (decimal?)p.Amount) ?? 0;

            // Calculate ratings and review count
            var reviews = reviewRepo.GetQueryable().Where(r => r.RevieweeId == userId).ToList();
            var avgRating = reviews.Any() ? reviews.Average(r => r.Rating) : 0;
            var reviewCount = reviews.Count;

            return new WorkerProfileDTO
            {
                UserId = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Address = user.Address,
                City = user.City,
                CategoryId = profile?.CategoryId ?? 0,
                CategoryName = category?.Name ?? "General",
                TotalEarnings = totalEarnings,
                AverageRating = avgRating,
                ReviewCount = reviewCount,
                Bio = null,
                HourlyRate = null,
                Skills = null,
                Experience = null
            };
        }

        public List<UserDTO> Get()
        {
            var data = userRepo.Get();
            return mapper.Map<List<UserDTO>>(data);
        }

        public UserDTO Get(int id)
        {
            var data = userRepo.Get(id);
            return mapper.Map<UserDTO>(data);
        }

        public bool AddUser(UserDTO user)
        {
            var data = mapper.Map<User>(user);
            data.UserType = user.UserType ?? 0;
            return userRepo.AddUser(data);
        }
        
        public bool Update(UserDTO user)
        {
            var data = mapper.Map<User>(user);
            return userRepo.Update(data);
        }

        public bool UpdatePassword(UserDTO user)
        {
            var data = mapper.Map<User>(user);
            return userRepo.UpdatePassword(data);
        }

        public bool DeleteUser(int id)
        {
            return userRepo.DeleteUser(id);
        }

        public bool ValidateUser(UserDTO user)
        {
            var data = mapper.Map<User>(user);
            return userRepo.ValidateUser(data);
        }
        public int GetJobCountByClient(int clientId)
        {
            return jobRepo.GetQueryable().Count(j => j.ClientId == clientId);
        }
    }
}
