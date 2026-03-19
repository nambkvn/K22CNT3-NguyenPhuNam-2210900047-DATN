using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using K22CNT3_NguyễnPhúNam_2210900047_DATN.Models.Entities;
using K22CNT3_NguyễnPhúNam_2210900047_DATN.Models;

namespace K22CNT3_NguyễnPhúNam_2210900047_DATN.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ModelState.AddModelError("", "Email và mật khẩu không được để trống");
                return View();
            }

            var user = await _context.NguoiDungs.FirstOrDefaultAsync(u => u.Email == email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.MatKhauHash))
            {
                ModelState.AddModelError("", "Email hoặc mật khẩu không đúng");
                return View();
            }

            if (user.TrangThai != "Active")
            {
                ModelState.AddModelError("", "Tài khoản không hoạt động");
                return View();
            }

            HttpContext.Session.SetInt32("UserId", (int)user.Id);
            HttpContext.Session.SetString("UserEmail", user.Email);
            HttpContext.Session.SetString("UserName", user.TenDangNhap);

            TempData["SuccessMessage"] = "Đăng nhập thành công!";
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(string tenDangNhap, string email, string matKhau, string xacNhanMatKhau, string soDienThoai)
        {
            if (string.IsNullOrEmpty(tenDangNhap) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(matKhau))
            {
                ModelState.AddModelError("", "Vui lòng điền đầy đủ thông tin");
                return View();
            }

            if (matKhau != xacNhanMatKhau)
            {
                ModelState.AddModelError("", "Mật khẩu không khớp");
                return View();
            }

            if (await _context.NguoiDungs.AnyAsync(u => u.Email == email))
            {
                ModelState.AddModelError("", "Email đã tồn tại");
                return View();
            }

            var user = new NguoiDung
            {
                TenDangNhap = tenDangNhap,
                Email = email,
                SoDienThoai = soDienThoai ?? "",
                MatKhauHash = BCrypt.Net.BCrypt.HashPassword(matKhau),
                TrangThai = "Active",
                XacThucEmail = false,
                NgayTao = DateTime.Now,
                NgayCapNhat = DateTime.Now
            };

            _context.NguoiDungs.Add(user);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đăng ký thành công!";
            return RedirectToAction("Login");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Profile()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login");

            var user = await _context.NguoiDungs
                .Include(u => u.HoSoNguoiDung)
                .FirstOrDefaultAsync(u => u.Id == userId);

            return user == null ? NotFound() : View(user);
        }
    }
}
