using AutoMapper;
using BLL.DTOs;
using DAL.Interfaces;
using DAL.EF.Tables;

namespace BLL.Services
{
    public class ApplicationService
    {
        IApplicationRepo repo;
        IJobRepo jobRepo;
        INotificationRepo notificationRepo;
        IUserRepo userRepo;
        Mapper mapper;

        public ApplicationService(IApplicationRepo repo, IJobRepo jobRepo, INotificationRepo notificationRepo, IUserRepo userRepo)
        {
            this.repo = repo;
            this.jobRepo = jobRepo;
            this.notificationRepo = notificationRepo;
            this.userRepo = userRepo;
            mapper = MapperConfig.GetMapper();
        }

        public List<ApplicationDTO> Get()
        {
            var data = repo.Get();
            return mapper.Map<List<ApplicationDTO>>(data);
        }

        public ApplicationDTO Get(int id)
        {
            var data = repo.Get(id);
            return mapper.Map<ApplicationDTO>(data);
        }

        public bool Apply(ApplicationDTO app)
        {
            var existing = repo.Get(app.JobId, app.WorkerId);
            if (existing != null)
            {
                return false;
            }

            var data = mapper.Map<Application>(app);
            data.AppliedAt = DateTime.Now;
            data.Status = 0; 
            
            bool success = repo.Add(data);
            if (success)
            {
                var job = jobRepo.Get(app.JobId);
                if (job != null)
                {
                    var notification = new Notification
                    {
                        UserId = job.ClientId,
                        Message = $"A worker has applied for your job: '{job.Title}'.",
                        Link = $"/Job/Details/{job.Id}",
                        IsRead = false,
                        CreatedAt = DateTime.Now
                    };
                    notificationRepo.Add(notification);
                }
            }
            return success;
        }

        public List<ApplicationDTO> GetByWorker(int workerId)
        {
            var data = repo.Get().Where(a => a.WorkerId == workerId).ToList();
            return mapper.Map<List<ApplicationDTO>>(data);
        }

        public List<ApplicationDTO> GetByJob(int jobId)
        {
            var data = repo.Get().Where(a => a.JobId == jobId).ToList();
            return mapper.Map<List<ApplicationDTO>>(data);
        }

        public bool UpdateStatus(int applicationId, int status)
        {
            var application = repo.Get(applicationId);
            if (application != null)
            {
                application.Status = status;
                repo.Update(application);

                if (status == 1)
                {
                    var allApps = repo.Get();
                    foreach (var a in allApps)
                    {
                        if (a.JobId == application.JobId && a.Id != applicationId && a.Status == 0)
                        {
                            a.Status = 2;
                            repo.Update(a);
                        }
                    }
                }
                return true;
            }
            return false;
        }

        public int GetCountByWorker(int workerId)
        {
            return repo.Get().Count(a => a.WorkerId == workerId);
        }

        public List<ApplicationDTO> GetClientDashboardApplications(int clientId)
        {
            var myJobIds = jobRepo.Get()
                .Where(j => j.ClientId == clientId)
                .Select(j => j.Id)
                .ToHashSet();

            return repo.Get()
                .Where(a => myJobIds.Contains(a.JobId))
                .OrderByDescending(a => a.AppliedAt)
                .Select(a =>
                {
                    var job = jobRepo.Get(a.JobId);
                    return new ApplicationDTO
                    {
                        Id         = a.Id,
                        JobId      = a.JobId,
                        WorkerId   = a.WorkerId,
                        BidAmount  = a.BidAmount,
                        Status     = a.Status,
                        AppliedAt  = a.AppliedAt,
                        JobTitle   = job?.Title,
                        WorkerName = userRepo.Get(a.WorkerId)?.UserName,
                        JobStatus  = job?.Status ?? 0
                    };
                })
                .ToList();
        }
    }
}
