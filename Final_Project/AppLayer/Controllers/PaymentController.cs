using Microsoft.AspNetCore.Mvc;
using BLL.Services;
using BLL.DTOs;
using AppLayer.Filters;

namespace AppLayer.Controllers
{
    public class PaymentController : Controller
    {
        PaymentService ps;
        JobService js;
        UserService us;
        ApplicationService apps;

        public PaymentController(PaymentService ps, JobService js, UserService us, ApplicationService apps)
        {
            this.ps = ps;
            this.js = js;
            this.us = us;
            this.apps = apps;
        }

        [HttpGet]
        [SessionAuth(Roles = "Client")]
        public IActionResult Checkout(int applicationId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue) return RedirectToAction("Login", "User");

            var application = apps.Get(applicationId);
            if (application == null) return NotFound();

            var job = js.Get(application.JobId);
            if (job == null || job.ClientId != userId.Value) return Unauthorized();
            
            if (job.Status == 2) 
            {
                TempData["Error"] = "This job is already completed and paid.";
                return RedirectToAction("Dashboard", "User");
            }

            var paymentDto = new PaymentDTO
            {
                ApplicationId = applicationId,
                JobId = job.Id,
                Amount = job.Budget
            };

            ViewBag.JobTitle = job.Title;
            return View(paymentDto);
        }

        [HttpPost]
        [SessionAuth(Roles = "Client")]
        public IActionResult Checkout(PaymentDTO payment)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue) return RedirectToAction("Login", "User");

            if (ModelState.IsValid)
            {
                if (ps.ProcessPayment(payment))
                {
                    TempData["Success"] = "Payment processed and job marked as completed successfully!";
                    
                    var application = apps.Get(payment.ApplicationId);
                    if (application != null)
                    {
                        apps.UpdateStatus(payment.ApplicationId, 1);
                        return RedirectToAction("Create", "Review", new { jobId = payment.JobId, workerId = application.WorkerId });
                    }
                    
                    return RedirectToAction("Dashboard", "User");
                }
                ModelState.AddModelError("", "Failed to process payment. Job might already be completed.");
            }

            var job = js.Get(payment.JobId);
            ViewBag.JobTitle = job?.Title;
            return View(payment);
        }
    }
}
