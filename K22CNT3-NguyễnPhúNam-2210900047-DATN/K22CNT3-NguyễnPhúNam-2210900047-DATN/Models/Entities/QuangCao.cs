using System;
using System.Collections.Generic;

namespace K22CNT3_NguyễnPhúNam_2210900047_DATN.Models.Entities;

public partial class QuangCao
{
    public long Id { get; set; }

    public long IdSanPham { get; set; }

    public long IdNguoiDung { get; set; }

    public long IdGoiQuangCao { get; set; }

    public DateTime NgayBatDau { get; set; }

    public DateTime NgayKetThuc { get; set; }

    public int? LuotHienThi { get; set; }

    public int? LuotClick { get; set; }

    public string? TrangThai { get; set; }

    public DateTime? NgayTao { get; set; }

    public virtual GoiQuangCao IdGoiQuangCaoNavigation { get; set; } = null!;

    public virtual NguoiDung IdNguoiDungNavigation { get; set; } = null!;

    public virtual SanPham IdSanPhamNavigation { get; set; } = null!;
}
