using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartTourism.Data;
using SmartTourism.Models;
using SmartTourism.ViewModels;
using System.Security.Claims;

namespace SmartTourism.Controllers
{
    [Authorize]
    public class FeedbackController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FeedbackController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Feedback/Submit/bookingId
        public async Task<IActionResult> Submit(int bookingId)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var booking = await _context.Bookings
                .Include(b => b.TourPackage)
                .FirstOrDefaultAsync(b => b.Id == bookingId && b.UserId == userId);

            if (booking == null) return NotFound();
            if (booking.Status != "Completed")
            {
                TempData["Error"] = "Feedback can only be submitted for completed bookings.";
                return RedirectToAction("MyBookings", "Booking");
            }

            var alreadySubmitted = await _context.Feedbacks
                .AnyAsync(f => f.BookingId == bookingId);
            if (alreadySubmitted)
            {
                TempData["Error"] = "Feedback already submitted for this booking.";
                return RedirectToAction("MyBookings", "Booking");
            }

            ViewBag.Booking = booking;
            return View(new Feedback { BookingId = bookingId, TourPackageId = booking.TourPackageId });
        }

        // POST: /Feedback/Submit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit(Feedback model)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (!ModelState.IsValid)
            {
                var booking = await _context.Bookings.Include(b => b.TourPackage).FirstOrDefaultAsync(b => b.Id == model.BookingId);
                ViewBag.Booking = booking;
                return View(model);
            }

            model.UserId = userId;
            model.SubmittedAt = DateTime.UtcNow;
            _context.Feedbacks.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Thank you for your feedback!";
            return RedirectToAction("MyBookings", "Booking");
        }

        // GET: /Feedback/List (Admin)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> List(int? tourId, int? rating)
        {
            var query = _context.Feedbacks
                .Include(f => f.User)
                .Include(f => f.TourPackage)
                .Include(f => f.Booking)
                .AsQueryable();

            if (tourId.HasValue) query = query.Where(f => f.TourPackageId == tourId);
            if (rating.HasValue) query = query.Where(f => f.OverallRating == rating);

            ViewBag.Tours = await _context.TourPackages.Where(t => t.IsActive).ToListAsync();
            ViewBag.CurrentTourId = tourId;
            ViewBag.CurrentRating = rating;
            return View(await query.OrderByDescending(f => f.SubmittedAt).ToListAsync());
        }

        // GET: /Feedback/Analytics (Admin)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Analytics()
        {
            var feedbacks = await _context.Feedbacks
                .Include(f => f.TourPackage)
                .ToListAsync();

            var vm = new FeedbackAnalyticsViewModel
            {
                TotalFeedbacks = feedbacks.Count,
                AverageOverall = feedbacks.Any() ? feedbacks.Average(f => f.OverallRating) : 0,
                AverageGuide = feedbacks.Any() ? feedbacks.Average(f => f.GuideRating) : 0,
                AverageSafety = feedbacks.Any() ? feedbacks.Average(f => f.SafetyRating) : 0,
                AverageValue = feedbacks.Any() ? feedbacks.Average(f => f.ValueRating) : 0,
                RatingDistribution = Enumerable.Range(1, 5)
                    .ToDictionary(r => r, r => feedbacks.Count(f => f.OverallRating == r)),
                TopRatedTour = feedbacks.GroupBy(f => f.TourPackage!.PackageName)
                    .OrderByDescending(g => g.Average(f => f.OverallRating))
                    .Select(g => g.Key)
                    .FirstOrDefault() ?? "N/A",
                RecentFeedbacks = feedbacks.OrderByDescending(f => f.SubmittedAt).Take(5).ToList()
            };

            return View(vm);
        }
    }
}
