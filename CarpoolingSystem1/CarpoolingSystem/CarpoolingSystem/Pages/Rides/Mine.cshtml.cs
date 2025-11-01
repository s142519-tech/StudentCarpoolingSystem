using CarpoolingSystem.Data;
using CarpoolingSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CarpoolingSystem.Pages.Rides
{
    public class MineModel : PageModel
    {
        private readonly AppDbContext _db;
        public MineModel(AppDbContext db) => _db = db;

        [FromRoute] public int? DriverId { get; set; }
        public User? Driver { get; set; }
        public List<Ride> MyRides { get; set; } = new();
        public List<RideRequest> Incoming { get; set; } = new();
        public List<RideRequest> Outgoing { get; set; } = new();

        public List<SelectListItem> DriverOptions { get; set; } = new();

        public void OnGet()
        {
            DriverOptions = _db.Users.Select(u => new SelectListItem($"{u.Name} ({u.Role})", u.UserId.ToString())).ToList();
            if (DriverId.HasValue)
            {
                Driver = _db.Users.Find(DriverId.Value);
                if (Driver != null)
                {
                    MyRides = _db.Rides.Include(r => r.Driver).Where(r => r.DriverId == Driver.UserId).ToList();
                    Incoming = _db.RideRequests
                        .Include(x => x.Ride).ThenInclude(r => r!.Driver)
                        .Include(x => x.Passenger)
                        .Where(x => x.Ride!.DriverId == Driver.UserId)
                        .ToList();

                    Outgoing = _db.RideRequests
                        .Include(x => x.Ride)
                        .Include(x => x.Passenger)
                        .Where(x => x.PassengerId == Driver.UserId)
                        .ToList();
                }
            }
        }

        public IActionResult OnPostApprove(int requestId)
        {
            var req = _db.RideRequests.Include(r => r.Ride).FirstOrDefault(r => r.RequestId == requestId);
            if (req == null) return new JsonResult(new { ok = false, message = "Request not found" });
            if (!req.Approve()) return new JsonResult(new { ok = false, message = "Cannot approve request" });
            _db.SaveChanges();
            return new JsonResult(new { ok = true });
        }

        public IActionResult OnPostReject(int requestId)
        {
            var req = _db.RideRequests.Include(r => r.Ride).FirstOrDefault(r => r.RequestId == requestId);
            if (req == null) return new JsonResult(new { ok = false, message = "Request not found" });
            if (!req.Reject()) return new JsonResult(new { ok = false, message = "Cannot reject request" });
            _db.SaveChanges();
            return new JsonResult(new { ok = true });
        }
    }
}
