using DAL.EF;
using DAL.EF.Tables;
using DAL.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace DAL.Repository
{
    public class NotificationRepo : INotificationRepo
    {
        ShobkaajDbContext db;

        public NotificationRepo(ShobkaajDbContext db)
        {
            this.db = db;
        }

        public bool Add(Notification notification)
        {
            db.Notifications.Add(notification);
            return db.SaveChanges() > 0;
        }

        public Notification Get(int id)
        {
            return db.Notifications.Find(id);
        }

        public List<Notification> GetByUserId(int userId)
        {
            return db.Notifications
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .ToList();
        }

        public int GetUnreadCount(int userId)
        {
            return db.Notifications
                .Where(n => n.UserId == userId && !n.IsRead)
                .Count();
        }

        public bool MarkAsRead(int id)
        {
            var notification = db.Notifications.Find(id);
            if (notification != null)
            {
                notification.IsRead = true;
                return db.SaveChanges() > 0;
            }
            return false;
        }
    }
}
