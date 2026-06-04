using AutoMapper;
using BLL.DTOs;
using DAL.Interfaces;
using DAL.EF.Tables;

namespace BLL.Services
{
    public class PaymentService
    {
        IPaymentRepo repo;
        IJobRepo jobRepo;
        IApplicationRepo appRepo;
        INotificationRepo notificationRepo;
        Mapper mapper;

        public PaymentService(IPaymentRepo repo, IJobRepo jobRepo, IApplicationRepo appRepo, INotificationRepo notificationRepo)
        {
            this.repo = repo;
            this.jobRepo = jobRepo;
            this.appRepo = appRepo;
            this.notificationRepo = notificationRepo;
            mapper = MapperConfig.GetMapper();
        }

        public bool ProcessPayment(PaymentDTO paymentDto)
        {
            var job = jobRepo.Get(paymentDto.JobId);
            if (job == null || job.Status == 2) 
            {
                return false;
            }

            var application = appRepo.Get(paymentDto.ApplicationId);
            if (application == null)
            {
                return false; 
            }

            var payment = mapper.Map<Payment>(paymentDto);
            payment.PaymentDate = DateTime.Now;
            payment.TransactionId = "TXN-" + Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
            payment.ClientId = job.ClientId;
            payment.WorkerId = application.WorkerId;
            
            if (repo.AddPayment(payment))
            {
                job.Status = 2; 
                var success = jobRepo.UpdateJob(job);
                if (success)
                {
                    var notification = new Notification
                    {
                        UserId = application.WorkerId,
                        Message = $"Payment of ${paymentDto.Amount} received for job '{job.Title}'.",
                        Link = $"/User/WorkerProfile",
                        IsRead = false,
                        CreatedAt = DateTime.Now
                    };
                    notificationRepo.Add(notification);
                }
                return success;
            }
            return false;
        }

        public decimal GetWorkerEarnings(int workerId)
        {
            return repo.Get()
                .Where(p => p.WorkerId == workerId)
                .Sum(p => p.Amount);
        }
    }
}
