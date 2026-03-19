using System;
using System.Collections.Generic;

namespace K22CNT3_NguyễnPhúNam_2210900047_DATN.Models.Entities;

public partial class YeuThich
{
    public long Id { get; set; }

    public long IdNguoiDung { get; set; }

    public long IdSanPham { get; set; }

    public DateTime? NgayThem { get; set; }

    public virtual NguoiDung IdNguoiDungNavigation { get; set; } = null!;

    public virtual SanPham IdSanPhamNavigation { get; set; } = null!;
}
