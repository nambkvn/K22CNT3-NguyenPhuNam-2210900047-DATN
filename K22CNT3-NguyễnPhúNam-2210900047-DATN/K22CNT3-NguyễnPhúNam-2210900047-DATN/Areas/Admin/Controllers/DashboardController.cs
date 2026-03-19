using K22CNT3_NguyễnPhúNam_2210900047_DATN.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace K22CNT3_NguyễnPhúNam_2210900047_DATN.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // === THỐNG KÊ TỔNG QUAN ===
            ViewBag.TotalUsers = await _context.NguoiDungs.CountAsync();
            ViewBag.TotalProducts = await _context.SanPhams.CountAsync();
            ViewBag.TotalCategories = await _context.DanhMucs.CountAsync();
            ViewBag.TotalTransactions = await _context.GiaoDiches.CountAsync();

            // === THỐNG KÊ SẢN PHẨM THEO TRẠNG THÁI ===
            ViewBag.PendingProducts = await _context.SanPhams
                .Where(s => s.TrangThai == "Pending")
                .CountAsync();

            ViewBag.ApprovedProducts = await _context.SanPhams
                .Where(s => s.TrangThai == "Approved")
                .CountAsync();

            ViewBag.RejectedProducts = await _context.SanPhams
                .Where(s => s.TrangThai == "Rejected")
                .CountAsync();

            // === THỐNG KÊ NGƯỜI DÙNG ===
            ViewBag.ActiveUsers = await _context.NguoiDungs
                .Where(u => u.TrangThai == "Active")
                .CountAsync();

            ViewBag.BannedUsers = await _context.NguoiDungs
                .Where(u => u.TrangThai == "Banned")
                .CountAsync();

            ViewBag.NewUsersThisMonth = await _context.NguoiDungs
                .Where(u => u.NgayTao.HasValue &&
                       u.NgayTao.Value.Month == DateTime.Now.Month &&
                       u.NgayTao.Value.Year == DateTime.Now.Year)
                .CountAsync();

            // === THỐNG KÊ GIAO DỊCH ===
            var transactions = await _context.GiaoDiches
                .Where(g => g.TrangThai == "Completed")
                .ToListAsync();

            ViewBag.TotalRevenue = transactions.Sum(t => t.PhiDichVu ?? 0);
            ViewBag.CompletedTransactions = transactions.Count;

            // === DOANH THU 6 THÁNG GẦN NHẤT ===
            var revenueByMonth = await _context.GiaoDiches
                .Where(g => g.TrangThai == "Completed" &&
                       g.NgayTao.HasValue &&
                       g.NgayTao.Value >= DateTime.Now.AddMonths(-6))
                .GroupBy(g => new {
                    Year = g.NgayTao.Value.Year,
                    Month = g.NgayTao.Value.Month
                })
                .Select(g => new
                {
                    g.Key.Year,
                    g.Key.Month,
                    Revenue = g.Sum(x => x.PhiDichVu ?? 0),
                    Count = g.Count()
                })
                .OrderBy(x => x.Year)
                .ThenBy(x => x.Month)
                .ToListAsync();

            ViewBag.RevenueByMonth = revenueByMonth;

            // === SẢN PHẨM MỚI NHẤT (10) ===
            var latestProducts = await _context.SanPhams
                .Include(s => s.IdNguoiDungNavigation)
                .Include(s => s.IdDanhMucNavigation)
                .Include(s => s.HinhAnhSanPhams)
                .OrderByDescending(s => s.NgayTao)
                .Take(10)
                .ToListAsync();

            ViewBag.LatestProducts = latestProducts;

            // === TOP DANH MỤC (theo số sản phẩm) ===
            var topCategories = await _context.DanhMucs
                .Select(dm => new
                {
                    Category = dm,
                    ProductCount = _context.SanPhams
                        .Count(s => s.IdDanhMuc == dm.Id &&
                               s.TrangThai == "Approved")
                })
                .OrderByDescending(x => x.ProductCount)
                .Take(5)
                .ToListAsync();

            ViewBag.TopCategories = topCategories;

            // === NGƯỜI BÁN HÀNG ĐẦU (Top 5) ===
            var topSellers = await _context.NguoiDungs
                .Include(u => u.HoSoNguoiDung)
                .OrderByDescending(u => u.HoSoNguoiDung.SoSanPhamDaBan)
                .Take(5)
                .ToListAsync();

            ViewBag.TopSellers = topSellers;

            return View();
        }

        // API endpoint cho chart (dùng cho JavaScript)
        [HttpGet]
        public async Task<JsonResult> GetRevenueChartData()
        {
            var data = await _context.GiaoDiches
                .Where(g => g.TrangThai == "Completed" &&
                       g.NgayTao.HasValue &&
                       g.NgayTao.Value >= DateTime.Now.AddMonths(-12))
                .GroupBy(g => new {
                    Year = g.NgayTao.Value.Year,
                    Month = g.NgayTao.Value.Month
                })
                .Select(g => new
                {
                    Label = $"{g.Key.Month}/{g.Key.Year}",
                    Revenue = g.Sum(x => x.PhiDichVu ?? 0),
                    Transactions = g.Count()
                })
                .OrderBy(x => x.Label)
                .ToListAsync();

            return Json(data);
        }

        [HttpGet]
        public async Task<JsonResult> GetProductStatsData()
        {
            var data = new
            {
                Pending = await _context.SanPhams
                    .CountAsync(s => s.TrangThai == "Pending"),
                Approved = await _context.SanPhams
                    .CountAsync(s => s.TrangThai == "Approved"),
                Rejected = await _context.SanPhams
                    .CountAsync(s => s.TrangThai == "Rejected"),
                Sold = await _context.SanPhams
                    .CountAsync(s => s.DaBan == true)
            };

            return Json(data);
        }
    }
}
