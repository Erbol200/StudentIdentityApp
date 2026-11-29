using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentIdentityApp.Data;
namespace StudentIdentityApp.Controllers {
    [Authorize]
    public class StudentsController : Controller {
        private readonly AppDbContext _db;
        public StudentsController(AppDbContext db) { _db = db; }
        public async Task<IActionResult> Index() => View(await _db.Students.ToListAsync());
        [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id) {
            var s = await _db.Students.FindAsync(id);
            if (s != null) { _db.Students.Remove(s); await _db.SaveChangesAsync(); }
            return RedirectToAction("Index");
        }
    }
}
