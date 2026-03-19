using System;
using System.Collections.Generic;

namespace K22CNT3_NguyễnPhúNam_2210900047_DATN.Models.Entities;

public partial class BaoCao
{
    public long Id { get; set; }

    public long IdNguoiBaoCao { get; set; }

    public long IdSanPham { get; set; }

    public string LyDo { get; set; } = null!;

    public string? MoTa { get; set; }

    public string? TrangThai { get; set; }

    public string? PhanHoiAdmin { get; set; }

    public DateTime? NgayTao { get; set; }

    public DateTime? NgayXuLy { get; set; }

    public virtual NguoiDung IdNguoiBaoCaoNavigation { get; set; } = null!;

    public virtual SanPham IdSanPhamNavigation { get; set; } = null!;
}
