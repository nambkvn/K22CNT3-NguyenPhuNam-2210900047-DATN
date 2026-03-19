using System;
using System.Collections.Generic;

namespace K22CNT3_NguyễnPhúNam_2210900047_DATN.Models.Entities;

public partial class VanChuyen
{
    public long Id { get; set; }

    public long IdGiaoDich { get; set; }

    public long IdSanPham { get; set; }

    public string? MaVanDon { get; set; }

    public string? DonViVanChuyen { get; set; }

    public string? TrangThai { get; set; }

    public string? TenNguoiNhan { get; set; }

    public string? SdtNguoiNhan { get; set; }

    public string? DiaChiNguoiNhan { get; set; }

    public decimal? PhiVanChuyen { get; set; }

    public DateTime? NgayGuiHang { get; set; }

    public DateTime? NgayDuKienGiao { get; set; }

    public DateTime? NgayGiaoThanhCong { get; set; }

    public string? ViTriHienTai { get; set; }

    public string? MoTaTrangThai { get; set; }

    public string? AnhXacNhanGiao { get; set; }

    public DateTime? NgayTao { get; set; }

    public virtual GiaoDich IdGiaoDichNavigation { get; set; } = null!;

    public virtual SanPham IdSanPhamNavigation { get; set; } = null!;
}
