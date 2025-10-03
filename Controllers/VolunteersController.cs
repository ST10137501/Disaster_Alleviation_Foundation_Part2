using DisasterAlleviationApp.Data;
using DisasterAlleviationApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DisasterAlleviationApp.Controllers
{
    [Authorize]
    public class VolunteersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VolunteersController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var volunteers = await _context.Volunteers.Include(v => v.User).ToListAsync();
            return View(volunteers);
        }

        public IActionResult Register() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(Volunteer volunteer)
        {
            if (!ModelState.IsValid) return View(volunteer);

            volunteer.UserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value;
            _context.Volunteers.Add(volunteer);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
