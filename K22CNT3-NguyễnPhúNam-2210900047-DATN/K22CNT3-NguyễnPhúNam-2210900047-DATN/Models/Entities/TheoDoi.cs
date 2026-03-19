using System;
using System.Collections.Generic;

namespace K22CNT3_NguyễnPhúNam_2210900047_DATN.Models.Entities;

public partial class TheoDoi
{
    public long Id { get; set; }

    public long IdNguoiTheoDoi { get; set; }

    public long IdNguoiDuocTheoDoi { get; set; }

    public DateTime? NgayTheoDoi { get; set; }

    public virtual NguoiDung IdNguoiDuocTheoDoiNavigation { get; set; } = null!;

    public virtual NguoiDung IdNguoiTheoDoiNavigation { get; set; } = null!;
}
