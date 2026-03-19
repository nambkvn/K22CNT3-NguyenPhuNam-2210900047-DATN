using System;
using System.Collections.Generic;

namespace K22CNT3_NguyễnPhúNam_2210900047_DATN.Models.Entities;

public partial class HinhAnhSanPham
{
    public long Id { get; set; }

    public long IdSanPham { get; set; }

    public string UrlAnh { get; set; } = null!;

    public string? UrlThumbnail { get; set; }

    public int? ThuTu { get; set; }

    public bool? LaAnhDaiDien { get; set; }

    public DateTime? NgayTao { get; set; }

    public virtual SanPham IdSanPhamNavigation { get; set; } = null!;
}
