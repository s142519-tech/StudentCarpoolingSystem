using System.ComponentModel.DataAnnotations;
using CarpoolingSystem.Data;
using CarpoolingSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CarpoolingSystem.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly AppDbContext _db;
        public RegisterModel(AppDbContext db) => _db = db;

        [BindProperty] public RegisterInput Input { get; set; } = new();
        public IEnumerable<SelectListItem> Roles => Enum
            .GetValues(typeof(UserRole))
            .Cast<UserRole>()
            .Select(r => new SelectListItem(r.ToString(), ((int)r).ToString()));

        public void OnGet() { }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid) return Page();

            var user = new User(Input.Name, Input.Email, BCrypt.Net.BCrypt.HashPassword(Input.Password), Input.Role, Input.PhoneNumber);
            _db.Users.Add(user);
            _db.SaveChanges();
            TempData["msg"] = "Account created.";
            return RedirectToPage("/Index");
        }

        public class RegisterInput
        {
            [Required, StringLength(50)] public string Name { get; set; } = "";
            [Required, EmailAddress] public string Email { get; set; } = "";
            [StringLength(15)] public string? PhoneNumber { get; set; }
            [Required] public UserRole Role { get; set; } = UserRole.Passenger;
            [Required, MinLength(4)] public string Password { get; set; } = "";
        }
    }
}
