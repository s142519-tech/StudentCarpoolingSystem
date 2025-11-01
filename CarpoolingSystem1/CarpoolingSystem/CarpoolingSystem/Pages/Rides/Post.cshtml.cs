using System.ComponentModel.DataAnnotations;
using CarpoolingSystem.Data;
using CarpoolingSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CarpoolingSystem.Pages.Rides
{
    public class PostModel : PageModel
    {
        private readonly AppDbContext _db;
        private readonly CarpoolingSystem.Services.RideService _svc;
        public PostModel(AppDbContext db, CarpoolingSystem.Services.RideService svc) { _db = db; _svc = svc; }

        [BindProperty] public RideInput Input { get; set; } = new();

        // Use SelectList so TagHelper can render options cleanly
        public SelectList Drivers { get; private set; } = new SelectList(Enumerable.Empty<object>());

        public void OnGet()
        {
            var drivers = _db.Users
                .Where(u => u.Role == UserRole.Driver || u.Role == UserRole.Admin)
                .Select(u => new { u.UserId, Name = $"{u.Name} ({u.Email})" })
                .ToList();

            // Fallback: if no Driver/Admin found, offer all users so the dropdown isnt empty
            if (drivers.Count == 0)
            {
                drivers = _db.Users
                    .Select(u => new { u.UserId, Name = $"{u.Name} ({u.Email})" })
                    .ToList();
            }

            Drivers = new SelectList(drivers, "UserId", "Name");
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                OnGet(); // repopulate dropdown on validation errors
                return Page();
            }

            var res = _svc.CreateRide(Input.DriverId, Input.FromLocation, Input.ToLocation, Input.Date, Input.Time, Input.AvailableSeats);
            if (!res.ok) { ModelState.AddModelError(string.Empty, res.message); OnGet(); return Page(); }
            TempData["msg"] = "Ride posted.";
            return RedirectToPage("/Rides/Mine", new { driverId = Input.DriverId });
        }

        public class RideInput
        {
            [Required] public int DriverId { get; set; }
            [Required, StringLength(100)] public string FromLocation { get; set; } = "";
            [Required, StringLength(100)] public string ToLocation { get; set; } = "";
            [Required] public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddDays(1));
            [Required] public TimeOnly Time { get; set; } = new TimeOnly(7, 30);
            [Range(1, 8)] public int AvailableSeats { get; set; } = 3;
        }
    }
}
