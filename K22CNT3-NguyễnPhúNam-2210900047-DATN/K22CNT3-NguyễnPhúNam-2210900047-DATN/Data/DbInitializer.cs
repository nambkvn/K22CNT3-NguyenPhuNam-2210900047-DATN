
using K22CNT3_NguyễnPhúNam_2210900047_DATN.Models.Entities;
using K22CNT3_NguyễnPhúNam_2210900047_DATN.Models;

namespace K22CNT3_NguyễnPhúNam_2210900047_DATN.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();

            // Check if already seeded
            if (context.DanhMucs.Any())
            {
                return;
            }

            var categories = new DanhMuc[]
            {
                new DanhMuc { TenDanhMuc = "Điện thoại" },
                new DanhMuc { TenDanhMuc = "Laptop" },
                new DanhMuc { TenDanhMuc = "Đồ gia dụng" },
                new DanhMuc { TenDanhMuc = "Thời trang" },
                new DanhMuc { TenDanhMuc = "Xe cộ" },
                new DanhMuc { TenDanhMuc = "Đồ điện tử" }
            };

            context.DanhMucs.AddRange(categories);
            context.SaveChanges();
        }
    }
}
