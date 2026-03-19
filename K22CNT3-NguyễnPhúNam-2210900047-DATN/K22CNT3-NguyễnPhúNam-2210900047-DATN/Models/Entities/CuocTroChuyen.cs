using System;
using System.Collections.Generic;

namespace K22CNT3_NguyễnPhúNam_2210900047_DATN.Models.Entities;

public partial class CuocTroChuyen
{
    public long Id { get; set; }

    public long IdNguoiMua { get; set; }

    public long IdNguoiBan { get; set; }

    public long IdSanPham { get; set; }

    public string? TinNhanCuoi { get; set; }

    public DateTime? ThoiGianCuoi { get; set; }

    public DateTime? NgayTao { get; set; }

    public virtual NguoiDung IdNguoiBanNavigation { get; set; } = null!;

    public virtual NguoiDung IdNguoiMuaNavigation { get; set; } = null!;

    public virtual SanPham IdSanPhamNavigation { get; set; } = null!;

    public virtual ICollection<TinNhan> TinNhans { get; set; } = new List<TinNhan>();
}
