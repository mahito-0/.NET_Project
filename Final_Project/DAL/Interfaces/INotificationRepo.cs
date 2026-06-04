using DAL.EF.Tables;

namespace DAL.Interfaces
{
    public interface INotificationRepo
    {
        bool Add(Notification notification);
        Notification Get(int id);
        List<Notification> GetByUserId(int userId);
        int GetUnreadCount(int userId);
        bool MarkAsRead(int id);
    }
}
