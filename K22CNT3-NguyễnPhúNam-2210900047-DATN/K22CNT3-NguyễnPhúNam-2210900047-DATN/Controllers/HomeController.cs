using K22CNT3_NguyễnPhúNam_2210900047_DATN.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace K22CNT3_NguyễnPhúNam_2210900047_DATN.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Sản phẩm nổi bật
            var featuredProducts = await _context.SanPhams
                .Include(s => s.HinhAnhSanPhams)
                .Include(s => s.IdDanhMucNavigation)
                .Where(s => s.TrangThai == "Approved")
                .OrderByDescending(s => s.SoLuotXem)
                .Take(8)
                .ToListAsync();

            // Sản phẩm mới nhất
            var latestProducts = await _context.SanPhams
                .Include(s => s.HinhAnhSanPhams)
                .Include(s => s.IdDanhMucNavigation)
                .Where(s => s.TrangThai == "Approved")
                .OrderByDescending(s => s.NgayTao)
                .Take(8)
                .ToListAsync();

            // Danh mục
            var categories = await _context.DanhMucs
                .Take(8)
                .ToListAsync();

            ViewBag.FeaturedProducts = featuredProducts;
            ViewBag.LatestProducts = latestProducts;
            ViewBag.Categories = categories;

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }
    }
}
