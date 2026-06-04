using AppLayer.Filters;
using BLL.DTOs;
using BLL.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AppLayer.Controllers
{
    public class JobController : Controller
    {
        JobService js;
        UserService us;
        CategoryService cs;
        ApplicationService apps;
        UserTypeService uts;

        public JobController(JobService js, UserService us, CategoryService cs,
                             ApplicationService apps, UserTypeService uts)
        {
            this.js   = js;
            this.us   = us;
            this.cs   = cs;
            this.apps = apps;
            this.uts  = uts;
        }

        [HttpGet]
        public IActionResult Index(string searchString = null)
        {
            var jobs = js.Get();

            if (!string.IsNullOrEmpty(searchString))
            {
                jobs = jobs.Where(j =>
                    (j.Title != null && j.Title.Contains(searchString, StringComparison.OrdinalIgnoreCase)) ||
                    (j.Description != null && j.Description.Contains(searchString, StringComparison.OrdinalIgnoreCase))
                ).ToList();
            }

            ViewData["CurrentFilter"] = searchString;
            return View(jobs);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var job = js.Get(id);
            if (job == null) return NotFound();

            var userId = HttpContext.Session.GetInt32("UserId");
            var role = HttpContext.Session.GetString("Role");
            
            if (userId.HasValue)
            {
                ViewBag.UserRole = role;
                ViewBag.CurrentUserId = userId.Value;
            }

            var client = us.Get(job.ClientId);
            ViewBag.ClientName = client?.UserName ?? "Unknown Client";

            return View(job);
        }

        [HttpGet]
        [SessionAuth(Roles = "Client")]
        public IActionResult Create()
        {
            ViewBag.Categories = new SelectList(cs.Get(), "Id", "Name");
            return View();
        }

        [HttpPost]
        [SessionAuth(Roles = "Client")]
        public IActionResult Create(JobDTO job)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue) return RedirectToAction("Login", "User");

            job.ClientId  = userId.Value;
            job.CreatedAt = DateTime.Now;
            job.Status    = 0; 

            ModelState.Remove("CreatedAt");
            ModelState.Remove("Status");
            ModelState.Remove("ClientId");

            if (ModelState.IsValid)
            {
                if (js.AddJob(job))
                {
                    TempData["Success"] = "Job posted successfully!";
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError("", "Failed to post job.");
            }

            ViewBag.Categories = new SelectList(cs.Get(), "Id", "Name", job.CategoryId);
            return View(job);
        }

        [HttpGet]
        [SessionAuth(Roles = "Client")]
        public IActionResult Edit(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue) return RedirectToAction("Login", "User");

            var job = js.Get(id);
            if (job == null) return NotFound();

            if (job.ClientId != userId.Value)
                return Unauthorized();

            ViewBag.Categories = new SelectList(cs.Get(), "Id", "Name", job.CategoryId);
            return View(job);
        }

        [HttpPost]
        [SessionAuth]
        public IActionResult Edit(JobDTO job)
        {
            ModelState.Remove("CreatedAt");
            ModelState.Remove("Status");
            ModelState.Remove("ClientId");

            if (ModelState.IsValid)
            {
                if (js.UpdateJob(job))
                {
                    TempData["Success"] = "Job updated successfully!";
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError("", "Failed to update job.");
            }

            ViewBag.Categories = new SelectList(cs.Get(), "Id", "Name", job.CategoryId);
            return View(job);
        }

        [HttpGet]
        [SessionAuth(Roles = "Client")]
        public IActionResult Delete(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue) return RedirectToAction("Login", "User");

            var job = js.Get(id);
            if (job == null) return NotFound();

            if (job.ClientId != userId.Value)
                return Unauthorized();

            return View(job);
        }

        [HttpPost, ActionName("Delete")]
        [SessionAuth]
        public IActionResult DeleteConfirmed(int id)
        {
            if (js.DeleteJob(id))
            {
                TempData["Success"] = "Job deleted successfully!";
                return RedirectToAction("Index");
            }
            TempData["Error"] = "Failed to delete job.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        [SessionAuth(Roles = "Worker")]
        public IActionResult Apply(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue) return RedirectToAction("Login", "User");

            var job = js.Get(id);
            if (job == null) return NotFound();

            var existingApp = apps.Get().FirstOrDefault(a => a.JobId == id && a.WorkerId == userId.Value);
            if (existingApp != null)
            {
                TempData["Error"] = "You have already applied for this job.";
                return RedirectToAction("Details", new { id = id });
            }

            ViewBag.JobTitle  = job.Title;
            var application   = new ApplicationDTO { JobId = id, WorkerId = userId.Value };
            return View(application);
        }

        [HttpPost]
        [SessionAuth(Roles = "Worker")]
        public IActionResult Apply(ApplicationDTO application)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue) return RedirectToAction("Login", "User");

            application.WorkerId = userId.Value;

            ModelState.Remove("Status");
            ModelState.Remove("AppliedAt");
            ModelState.Remove("WorkerId");
            ModelState.Remove("JobTitle");
            ModelState.Remove("WorkerName");
            ModelState.Remove("Id");

            if (ModelState.IsValid)
            {
                if (apps.Apply(application))
                {
                    TempData["Success"] = "Application submitted successfully!";
                    return RedirectToAction("Dashboard", "User");
                }
                ModelState.AddModelError("", "Failed to submit application. You might have already applied.");
            }

            var job = js.Get(application.JobId);
            ViewBag.JobTitle = job?.Title ?? "Job";
            return View(application);
        }
    }
}
