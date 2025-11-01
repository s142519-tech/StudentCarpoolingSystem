using CarpoolingSystem.Data;
using CarpoolingSystem.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CarpoolingSystem.Pages.Admin
{
    public class UsersModel : PageModel
    {
        private readonly AppDbContext _db;
        public UsersModel(AppDbContext db) => _db = db;
        public List<User> All { get; set; } = new();
        public void OnGet() => All = _db.Users.ToList();
    }
}
