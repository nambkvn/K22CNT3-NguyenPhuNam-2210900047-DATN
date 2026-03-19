using System;
using System.Collections.Generic;

namespace K22CNT3_NguyễnPhúNam_2210900047_DATN.Models.Entities;

public partial class ThongBao
{
    public long Id { get; set; }

    public long IdNguoiDung { get; set; }

    public string LoaiThongBao { get; set; } = null!;

    public string TieuDe { get; set; } = null!;

    public string NoiDung { get; set; } = null!;

    public string? LienKet { get; set; }

    public bool? DaDoc { get; set; }

    public DateTime? NgayTao { get; set; }

    public virtual NguoiDung IdNguoiDungNavigation { get; set; } = null!;
}
