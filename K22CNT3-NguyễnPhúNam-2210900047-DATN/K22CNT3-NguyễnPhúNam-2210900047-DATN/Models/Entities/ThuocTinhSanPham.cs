using System;
using System.Collections.Generic;

namespace K22CNT3_NguyễnPhúNam_2210900047_DATN.Models.Entities;

public partial class ThuocTinhSanPham
{
    public long Id { get; set; }

    public long IdSanPham { get; set; }

    public string TenThuocTinh { get; set; } = null!;

    public string GiaTri { get; set; } = null!;

    public virtual SanPham IdSanPhamNavigation { get; set; } = null!;
}
