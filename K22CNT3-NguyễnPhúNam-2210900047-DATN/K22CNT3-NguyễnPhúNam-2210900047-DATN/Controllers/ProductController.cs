using K22CNT3_NguyễnPhúNam_2210900047_DATN.Models.Entities;
using K22CNT3_NguyễnPhúNam_2210900047_DATN.Models;
using K22CNT3_NguyễnPhúNam_2210900047_DATN.Models.ViewModels;
using K22CNT3_NguyễnPhúNam_2210900047_DATN.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace K22CNT3_NguyễnPhúNam_2210900047_DATN.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly CloudinaryService _cloudinaryService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ProductsController(
            ApplicationDbContext context,
            CloudinaryService cloudinaryService,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _cloudinaryService = cloudinaryService;
            _httpContextAccessor = httpContextAccessor;
        }

        // Lấy User ID từ Session
        private long? GetCurrentUserId()
        {
            return _httpContextAccessor.HttpContext?.Session.GetInt32("UserId");
        }

        // GET: Products/Create
        public IActionResult Create()
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                TempData["ErrorMessage"] = "Vui lòng đăng nhập để đăng tin!";
                return RedirectToAction("Login", "Account");
            }

            ViewBag.Categories = _context.DanhMucs.ToList();
            return View();
        }

        // POST: Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SanPhamViewModel model)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = _context.DanhMucs.ToList();
                return View(model);
            }

            try
            {
                // 1. Tạo sản phẩm
                var product = new SanPham
                {
                    IdNguoiDung = userId.Value,
                    IdDanhMuc = model.IdDanhMuc,
                    TieuDe = model.TieuDe,
                    MoTa = model.MoTa,
                    Gia = model.Gia,
                    TinhTrang = model.TinhTrang,
                    TinhThanh = model.TinhThanh,
                    QuanHuyen = model.QuanHuyen,
                    TrangThai = "Pending", // Chờ admin duyệt
                    SoLuotXem = 0,
                    DaBan = false,
                    NgayTao = DateTime.Now,
                    NgayHetHan = DateTime.Now.AddDays(30)
                };

                _context.SanPhams.Add(product);
                await _context.SaveChangesAsync();

                // 2. Upload ảnh lên Cloudinary
                if (model.HinhAnh != null && model.HinhAnh.Count > 0)
                {
                    var imageUrls = await _cloudinaryService
                        .UploadMultipleImagesAsync(model.HinhAnh);

                    // 3. Lưu URLs vào database
                    for (int i = 0; i < imageUrls.Count; i++)
                    {
                        var image = new HinhAnhSanPham
                        {
                            IdSanPham = product.Id,
                            UrlAnh = imageUrls[i],
                            ThuTu = i + 1,
                            LaAnhDaiDien = i == 0, // Ảnh đầu làm ảnh đại diện
                            NgayTao = DateTime.Now
                        };
                        _context.HinhAnhSanPhams.Add(image);
                    }

                    await _context.SaveChangesAsync();
                }

                // 4. Lưu thuộc tính sản phẩm (nếu có)
                if (model.ThuocTinh != null && model.ThuocTinh.Count > 0)
                {
                    foreach (var attr in model.ThuocTinh)
                    {
                        if (!string.IsNullOrEmpty(attr.Value))
                        {
                            var thuocTinh = new ThuocTinhSanPham
                            {
                                IdSanPham = product.Id,
                                TenThuocTinh = attr.Key,
                                GiaTri = attr.Value
                            };
                            _context.ThuocTinhSanPhams.Add(thuocTinh);
                        }
                    }
                    await _context.SaveChangesAsync();
                }

                TempData["SuccessMessage"] =
                    "Đăng sản phẩm thành công! Đang chờ admin duyệt.";
                return RedirectToAction(nameof(MyProducts));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("",
                    "Có lỗi xảy ra: " + ex.Message);
                ViewBag.Categories = _context.DanhMucs.ToList();
                return View(model);
            }
        }

        // GET: Products/Edit/5
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null) return NotFound();

            var userId = GetCurrentUserId();
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var product = await _context.SanPhams
                .Include(s => s.HinhAnhSanPhams)
                .Include(s => s.ThuocTinhSanPhams)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (product == null) return NotFound();

            // Kiểm tra quyền sở hữu
            if (product.IdNguoiDung != userId.Value)
            {
                TempData["ErrorMessage"] =
                    "Bạn không có quyền chỉnh sửa sản phẩm này!";
                return RedirectToAction(nameof(MyProducts));
            }

            ViewBag.Categories = _context.DanhMucs.ToList();
            ViewBag.ExistingImages = product.HinhAnhSanPhams.ToList();

            return View(product);
        }

        // POST: Products/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, SanPham product,
            List<IFormFile>? newImages, List<long>? deleteImageIds)
        {
            if (id != product.Id) return NotFound();

            var userId = GetCurrentUserId();
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var existingProduct = await _context.SanPhams
                .Include(s => s.HinhAnhSanPhams)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (existingProduct == null) return NotFound();

            if (existingProduct.IdNguoiDung != userId.Value)
            {
                return Forbid();
            }

            try
            {
                // Update thông tin cơ bản
                existingProduct.TieuDe = product.TieuDe;
                existingProduct.MoTa = product.MoTa;
                existingProduct.Gia = product.Gia;
                existingProduct.TinhTrang = product.TinhTrang;
                existingProduct.TinhThanh = product.TinhThanh;
                existingProduct.QuanHuyen = product.QuanHuyen;
                existingProduct.IdDanhMuc = product.IdDanhMuc;

                // Xóa ảnh cũ (nếu có)
                if (deleteImageIds != null && deleteImageIds.Count > 0)
                {
                    var imagesToDelete = existingProduct.HinhAnhSanPhams
                        .Where(img => deleteImageIds.Contains(img.Id))
                        .ToList();

                    _context.HinhAnhSanPhams.RemoveRange(imagesToDelete);
                }

                // Upload ảnh mới
                if (newImages != null && newImages.Count > 0)
                {
                    var imageUrls = await _cloudinaryService
                        .UploadMultipleImagesAsync(newImages);

                    var currentMaxOrder = existingProduct.HinhAnhSanPhams
                        .Max(img => (int?)img.ThuTu) ?? 0;

                    for (int i = 0; i < imageUrls.Count; i++)
                    {
                        var image = new HinhAnhSanPham
                        {
                            IdSanPham = existingProduct.Id,
                            UrlAnh = imageUrls[i],
                            ThuTu = currentMaxOrder + i + 1,
                            LaAnhDaiDien = false,
                            NgayTao = DateTime.Now
                        };
                        _context.HinhAnhSanPhams.Add(image);
                    }
                }

                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Cập nhật sản phẩm thành công!";
                return RedirectToAction(nameof(MyProducts));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Lỗi: " + ex.Message);
                ViewBag.Categories = _context.DanhMucs.ToList();
                return View(product);
            }
        }

        // GET: Products/MyProducts
        public async Task<IActionResult> MyProducts()
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var products = await _context.SanPhams
                .Include(s => s.IdDanhMucNavigation)
                .Include(s => s.HinhAnhSanPhams)
                .Where(s => s.IdNguoiDung == userId.Value)
                .OrderByDescending(s => s.NgayTao)
                .ToListAsync();

            ViewBag.PendingCount = products
                .Count(p => p.TrangThai == "Pending");
            ViewBag.ApprovedCount = products
                .Count(p => p.TrangThai == "Approved");
            ViewBag.RejectedCount = products
                .Count(p => p.TrangThai == "Rejected");

            return View(products);
        }

        // POST: Products/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var product = await _context.SanPhams
                .FirstOrDefaultAsync(s => s.Id == id);

            if (product == null) return NotFound();

            if (product.IdNguoiDung != userId.Value)
            {
                return Forbid();
            }

            // Soft delete
            product.TrangThai = "Deleted";
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Xóa sản phẩm thành công!";
            return RedirectToAction(nameof(MyProducts));
        }
    }
}
