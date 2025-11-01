using CarpoolingSystem.Data;
using CarpoolingSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace CarpoolingSystem.Services
{
    public class RideService
    {
        private readonly AppDbContext _db;
        public RideService(AppDbContext db) => _db = db;

        // Post a ride with domain rules
        public (bool ok, string message, Ride? ride) CreateRide(int driverId, string from, string to, DateOnly date, TimeOnly time, int seats)
        {
            // Domain rules
            if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(to))
                return (false, "From/To are required.", null);
            if (seats < 1 || seats > 8) return (false, "Seats must be between 1 and 8.", null);
            if (date < DateOnly.FromDateTime(DateTime.Today)) return (false, "Date must be today or in the future.", null);

            var driver = _db.Users.Find(driverId);
            if (driver is null) return (false, "Driver not found.", null);
            if (!driver.CanPostRide()) return (false, "Only drivers/admin can post rides.", null);

            var ride = new Ride(driverId, from.Trim(), to.Trim(), date, time, seats);
            _db.Rides.Add(ride);
            _db.SaveChanges();
            return (true, "Ride created.", ride);
        }

        // Search rides
        public IQueryable<Ride> QueryRides(string? from, string? to, DateOnly? date)
        {
            var q = _db.Rides.AsQueryable();
            if (!string.IsNullOrWhiteSpace(from)) q = q.Where(r => r.FromLocation.Contains(from));
            if (!string.IsNullOrWhiteSpace(to)) q = q.Where(r => r.ToLocation.Contains(to));
            if (date.HasValue) q = q.Where(r => r.Date == date.Value);
            return q.OrderBy(r => r.Date).ThenBy(r => r.Time);
        }

        // Send a request with rules
        public (bool ok, string message, RideRequest? req) RequestRide(int rideId, int passengerId)
        {
            var ride = _db.Rides.Include(r => r.Driver).FirstOrDefault(r => r.RideId == rideId);
            if (ride is null) return (false, "Ride not found.", null);
            if (!ride.HasSeats()) return (false, "No seats available.", null);
            if (ride.DriverId == passengerId) return (false, "Driver cannot request own ride.", null);
            var exists = _db.RideRequests.Any(r => r.RideId == rideId && r.PassengerId == passengerId && r.Status == RequestStatus.Pending);
            if (exists) return (false, "You already have a pending request for this ride.", null);

            var req = new RideRequest(rideId, passengerId);
            _db.RideRequests.Add(req);
            _db.SaveChanges();
            return (true, "Request submitted.", req);
        }

        public (bool ok, string message) ApproveRequest(int requestId)
        {
            var req = _db.RideRequests.Include(r => r.Ride).FirstOrDefault(r => r.RequestId == requestId);
            if (req == null) return (false, "Request not found.");
            if (req.Ride is null) return (false, "Ride not loaded.");
            if (!req.Ride.HasSeats()) return (false, "No seats available.");
            if (!req.Approve()) return (false, "Cannot approve request.");
            // Reserve a seat on approve
            req.Ride.ReserveSeat();
            _db.SaveChanges();
            return (true, "Approved.");
        }

        public (bool ok, string message) RejectRequest(int requestId)
        {
            var req = _db.RideRequests.Include(r => r.Ride).FirstOrDefault(r => r.RequestId == requestId);
            if (req == null) return (false, "Request not found.");
            if (!req.Reject()) return (false, "Cannot reject request.");
            _db.SaveChanges();
            return (true, "Rejected.");
        }
    }
}
