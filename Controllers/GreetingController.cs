using EGreeting.Data;
using EGreeting.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EGreeting.Controllers
{
    [Authorize]
    public class GreetingController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public GreetingController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        // GET: /Greeting/Send
        public async Task<IActionResult> Send()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            var vm = new SendGreetingViewModel
            {
                Employees = await _db.Users
                    .Where(u => u.IsActive && u.Id != currentUser!.Id)
                    .OrderBy(u => u.FullName)
                    .ToListAsync(),
                Cards = await _db.GreetingCards
                    .Where(c => c.IsActive)
                    .OrderBy(c => c.Category)
                    .ToListAsync()
            };
            return View(vm);
        }

        // POST: /Greeting/Send
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Send(SendGreetingViewModel model)
        {
            var sender = await _userManager.GetUserAsync(User);

            var greeting = new SentGreeting
            {
                SenderId = sender!.Id,
                RecipientId = model.RecipientId,
                GreetingCardId = model.GreetingCardId,
                PersonalMessage = model.PersonalMessage,
                SentAt = DateTime.UtcNow
            };

            _db.SentGreetings.Add(greeting);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Greeting sent successfully! 🎉";
            return RedirectToAction("Inbox");
        }

        // GET: /Greeting/Inbox
        public async Task<IActionResult> Inbox()
        {
            var user = await _userManager.GetUserAsync(User);

            var vm = new InboxViewModel
            {
                Received = await _db.SentGreetings
                    .Include(g => g.Sender)
                    .Include(g => g.Card)
                    .Where(g => g.RecipientId == user!.Id)
                    .OrderByDescending(g => g.SentAt)
                    .ToListAsync(),
                Sent = await _db.SentGreetings
                    .Include(g => g.Recipient)
                    .Include(g => g.Card)
                    .Where(g => g.SenderId == user!.Id)
                    .OrderByDescending(g => g.SentAt)
                    .ToListAsync()
            };

            vm.UnreadCount = vm.Received.Count(g => !g.IsRead);
            return View(vm);
        }

        // GET: /Greeting/View/{id}
        public async Task<IActionResult> View(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var greeting = await _db.SentGreetings
                .Include(g => g.Sender)
                .Include(g => g.Recipient)
                .Include(g => g.Card)
                .FirstOrDefaultAsync(g => g.Id == id);

            if (greeting == null) return NotFound();

            // Mark as read if recipient is viewing
            if (greeting.RecipientId == user!.Id && !greeting.IsRead)
            {
                greeting.IsRead = true;
                greeting.ReadAt = DateTime.UtcNow;
                await _db.SaveChangesAsync();
            }

            return View(greeting);
        }

        // GET: /Greeting/Cards  (Browse all cards)
        public async Task<IActionResult> Cards(string? category = null)
        {
            var query = _db.GreetingCards.Where(c => c.IsActive);
            if (!string.IsNullOrEmpty(category))
                query = query.Where(c => c.Category == category);

            ViewBag.Categories = await _db.GreetingCards
                .Select(c => c.Category).Distinct().ToListAsync();
            ViewBag.SelectedCategory = category;
            return View(await query.ToListAsync());
        }
    }
}
