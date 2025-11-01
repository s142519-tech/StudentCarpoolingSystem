using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarpoolingSystem.Models
{
    public class Ride
    {
        [Key] public int RideId { get; set; }

        [Required, ForeignKey(nameof(Driver))]
        public int DriverId { get; set; }
        public User? Driver { get; set; }

        [Required, StringLength(100)]
        public string FromLocation { get; set; } = "";

        [Required, StringLength(100)]
        public string ToLocation { get; set; } = "";

        [DataType(DataType.Date)]
        public DateOnly Date { get; set; }

        [DataType(DataType.Time)]
        public TimeOnly Time { get; set; }

        [Range(0, 8)]
        public int AvailableSeats { get; set; }

        public ICollection<RideRequest> Requests { get; set; } = new List<RideRequest>();

        public Ride() { }

        public Ride(int driverId, string from, string to, DateOnly date, TimeOnly time, int seats)
        {
            DriverId = driverId;
            FromLocation = from;
            ToLocation = to;
            Date = date;
            Time = time;
            AvailableSeats = seats;
        }

        public bool HasSeats() => AvailableSeats > 0;

        public bool ReserveSeat()
        {
            if (!HasSeats()) return false;
            AvailableSeats--;
            return true;
        }

        public void ReleaseSeat() => AvailableSeats++;
    }
}
