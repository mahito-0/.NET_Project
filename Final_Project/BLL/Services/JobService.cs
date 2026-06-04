using DAL.Interfaces;
using AutoMapper;
using BLL.DTOs;
using DAL.EF.Tables;

namespace BLL.Services
{
    public class JobService
    {
        IJobRepo repo;
        Mapper mapper;

        public JobService(IJobRepo repo)
        {
            this.repo = repo;
            mapper = MapperConfig.GetMapper();
        }

        public List<JobDTO> Get()
        {
            var data = repo.Get();
            return mapper.Map<List<JobDTO>>(data);
        }

        public JobDTO Get(int id)
        {
            var data = repo.Get(id);
            return mapper.Map<JobDTO>(data);
        }

        public bool AddJob(JobDTO job)
        {
            var data = mapper.Map<Job>(job);
            return repo.AddJob(data);
        }

        public bool UpdateJob(JobDTO job)
        {
            var data = mapper.Map<Job>(job);
            return repo.UpdateJob(data);
        }

        public bool DeleteJob(int id) 
        {
            return repo.DeleteJob(id);
        }

    }
}
