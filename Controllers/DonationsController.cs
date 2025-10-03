using DisasterAlleviationApp.Data;
using DisasterAlleviationApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DisasterAlleviationApp.Controllers
{
    [Authorize]
    public class DonationsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public DonationsController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var donations = await _context.Donations.Include(d => d.Donor).ToListAsync();
            return View(donations);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Donation donation)
        {
            if (!ModelState.IsValid) return View(donation);

            donation.DonorId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value;
            donation.DonatedAt = DateTime.UtcNow;
            _context.Donations.Add(donation);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Approve(int id)
        {
            var donation = await _context.Donations.FindAsync(id);
            if (donation == null) return NotFound();
            donation.Status = "Approved";
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
