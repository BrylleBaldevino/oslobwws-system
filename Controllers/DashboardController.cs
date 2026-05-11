using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartTourism.Data;
using SmartTourism.ViewModels;

namespace SmartTourism.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var today = DateTime.Today;
            var thisMonth = new DateTime(today.Year, today.Month, 1);

            var vm = new DashboardViewModel
            {
                TotalUsers = await _context.Users.CountAsync(u => u.Role == "Tourist"),
                TotalTours = await _context.TourPackages.CountAsync(t => t.IsActive),
                TotalBookings = await _context.Bookings.CountAsync(),
                PendingBookings = await _context.Bookings.CountAsync(b => b.Status == "Pending"),
                ConfirmedBookings = await _context.Bookings.CountAsync(b => b.Status == "Confirmed"),
                CompletedBookings = await _context.Bookings.CountAsync(b => b.Status == "Completed"),
                CancelledBookings = await _context.Bookings.CountAsync(b => b.Status == "Cancelled"),
                TotalRevenue = await _context.Bookings
                    .Where(b => b.Status != "Cancelled")
                    .SumAsync(b => (decimal?)b.TotalAmount) ?? 0,
                MonthlyRevenue = await _context.Bookings
                    .Where(b => b.Status != "Cancelled" && b.CreatedAt >= thisMonth)
                    .SumAsync(b => (decimal?)b.TotalAmount) ?? 0,
                TotalFeedbacks = await _context.Feedbacks.CountAsync(),
                AverageRating = await _context.Feedbacks.AnyAsync()
                    ? await _context.Feedbacks.AverageAsync(f => (double)f.OverallRating)
                    : 0,
                RecentBookings = await _context.Bookings
                    .Include(b => b.User)
                    .Include(b => b.TourPackage)
                    .OrderByDescending(b => b.CreatedAt)
                    .Take(10)
                    .ToListAsync(),
                TopPackages = await _context.TourPackages
                    .Include(t => t.Bookings)
                    .Where(t => t.IsActive)
                    .OrderByDescending(t => t.Bookings.Count)
                    .Take(5)
                    .ToListAsync(),
                MonthlyBookingCounts = await _context.Bookings
                    .Where(b => b.CreatedAt >= DateTime.Today.AddMonths(-6))
                    .GroupBy(b => new { b.CreatedAt.Year, b.CreatedAt.Month })
                    .Select(g => new MonthlyCount { Year = g.Key.Year, Month = g.Key.Month, Count = g.Count() })
                    .OrderBy(m => m.Year).ThenBy(m => m.Month)
                    .ToListAsync()
            };

            return View(vm);
        }
    }
}