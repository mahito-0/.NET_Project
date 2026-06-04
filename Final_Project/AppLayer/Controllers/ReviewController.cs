using Microsoft.AspNetCore.Mvc;
using BLL.Services;
using BLL.DTOs;
using AppLayer.Filters;

namespace AppLayer.Controllers
{
    public class ReviewController : Controller
    {
        ReviewService rs;
        JobService js;
        UserService us;

        public ReviewController(ReviewService rs, JobService js, UserService us)
        {
            this.rs = rs;
            this.js = js;
            this.us = us;
        }

        [HttpGet]
        [SessionAuth(Roles = "Client")]
        public IActionResult Create(int jobId, int workerId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue) return RedirectToAction("Login", "User");

            var job = js.Get(jobId);
            if (job == null || job.ClientId != userId.Value) return Unauthorized();

            if (job.Status != 2)
            {
                TempData["Error"] = "You can only leave a review after the job is completed and paid.";
                return RedirectToAction("Details", "Job", new { id = jobId });
            }

            var worker = us.Get(workerId);
            ViewBag.WorkerName = worker?.UserName;
            ViewBag.JobTitle = job.Title;

            var reviewDto = new ReviewDTO
            {
                JobId = jobId,
                ReviewerId = userId.Value,
                RevieweeId = workerId,
                Rating = 5
            };

            return View(reviewDto);
        }

        [HttpPost]
        [SessionAuth(Roles = "Client")]
        public IActionResult Create(ReviewDTO review)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue) return RedirectToAction("Login", "User");

            if (ModelState.IsValid)
            {
                if (rs.AddReview(review))
                {
                    TempData["Success"] = "Thank you! Your review has been submitted.";
                    return RedirectToAction("Dashboard", "User");
                }
                ModelState.AddModelError("", "Failed to submit review.");
            }

            var worker = us.Get(review.RevieweeId);
            var job = js.Get(review.JobId);
            ViewBag.WorkerName = worker?.UserName;
            ViewBag.JobTitle = job?.Title;

            return View(review);
        }
    }
}
