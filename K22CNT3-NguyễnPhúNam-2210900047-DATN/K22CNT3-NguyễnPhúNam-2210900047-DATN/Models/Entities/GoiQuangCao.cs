using System;
using System.Collections.Generic;

namespace K22CNT3_NguyễnPhúNam_2210900047_DATN.Models.Entities;

public partial class GoiQuangCao
{
    public long Id { get; set; }

    public string TenGoi { get; set; } = null!;

    public string? MoTa { get; set; }

    public decimal Gia { get; set; }

    public int SoNgay { get; set; }

    public double? HeSoBoost { get; set; }

    public DateTime? NgayTao { get; set; }

    public virtual ICollection<QuangCao> QuangCaos { get; set; } = new List<QuangCao>();
}
