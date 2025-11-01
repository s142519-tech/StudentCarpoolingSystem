using System.ComponentModel.DataAnnotations;

namespace CarpoolingSystem.Models
{
    public class User
    {
        [Key] public int UserId { get; set; }

        [Required, StringLength(50)]
        public string Name { get; set; } = "";

        [Required, EmailAddress, StringLength(100)]
        public string Email { get; set; } = "";

        [Required, StringLength(100)]
        public string PasswordHash { get; set; } = "";

        [Phone, StringLength(15)]
        public string? PhoneNumber { get; set; }

        [Required]
        public UserRole Role { get; set; }

        public User() { }

        public User(string name, string email, string passwordHash, UserRole role, string? phone = null)
        {
            Name = name;
            Email = email;
            PasswordHash = passwordHash;
            Role = role;
            PhoneNumber = phone;
        }

        public bool CanPostRide() => Role == UserRole.Driver || Role == UserRole.Admin;
    }
}
