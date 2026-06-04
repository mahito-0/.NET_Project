using AutoMapper;
using BLL.DTOs;
using DAL.Interfaces;
using DAL.EF.Tables;

namespace BLL.Services
{
    public class NotificationService
    {
        INotificationRepo repo;
        Mapper mapper;

        public NotificationService(INotificationRepo repo)
        {
            this.repo = repo;
            mapper = MapperConfig.GetMapper();
        }

        public List<NotificationDTO> GetNotifications(int userId)
        {
            var data = repo.GetByUserId(userId);
            return mapper.Map<List<NotificationDTO>>(data);
        }

        public int GetUnreadCount(int userId)
        {
            return repo.GetUnreadCount(userId);
        }

        public bool MarkAsRead(int notificationId)
        {
            return repo.MarkAsRead(notificationId);
        }
    }
}
