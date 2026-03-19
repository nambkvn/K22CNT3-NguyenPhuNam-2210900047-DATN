using System;
using System.Collections.Generic;

namespace K22CNT3_NguyễnPhúNam_2210900047_DATN.Models.Entities;

public partial class TuKhoaTimKiem
{
    public long Id { get; set; }

    public string TuKhoa { get; set; } = null!;

    public int? SoLanTim { get; set; }

    public DateTime? NgayCapNhat { get; set; }
}
