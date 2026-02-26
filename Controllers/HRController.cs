using EGreeting.Data;
using EGreeting.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EGreeting.Controllers
{
    [Authorize(Roles = "HR")]
    public class HRController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public HRController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        // GET: /HR/Index — Manage Employees
        public async Task<IActionResult> Index()
        {
            var employees = await _db.Users.OrderBy(u => u.FullName).ToListAsync();
            return View(employees);
        }

        // POST: /HR/ToggleEmployee/{id}
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleEmployee(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user != null)
            {
                user.IsActive = !user.IsActive;
                await _userManager.UpdateAsync(user);
            }
            return RedirectToAction("Index");
        }

        // GET: /HR/Report
        public async Task<IActionResult> Report()
        {
            var vm = new HRReportViewModel
            {
                AllEmployees = await _db.Users.OrderBy(u => u.FullName).ToListAsync(),
                AllGreetings = await _db.SentGreetings
                    .Include(g => g.Sender)
                    .Include(g => g.Recipient)
                    .Include(g => g.Card)
                    .OrderByDescending(g => g.SentAt)
                    .ToListAsync(),
                AllReminders = await _db.Reminders
                    .Include(r => r.User)
                    .OrderBy(r => r.EventDate)
                    .ToListAsync()
            };

            vm.GreetingsByCategory = vm.AllGreetings
                .GroupBy(g => g.Card.Category)
                .ToDictionary(g => g.Key, g => g.Count());

            vm.GreetingsByEmployee = vm.AllGreetings
                .GroupBy(g => g.Sender.FullName)
                .ToDictionary(g => g.Key, g => g.Count());

            return View(vm);
        }

        // GET: /HR/Reminders  — All reminders that notify HR
        public async Task<IActionResult> Reminders()
        {
            var reminders = await _db.Reminders
                .Include(r => r.User)
                .Where(r => r.NotifyHR)
                .OrderBy(r => r.EventDate)
                .ToListAsync();
            return View(reminders);
        }

        // GET: /HR/AddCard
        public IActionResult AddCard() => View(new GreetingCard());

        // POST: /HR/AddCard
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> AddCard(GreetingCard model)
        {
            if (!ModelState.IsValid) return View(model);
            _db.GreetingCards.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Greeting card added!";
            return RedirectToAction("Cards");
        }

        // GET: /HR/Cards
        public async Task<IActionResult> Cards()
        {
            var cards = await _db.GreetingCards.OrderBy(c => c.Category).ToListAsync();
            return View(cards);
        }
    }
}
