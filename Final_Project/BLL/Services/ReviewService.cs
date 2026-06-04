using AutoMapper;
using BLL.DTOs;
using DAL.Interfaces;
using DAL.EF.Tables;

namespace BLL.Services
{
    public class ReviewService
    {
        IReviewRepo repo;
        Mapper mapper;

        public ReviewService(IReviewRepo repo)
        {
            this.repo = repo;
            mapper = MapperConfig.GetMapper();
        }

        public bool AddReview(ReviewDTO reviewDto)
        {
            var review = mapper.Map<Review>(reviewDto);
            review.CreatedAt = DateTime.Now;
            return repo.AddReview(review);
        }

        public List<ReviewDTO> GetReviewsForWorker(int workerId)
        {
            var data = repo.GetByRevieweeId(workerId);
            return mapper.Map<List<ReviewDTO>>(data);
        }
    }
}
