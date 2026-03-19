using System;
using System.Collections.Generic;

namespace K22CNT3_NguyễnPhúNam_2210900047_DATN.Models.Entities;

public partial class LichSuTimKiem
{
    public long Id { get; set; }

    public long? IdNguoiDung { get; set; }

    public string TuKhoa { get; set; } = null!;

    public int? KetQuaTimThay { get; set; }

    public DateTime? NgayTim { get; set; }

    public virtual NguoiDung? IdNguoiDungNavigation { get; set; }
}
