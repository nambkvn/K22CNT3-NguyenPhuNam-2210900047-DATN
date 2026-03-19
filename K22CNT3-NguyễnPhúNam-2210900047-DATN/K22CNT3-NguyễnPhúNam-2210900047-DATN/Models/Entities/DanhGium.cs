using System;
using System.Collections.Generic;

namespace K22CNT3_NguyễnPhúNam_2210900047_DATN.Models.Entities;

public partial class DanhGium
{
    public long Id { get; set; }

    public long IdGiaoDich { get; set; }

    public long IdNguoiDanhGia { get; set; }

    public long IdNguoiDuocDanhGia { get; set; }

    public int? SoSao { get; set; }

    public string? NhanXet { get; set; }

    public DateTime? NgayTao { get; set; }

    public virtual GiaoDich IdGiaoDichNavigation { get; set; } = null!;

    public virtual NguoiDung IdNguoiDanhGiaNavigation { get; set; } = null!;

    public virtual NguoiDung IdNguoiDuocDanhGiaNavigation { get; set; } = null!;
}
