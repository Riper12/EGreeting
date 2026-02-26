using EGreeting.Data;
using EGreeting.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EGreeting.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        // GET: / → redirect to login or dashboard
        [AllowAnonymous]
        public IActionResult Index()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Dashboard");
            return View();
        }

        // GET: /Home/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            var vm = new DashboardViewModel
            {
                TotalEmployees = await _db.Users.CountAsync(u => u.IsActive),
                TotalGreetingsSent = await _db.SentGreetings.CountAsync(g => g.SenderId == user.Id),
                TotalGreetingsReceived = await _db.SentGreetings.CountAsync(g => g.RecipientId == user.Id),
                UnreadGreetings = await _db.SentGreetings.CountAsync(g => g.RecipientId == user.Id && !g.IsRead),
                PendingReminders = await _db.Reminders
                    .CountAsync(r => r.UserId == user.Id && r.EventDate >= DateTime.Today && !r.IsNotified),
                RecentGreetings = await _db.SentGreetings
                    .Include(g => g.Sender)
                    .Include(g => g.Card)
                    .Where(g => g.RecipientId == user.Id)
                    .OrderByDescending(g => g.SentAt)
                    .Take(5)
                    .ToListAsync(),
                UpcomingReminders = await _db.Reminders
                    .Where(r => r.UserId == user.Id && r.EventDate >= DateTime.Today)
                    .OrderBy(r => r.EventDate)
                    .Take(5)
                    .ToListAsync()
            };

            ViewBag.UserName = user.FullName;
            ViewBag.IsHR = await _userManager.IsInRoleAsync(user, "HR");
            return View(vm);
        }
    }
}
