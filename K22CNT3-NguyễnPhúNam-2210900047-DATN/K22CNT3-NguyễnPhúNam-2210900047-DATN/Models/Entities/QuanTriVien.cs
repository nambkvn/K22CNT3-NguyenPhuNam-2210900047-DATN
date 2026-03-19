using System;
using System.Collections.Generic;

namespace K22CNT3_NguyễnPhúNam_2210900047_DATN.Models.Entities;

public partial class QuanTriVien
{
    public long Id { get; set; }

    public long IdNguoiDung { get; set; }

    public string VaiTro { get; set; } = null!;

    public string? QuyenHan { get; set; }

    public DateTime? NgayTao { get; set; }

    public virtual NguoiDung IdNguoiDungNavigation { get; set; } = null!;
}
