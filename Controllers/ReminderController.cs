using EGreeting.Data;
using EGreeting.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EGreeting.Controllers
{
    [Authorize]
    public class ReminderController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public ReminderController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        // GET: /Reminder
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var reminders = await _db.Reminders
                .Where(r => r.UserId == user!.Id)
                .OrderBy(r => r.EventDate)
                .ToListAsync();
            return View(reminders);
        }

        // GET: /Reminder/Add
        public IActionResult Add() => View(new AddReminderViewModel
        {
            EventDate = DateTime.Today.AddDays(7)
        });

        // POST: /Reminder/Add
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(AddReminderViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.GetUserAsync(User);
            var reminder = new Reminder
            {
                UserId = user!.Id,
                Title = model.Title,
                Description = model.Description,
                EventDate = model.EventDate,
                EventType = model.EventType,
                NotifyHR = model.NotifyHR
            };

            _db.Reminders.Add(reminder);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Reminder added successfully!";
            return RedirectToAction("Index");
        }

        // POST: /Reminder/Delete/{id}
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var reminder = await _db.Reminders
                .FirstOrDefaultAsync(r => r.Id == id && r.UserId == user!.Id);

            if (reminder != null)
            {
                _db.Reminders.Remove(reminder);
                await _db.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }
    }
}
