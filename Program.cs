using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StudentIdentityApp.Data;
using StudentIdentityApp.Models;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(o => {
    o.Password.RequiredLength = 8; o.Password.RequireDigit = true; o.Password.RequireUppercase = true;
}).AddEntityFrameworkStores<AppDbContext>().AddDefaultTokenProviders();
var app = builder.Build();
using (var scope = app.Services.CreateScope()) {
    var rm = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var um = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    foreach (var r in new[] { "Admin", "Student" }) if (!await rm.RoleExistsAsync(r)) await rm.CreateAsync(new IdentityRole(r));
    if (await um.FindByEmailAsync("admin@test.com") == null) {
        var admin = new ApplicationUser { UserName = "admin@test.com", Email = "admin@test.com", FirstName = "Admin", LastName = "User" };
        await um.CreateAsync(admin, "Admin123!");
        await um.AddToRoleAsync(admin, "Admin");
    }
    if (!db.Students.Any()) {
        db.Students.AddRange(new Student { FullName = "Алихан Бөкейхан", GroupName = "CS-21" }, new Student { FullName = "Ахмет Байтұрсынұлы", GroupName = "CS-22" });
        await db.SaveChangesAsync();
    }
}
app.UseHttpsRedirection(); app.UseStaticFiles(); app.UseRouting();
app.UseAuthentication(); app.UseAuthorization();
app.MapControllerRoute(name: "default", pattern: "{controller=Students}/{action=Index}/{id?}");
app.Run();
