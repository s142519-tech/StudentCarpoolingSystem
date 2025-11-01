namespace CarpoolingSystem.Models
{
    public enum UserRole
    {
        Driver = 1,
        Passenger = 2,
        Admin = 3
    }

    public enum RequestStatus
    {
        Pending = 0,
        Approved = 1,
        Rejected = 2
    }
}
