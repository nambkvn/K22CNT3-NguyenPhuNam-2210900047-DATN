using System;
using System.Collections.Generic;

namespace K22CNT3_NguyễnPhúNam_2210900047_DATN.Models.Entities;

public partial class SanPham
{
    public long Id { get; set; }

    public long IdNguoiDung { get; set; }

    public long IdDanhMuc { get; set; }

    public string TieuDe { get; set; } = null!;

    public string? MoTa { get; set; }

    public decimal Gia { get; set; }

    public string TinhTrang { get; set; } = null!;

    public string? TinhThanh { get; set; }

    public string? QuanHuyen { get; set; }

    public string? TrangThai { get; set; }

    public int? SoLuotXem { get; set; }

    public bool? DaBan { get; set; }

    public DateTime? NgayTao { get; set; }

    public DateTime? NgayHetHan { get; set; }

    public virtual ICollection<BaoCao> BaoCaos { get; set; } = new List<BaoCao>();

    public virtual ICollection<CuocTroChuyen> CuocTroChuyens { get; set; } = new List<CuocTroChuyen>();

    public virtual ICollection<GiaoDich> GiaoDiches { get; set; } = new List<GiaoDich>();

    public virtual ICollection<HinhAnhSanPham> HinhAnhSanPhams { get; set; } = new List<HinhAnhSanPham>();

    public virtual DanhMuc IdDanhMucNavigation { get; set; } = null!;

    public virtual NguoiDung IdNguoiDungNavigation { get; set; } = null!;

    public virtual QuangCao? QuangCao { get; set; }

    public virtual ICollection<ThuocTinhSanPham> ThuocTinhSanPhams { get; set; } = new List<ThuocTinhSanPham>();

    public virtual ICollection<VanChuyen> VanChuyens { get; set; } = new List<VanChuyen>();

    public virtual ICollection<YeuThich> YeuThiches { get; set; } = new List<YeuThich>();
}
