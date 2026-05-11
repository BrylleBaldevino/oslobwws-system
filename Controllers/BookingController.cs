using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartTourism.Data;
using SmartTourism.Models;
using System.Security.Claims;

namespace SmartTourism.Controllers
{
    [Authorize]
    public class BookingController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Booking/MyBookings
        public async Task<IActionResult> MyBookings()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var bookings = await _context.Bookings
                .Include(b => b.TourPackage)
                .Include(b => b.Feedbacks)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();

            return View(bookings);
        }

        // GET: /Booking/BookTour/5
        public async Task<IActionResult> BookTour(int id)
        {
            var tour = await _context.TourPackages.FindAsync(id);
            if (tour == null || !tour.IsActive) return NotFound();
            if (tour.AvailableSlots <= 0)
            {
                TempData["Error"] = "No available slots for this tour.";
                return RedirectToAction("Details", "Tour", new { id });
            }
            ViewBag.Tour = tour;
            return View(new Booking { TourPackageId = id, NumberOfPax = 1 });
        }

        // POST: /Booking/BookTour
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BookTour(
            int TourPackageId,
            DateTime BookingDate,
            TimeSpan TimeSlot,
            int NumberOfPax,
            string? SpecialRequests)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var tour = await _context.TourPackages.FindAsync(TourPackageId);

            if (tour == null) return NotFound();

            if (BookingDate.Date < DateTime.Today)
            {
                TempData["Error"] = "Booking date cannot be in the past.";
                ViewBag.Tour = tour;
                return View(new Booking { TourPackageId = TourPackageId, BookingDate = BookingDate, NumberOfPax = NumberOfPax });
            }

            if (NumberOfPax < 1)
            {
                TempData["Error"] = "At least 1 guest is required.";
                ViewBag.Tour = tour;
                return View(new Booking { TourPackageId = TourPackageId, BookingDate = BookingDate, NumberOfPax = NumberOfPax });
            }

            if (NumberOfPax > tour.AvailableSlots)
            {
                TempData["Error"] = $"Only {tour.AvailableSlots} slots are available.";
                ViewBag.Tour = tour;
                return View(new Booking { TourPackageId = TourPackageId, BookingDate = BookingDate, NumberOfPax = NumberOfPax });
            }

            if (TimeSlot == TimeSpan.Zero)
            {
                TempData["Error"] = "Please select a time slot.";
                ViewBag.Tour = tour;
                return View(new Booking { TourPackageId = TourPackageId, BookingDate = BookingDate, NumberOfPax = NumberOfPax });
            }

            var booking = new Booking
            {
                UserId = userId,
                TourPackageId = TourPackageId,
                BookingDate = BookingDate,
                TimeSlot = TimeSlot,
                NumberOfPax = NumberOfPax,
                SpecialRequests = SpecialRequests,
                TotalAmount = tour.PricePerPerson * NumberOfPax,
                Status = "Pending",
                ReferenceNumber = GenerateReference(),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            tour.AvailableSlots -= NumberOfPax;
            _context.Bookings.Add(booking);

            _context.Notifications.Add(new Notification
            {
                UserId = userId,
                Title = "Booking Received!",
                Message = $"Your booking {booking.ReferenceNumber} is pending confirmation. Total: PHP {booking.TotalAmount:N2}."
            });

            await _context.SaveChangesAsync();

            TempData["Success"] = $"Booking submitted! Reference: {booking.ReferenceNumber}";
            return RedirectToAction(nameof(MyBookings));
        }

        // POST: /Booking/Cancel/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var booking = await _context.Bookings
                .Include(b => b.TourPackage)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null) return NotFound();

            if (booking.UserId != userId && !User.IsInRole("Admin"))
                return Forbid();

            if (booking.Status == "Completed" || booking.Status == "Cancelled")
            {
                TempData["Error"] = "This booking cannot be cancelled.";
                return RedirectToAction(nameof(MyBookings));
            }

            booking.Status = "Cancelled";
            booking.UpdatedAt = DateTime.UtcNow;

            if (booking.TourPackage != null)
                booking.TourPackage.AvailableSlots += booking.NumberOfPax;

            _context.Notifications.Add(new Notification
            {
                UserId = booking.UserId,
                Title = "Booking Cancelled",
                Message = $"Your booking {booking.ReferenceNumber} has been cancelled."
            });

            await _context.SaveChangesAsync();
            TempData["Success"] = "Booking cancelled successfully.";
            return RedirectToAction(nameof(MyBookings));
        }

        // POST: /Booking/Confirm/5 (Admin only) - Sets to Completed so guest can give feedback
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Confirm(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null) return NotFound();

            booking.Status = "Completed";
            booking.UpdatedAt = DateTime.UtcNow;

            _context.Notifications.Add(new Notification
            {
                UserId = booking.UserId,
                Title = "Tour Completed - Share Your Experience!",
                Message = $"Your booking {booking.ReferenceNumber} is marked as completed. We'd love to hear your feedback! Please leave a review."
            });

            await _context.SaveChangesAsync();
            TempData["Success"] = "Booking marked as completed. Guest can now submit feedback.";
            return RedirectToAction("AllBookings");
        }

        // GET: /Booking/AllBookings (Admin)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AllBookings(string? status)
        {
            var query = _context.Bookings
                .Include(b => b.User)
                .Include(b => b.TourPackage)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status))
                query = query.Where(b => b.Status == status);

            return View(await query.OrderByDescending(b => b.CreatedAt).ToListAsync());
        }

        private static string GenerateReference()
        {
            return $"OSL-{DateTime.UtcNow:yyyy}-{Random.Shared.Next(1000, 9999)}";
        }
    }
}