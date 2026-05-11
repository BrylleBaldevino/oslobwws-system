using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartTourism.Data;
using SmartTourism.Models;

namespace SmartTourism.Controllers
{
    public class TourController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TourController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Tour
        public async Task<IActionResult> Index(string? search, string? sort)
        {
            var query = _context.TourPackages
                .Include(t => t.Feedbacks)
                .Where(t => t.IsActive)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(t =>
                    t.PackageName.Contains(search) ||
                    (t.Description != null && t.Description.Contains(search)));

            query = sort switch
            {
                "price_asc" => query.OrderBy(t => t.PricePerPerson),
                "price_desc" => query.OrderByDescending(t => t.PricePerPerson),
                "name" => query.OrderBy(t => t.PackageName),
                _ => query.OrderBy(t => t.Id)
            };

            ViewBag.Search = search;
            ViewBag.Sort = sort;
            return View(await query.ToListAsync());
        }

        // GET: /Tour/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var tour = await _context.TourPackages
                .Include(t => t.Feedbacks)
                    .ThenInclude(f => f.User)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (tour == null) return NotFound();
            return View(tour);
        }

        // GET: /Tour/Create (Admin only)
        [Authorize(Roles = "Admin")]
        public IActionResult Create() => View();

        // POST: /Tour/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(TourPackage model)
        {
            if (!ModelState.IsValid) return View(model);

            model.AvailableSlots = model.MaxCapacity;
            model.CreatedAt = DateTime.UtcNow;
            _context.TourPackages.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Tour package created successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Tour/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var tour = await _context.TourPackages.FindAsync(id);
            if (tour == null) return NotFound();
            return View(tour);
        }

        // POST: /Tour/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, TourPackage model)
        {
            if (id != model.Id) return BadRequest();
            if (!ModelState.IsValid) return View(model);

            _context.Update(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Tour package updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Tour/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var tour = await _context.TourPackages.FindAsync(id);
            if (tour == null) return NotFound();

            tour.IsActive = false; // soft delete
            await _context.SaveChangesAsync();

            TempData["Success"] = "Tour package removed.";
            return RedirectToAction(nameof(Index));
        }
    }
}
