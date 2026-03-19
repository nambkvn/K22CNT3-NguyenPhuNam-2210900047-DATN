using System;
using System.Collections.Generic;

namespace K22CNT3_NguyễnPhúNam_2210900047_DATN.Models.Entities;

public partial class GiaoDich
{
    public long Id { get; set; }

    public long IdNguoiMua { get; set; }

    public long IdNguoiBan { get; set; }

    public long IdSanPham { get; set; }

    public string MaGiaoDich { get; set; } = null!;

    public decimal SoTien { get; set; }

    public decimal? PhiDichVu { get; set; }

    public decimal TongTien { get; set; }

    public string PhuongThucThanhToan { get; set; } = null!;

    public string? TrangThai { get; set; }

    public string? DiaChiGiaoHang { get; set; }

    public string? SoDienThoaiNhan { get; set; }

    public string? TenNguoiNhan { get; set; }

    public string? MaThanhToanBenThuBa { get; set; }

    public string? ThongTinThanhToan { get; set; }

    public DateTime? NgayTao { get; set; }

    public DateTime? NgayThanhToan { get; set; }

    public DateTime? NgayHoanThanh { get; set; }

    public DateTime? NgayHuy { get; set; }

    public string? GhiChu { get; set; }

    public string? LyDoHuy { get; set; }

    public virtual ICollection<DanhGium> DanhGia { get; set; } = new List<DanhGium>();

    public virtual NguoiDung IdNguoiBanNavigation { get; set; } = null!;

    public virtual NguoiDung IdNguoiMuaNavigation { get; set; } = null!;

    public virtual SanPham IdSanPhamNavigation { get; set; } = null!;

    public virtual VanChuyen? VanChuyen { get; set; }
}
