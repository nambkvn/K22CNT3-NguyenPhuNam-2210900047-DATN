using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using K22CNT3_NguyễnPhúNam_2210900047_DATN.Models.Entities;
using K22CNT3_NguyễnPhúNam_2210900047_DATN.Models;

namespace K22CNT3_NguyễnPhúNam_2210900047_DATN.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class UsersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UsersController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _context.NguoiDungs
                .Include(u => u.HoSoNguoiDung)
                .OrderByDescending(u => u.NgayTao)
                .ToListAsync();

            ViewBag.TotalUsers = users.Count;
            ViewBag.ActiveUsers = users.Count(u => u.TrangThai == "Active");
            ViewBag.BannedUsers = users.Count(u => u.TrangThai == "Banned");

            return View(users);
        }

        public async Task<IActionResult> Details(long? id)
        {
            if (id == null) return NotFound();

            var user = await _context.NguoiDungs
                .Include(u => u.HoSoNguoiDung)
                .Include(u => u.SanPhams)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null) return NotFound();

            ViewBag.ProductCount = user.SanPhams.Count;
            ViewBag.ApprovedCount = user.SanPhams.Count(p => p.TrangThai == "Approved");

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ban(long id)
        {
            var user = await _context.NguoiDungs.FindAsync(id);
            if (user == null) return NotFound();

            user.TrangThai = "Banned";
            _context.Update(user);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đã khóa tài khoản!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Unban(long id)
        {
            var user = await _context.NguoiDungs.FindAsync(id);
            if (user == null) return NotFound();

            user.TrangThai = "Active";
            _context.Update(user);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đã mở khóa tài khoản!";
            return RedirectToAction(nameof(Index));
        }
    }
}
