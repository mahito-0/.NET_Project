using BLL.DTOs;
using System.Linq;
using DAL.Interfaces;

namespace BLL.Services
{
    public class AdminService
    {
        IUserTypeRepo userTypeRepo;
        IJobRepo jobRepo;
        IUserRepo userRepo;
        IPaymentRepo paymentRepo;
        IApplicationRepo applicationRepo;

        public AdminService(IUserTypeRepo userTypeRepo,IJobRepo jobRepo,IUserRepo userRepo,IPaymentRepo paymentRepo,IApplicationRepo applicationRepo)
        {
            this.userTypeRepo = userTypeRepo;
            this.jobRepo = jobRepo;
            this.userRepo = userRepo;
            this.paymentRepo = paymentRepo;
            this.applicationRepo = applicationRepo;
        }

        public AdminAnalyticsDTO GetAnalytics()
        {
            var workerRole = userTypeRepo.GetQueryable().AsEnumerable().FirstOrDefault(ut => ut.UserType1?.Trim().Equals("Worker", StringComparison.OrdinalIgnoreCase) == true);
            var clientRole = userTypeRepo.GetQueryable().AsEnumerable().FirstOrDefault(ut => ut.UserType1?.Trim().Equals("Client", StringComparison.OrdinalIgnoreCase) == true);

            int workerId = workerRole?.Id ?? 0;
            int clientId = clientRole?.Id ?? 0;

            var twelveMonthsAgo = DateTime.Now.AddMonths(-12);
            var thirtyDaysAgo = DateTime.Now.AddDays(-30);

            var jobsByMonth = jobRepo.GetQueryable()
                .Where(j => j.CreatedAt >= twelveMonthsAgo)
                .AsEnumerable()
                .GroupBy(j => j.CreatedAt.ToString("MMM yyyy"))
                .ToDictionary(g => g.Key, g => g.Count());

            var usersByRole = userRepo.GetQueryable()
                .AsEnumerable()
                .GroupBy(u => u.UserType == workerId ? "Worker" : (u.UserType == clientId ? "Client" : "Admin"))
                .ToDictionary(g => g.Key, g => g.Count());

            var earningsByDay = paymentRepo.GetQueryable()
                .Where(p => p.PaymentDate != null && p.PaymentDate >= thirtyDaysAgo)
                .AsEnumerable()
                .GroupBy(p => p.PaymentDate.Value.ToString("MMM dd"))
                .ToDictionary(g => g.Key, g => (decimal)g.Sum(x => x.Amount));

            return new AdminAnalyticsDTO
            {
                TotalJobs = jobRepo.GetQueryable().Count(),
                TotalWorkers = userRepo.GetQueryable().Count(u => u.UserType == workerId),
                TotalClients = userRepo.GetQueryable().Count(u => u.UserType == clientId),
                TotalEarnings = paymentRepo.GetQueryable().Sum(p => (decimal?)p.Amount) ?? 0,
                TotalActiveJobs = jobRepo.GetQueryable().Count(j => j.Status == 0 || j.Status == 1),
                TotalCompletedJobs = jobRepo.GetQueryable().Count(j => j.Status == 2),
                TotalPendingApplications = applicationRepo.GetQueryable().Count(a => a.Status == 0),
                TotalAcceptedApplications = applicationRepo.GetQueryable().Count(a => a.Status == 1),
                JobsByMonth = jobsByMonth,
                UsersByRole = usersByRole,
                EarningsByDay = earningsByDay
            };
        }
    }
}
