using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarpoolingSystem.Models
{
    public class RideRequest
    {
        [Key] public int RequestId { get; set; }

        [Required, ForeignKey(nameof(Ride))]
        public int RideId { get; set; }
        public Ride? Ride { get; set; }

        [Required, ForeignKey(nameof(Passenger))]
        public int PassengerId { get; set; }
        public User? Passenger { get; set; }

        [Required]
        public RequestStatus Status { get; private set; } = RequestStatus.Pending;

        public RideRequest() { }
        public RideRequest(int rideId, int passengerId)
        {
            RideId = rideId;
            PassengerId = passengerId;
        }

        public bool Approve()
        {
            if (Status != RequestStatus.Pending || Ride == null) return false;
            if (!Ride.HasSeats()) return false;
            if (!Ride.ReserveSeat()) return false;
            Status = RequestStatus.Approved;
            return true;
        }

        public bool Reject()
        {
            if (Status != RequestStatus.Pending) return false;
            Status = RequestStatus.Rejected;
            return true;
        }

        public void Cancel()
        {
            if (Status == RequestStatus.Approved && Ride != null) Ride.ReleaseSeat();
            Status = RequestStatus.Rejected;
        }
    }
}
