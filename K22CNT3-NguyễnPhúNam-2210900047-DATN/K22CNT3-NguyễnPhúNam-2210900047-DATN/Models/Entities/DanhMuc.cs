using System;
using System.Collections.Generic;

namespace K22CNT3_NguyễnPhúNam_2210900047_DATN.Models.Entities;

public partial class DanhMuc
{
    public long Id { get; set; }

    public string TenDanhMuc { get; set; } = null!;

    public string Slug { get; set; } = null!;

    public long? IdCha { get; set; }

    public string? Icon { get; set; }

    public int? ThuTu { get; set; }

    public DateTime? NgayTao { get; set; }

    public virtual DanhMuc? IdChaNavigation { get; set; }

    public virtual ICollection<DanhMuc> InverseIdChaNavigation { get; set; } = new List<DanhMuc>();

    public virtual ICollection<SanPham> SanPhams { get; set; } = new List<SanPham>();
}
