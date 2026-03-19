using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using K22CNT3_NguyễnPhúNam_2210900047_DATN.Models.Entities;
using K22CNT3_NguyễnPhúNam_2210900047_DATN.Models;

namespace K22CNT3_NguyễnPhúNam_2210900047_DATN.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Products
        public async Task<IActionResult> Index(string status = "Pending")
        {
            var query = _context.SanPhams
                .Include(s => s.IdDanhMucNavigation)
                .Include(s => s.IdNguoiDungNavigation)
                .Include(s => s.HinhAnhSanPhams)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(s => s.TrangThai == status);
            }

            var products = await query
                .OrderByDescending(s => s.NgayTao)
                .ToListAsync();

            ViewBag.CurrentStatus = status;
            ViewBag.PendingCount = await _context.SanPhams.CountAsync(s => s.TrangThai == "Pending");
            ViewBag.ApprovedCount = await _context.SanPhams.CountAsync(s => s.TrangThai == "Approved");
            ViewBag.RejectedCount = await _context.SanPhams.CountAsync(s => s.TrangThai == "Rejected");

            return View(products);
        }

        // GET: Admin/Products/Details/5
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null) return NotFound();

            var product = await _context.SanPhams
                .Include(s => s.IdDanhMucNavigation)
                .Include(s => s.IdNguoiDungNavigation)
                .Include(s => s.HinhAnhSanPhams)
                .Include(s => s.ThuocTinhSanPhams)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (product == null) return NotFound();

            return View(product);
        }

        // POST: Admin/Products/Approve/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(long id)
        {
            var product = await _context.SanPhams.FindAsync(id);
            if (product == null) return NotFound();

            product.TrangThai = "Approved";
            _context.Update(product);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đã duyệt sản phẩm thành công!";
            return RedirectToAction(nameof(Index));
        }

        // POST: Admin/Products/Reject/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(long id, string reason)
        {
            var product = await _context.SanPhams.FindAsync(id);
            if (product == null) return NotFound();

            product.TrangThai = "Rejected";
            // TODO: Send notification to user with reason
            _context.Update(product);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đã từ chối sản phẩm!";
            return RedirectToAction(nameof(Index));
        }

        // POST: Admin/Products/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(long id)
        {
            var product = await _context.SanPhams.FindAsync(id);
            if (product == null) return NotFound();

            product.TrangThai = "Deleted";
            _context.Update(product);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đã xóa sản phẩm!";
            return RedirectToAction(nameof(Index));
        }
    }
}