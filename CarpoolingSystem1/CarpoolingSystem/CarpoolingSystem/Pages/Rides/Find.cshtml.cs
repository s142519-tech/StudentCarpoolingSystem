using CarpoolingSystem.Data;
using CarpoolingSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CarpoolingSystem.Pages.Rides
{
    public class FindModel : PageModel
    {
        private readonly AppDbContext _db;
        private readonly CarpoolingSystem.Services.RideService _svc;
        public FindModel(AppDbContext db, CarpoolingSystem.Services.RideService svc) { _db = db; _svc = svc; }

        public List<Ride> Initial { get; set; } = new();
        public List<SelectListItem> Passengers { get; set; } = new();

        public void OnGet()
        {
            Initial = _db.Rides.Include(r => r.Driver).OrderBy(r => r.Date).ThenBy(r => r.Time).ToList();
            Passengers = _db.Users.Where(u => u.Role == UserRole.Passenger)
                .Select(u => new SelectListItem($"{u.Name} ({u.Email})", u.UserId.ToString()))
                .ToList();
        }

        public IActionResult OnGetSearch(string? from, string? to, DateOnly? date)
        {
            var q = _svc.QueryRides(from, to, date);
            if (!string.IsNullOrWhiteSpace(from)) q = q.Where(r => r.FromLocation.Contains(from));
            if (!string.IsNullOrWhiteSpace(to)) q = q.Where(r => r.ToLocation.Contains(to));
            if (date.HasValue) q = q.Where(r => r.Date == date.Value);

            var rows = q.OrderBy(r => r.Date).ThenBy(r => r.Time)
                .Select(r => new {
                    r.RideId, r.FromLocation, r.ToLocation,
                    date = r.Date.ToString("yyyy-MM-dd"),
                    time = r.Time.ToString("HH:mm"),
                    r.AvailableSeats
                }).ToList();

            return new JsonResult(rows);
        }

        public IActionResult OnPostRequest(int rideId, int PassengerId)
        {
            if (PassengerId == 0) return new JsonResult(new { ok = false, message = "Select a passenger first." });
            var ride = _db.Rides.Find(rideId);
            if (ride == null) return new JsonResult(new { ok = false, message = "Ride not found." });

            var res = _svc.RequestRide(rideId, PassengerId);
            return new JsonResult(new { ok = res.ok, message = res.message });
        }
    }
}
