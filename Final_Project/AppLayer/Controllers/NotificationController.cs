using Microsoft.AspNetCore.Mvc;
using BLL.Services;
using AppLayer.Filters;

namespace AppLayer.Controllers
{
    public class NotificationController : Controller
    {
        NotificationService ns;

        public NotificationController(NotificationService ns)
        {
            this.ns = ns;
        }

        [HttpGet]
        [SessionAuth]
        public IActionResult Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue) return RedirectToAction("Login", "User");

            var notifications = ns.GetNotifications(userId.Value);
            return View(notifications);
        }

        [HttpPost]
        [SessionAuth]
        public IActionResult MarkAsRead(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue) return Json(new { success = false });

            var success = ns.MarkAsRead(id);
            return Json(new { success = success });
        }
    }
}
