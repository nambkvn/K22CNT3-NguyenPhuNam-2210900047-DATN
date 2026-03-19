using System;
using System.Collections.Generic;

namespace K22CNT3_NguyễnPhúNam_2210900047_DATN.Models.Entities;

public partial class TinNhan
{
    public long Id { get; set; }

    public long IdCuocTroChuyen { get; set; }

    public long IdNguoiGui { get; set; }

    public string NoiDung { get; set; } = null!;

    public string? LoaiTinNhan { get; set; }

    public bool? DaDoc { get; set; }

    public DateTime? NgayGui { get; set; }

    public virtual CuocTroChuyen IdCuocTroChuyenNavigation { get; set; } = null!;

    public virtual NguoiDung IdNguoiGuiNavigation { get; set; } = null!;
}
