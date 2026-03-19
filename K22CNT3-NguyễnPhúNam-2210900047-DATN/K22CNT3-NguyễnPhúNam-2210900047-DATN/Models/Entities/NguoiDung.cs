using System;
using System.Collections.Generic;

namespace K22CNT3_NguyễnPhúNam_2210900047_DATN.Models.Entities;

public partial class NguoiDung
{
    public long Id { get; set; }

    public string TenDangNhap { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string SoDienThoai { get; set; } = null!;

    public string MatKhauHash { get; set; } = null!;

    public string? TrangThai { get; set; }

    public bool? XacThucEmail { get; set; }

    public DateTime? NgayTao { get; set; }

    public DateTime? NgayCapNhat { get; set; }

    public virtual ICollection<BaoCao> BaoCaos { get; set; } = new List<BaoCao>();

    public virtual ICollection<CuocTroChuyen> CuocTroChuyenIdNguoiBanNavigations { get; set; } = new List<CuocTroChuyen>();

    public virtual ICollection<CuocTroChuyen> CuocTroChuyenIdNguoiMuaNavigations { get; set; } = new List<CuocTroChuyen>();

    public virtual ICollection<DanhGium> DanhGiumIdNguoiDanhGiaNavigations { get; set; } = new List<DanhGium>();

    public virtual ICollection<DanhGium> DanhGiumIdNguoiDuocDanhGiaNavigations { get; set; } = new List<DanhGium>();

    public virtual ICollection<GiaoDich> GiaoDichIdNguoiBanNavigations { get; set; } = new List<GiaoDich>();

    public virtual ICollection<GiaoDich> GiaoDichIdNguoiMuaNavigations { get; set; } = new List<GiaoDich>();

    public virtual HoSoNguoiDung? HoSoNguoiDung { get; set; }

    public virtual ICollection<LichSuTimKiem> LichSuTimKiems { get; set; } = new List<LichSuTimKiem>();

    public virtual QuanTriVien? QuanTriVien { get; set; }

    public virtual ICollection<QuangCao> QuangCaos { get; set; } = new List<QuangCao>();

    public virtual ICollection<SanPham> SanPhams { get; set; } = new List<SanPham>();

    public virtual ICollection<TheoDoi> TheoDoiIdNguoiDuocTheoDoiNavigations { get; set; } = new List<TheoDoi>();

    public virtual ICollection<TheoDoi> TheoDoiIdNguoiTheoDoiNavigations { get; set; } = new List<TheoDoi>();

    public virtual ICollection<ThongBao> ThongBaos { get; set; } = new List<ThongBao>();

    public virtual ICollection<TinNhan> TinNhans { get; set; } = new List<TinNhan>();

    public virtual ICollection<YeuThich> YeuThiches { get; set; } = new List<YeuThich>();
}