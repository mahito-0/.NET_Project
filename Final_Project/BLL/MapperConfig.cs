using AutoMapper;
using BLL.DTOs;
using DAL.EF.Tables;

namespace BLL
{
    public class MapperConfig
    {

        private static Mapper? mapper;

        public static Mapper GetMapper()
        {
            if (mapper == null)
            {
                var config = new MapperConfiguration(cfg =>
                {
                    cfg.CreateMap<User, UserDTO>();
                    cfg.CreateMap<UserDTO, User>();

                    cfg.CreateMap<Job, JobDTO>();
                    cfg.CreateMap<JobDTO, Job>();

                    cfg.CreateMap<Category, CategoryDTO>();
                    cfg.CreateMap<CategoryDTO, Category>();

                    cfg.CreateMap<WorkerProfile, WorkerProfileDTO>();
                    cfg.CreateMap<WorkerProfileDTO, WorkerProfile>();

                    cfg.CreateMap<Application, ApplicationDTO>();
                    cfg.CreateMap<ApplicationDTO, Application>()
                        .ForMember(dest => dest.Id, opt => opt.Ignore());

                    cfg.CreateMap<Payment, PaymentDTO>();
                    cfg.CreateMap<PaymentDTO, Payment>()
                        .ForMember(dest => dest.Id, opt => opt.Ignore());

                    cfg.CreateMap<Review, ReviewDTO>()
                        .ForMember(dest => dest.ReviewerName, opt => opt.MapFrom(src => src.Reviewer.UserName))
                        .ForMember(dest => dest.JobTitle, opt => opt.MapFrom(src => src.Job.Title));
                    cfg.CreateMap<ReviewDTO, Review>()
                        .ForMember(dest => dest.Id, opt => opt.Ignore());

                    cfg.CreateMap<Notification, NotificationDTO>();
                    cfg.CreateMap<NotificationDTO, Notification>()
                        .ForMember(dest => dest.Id, opt => opt.Ignore());
                });
                mapper = new Mapper(config);
            }
            return mapper;
        }
    }
}
