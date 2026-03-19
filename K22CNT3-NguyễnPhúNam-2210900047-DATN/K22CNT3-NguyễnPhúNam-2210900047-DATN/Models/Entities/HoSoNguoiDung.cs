using System;
using System.Collections.Generic;

namespace K22CNT3_NguyễnPhúNam_2210900047_DATN.Models.Entities;

public partial class HoSoNguoiDung
{
    public long Id { get; set; }

    public long IdNguoiDung { get; set; }

    public string? HoVaTen { get; set; }

    public DateOnly? NgaySinh { get; set; }

    public string? GioiTinh { get; set; }

    public string? DiaChi { get; set; }

    public string? TinhThanh { get; set; }

    public string? QuanHuyen { get; set; }

    public string? AnhDaiDien { get; set; }

    public double? DiemUyTin { get; set; }

    public int? SoSanPhamDaBan { get; set; }

    public int? SoSanPhamDaMua { get; set; }

    public DateTime? NgayTao { get; set; }

    public virtual NguoiDung IdNguoiDungNavigation { get; set; } = null!;
}
