using CarpoolingSystem.Data;
using CarpoolingSystem.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddScoped<CarpoolingSystem.Services.RideService>();
builder.Services.AddDbContext<AppDbContext>(opt => opt.UseInMemoryDatabase("CarpoolDb"));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (!db.Users.Any())
    {
        var ahmed = new User("Ahmed ", "ahmed@squ.edu", "hash123", UserRole.Driver, "90000000");
        var ali = new User("Ali ", "ali@squ.edu", "hash456", UserRole.Passenger, "90000001");
        var admin = new User("Admin", "admin@squ.edu", "admin", UserRole.Admin);

        db.Users.AddRange(ahmed, ali, admin);
        db.SaveChanges();

        var ride = new Ride(ahmed.UserId, "Muscat", "SQU Campus",
            DateOnly.FromDateTime(DateTime.Today.AddDays(1)), new TimeOnly(7,30), 3);
        db.Rides.Add(ride);
        db.SaveChanges();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
    app.UseStatusCodePagesWithReExecute("/Error", "?code={0}");
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.MapRazorPages();
app.Run();
