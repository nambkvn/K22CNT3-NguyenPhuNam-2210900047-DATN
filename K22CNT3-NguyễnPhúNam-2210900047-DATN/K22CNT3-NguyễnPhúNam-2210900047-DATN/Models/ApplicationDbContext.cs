using System;
using System.Collections.Generic;
using K22CNT3_NguyễnPhúNam_2210900047_DATN.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace K22CNT3_NguyễnPhúNam_2210900047_DATN.Models;

public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext()
    {
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<BaoCao> BaoCaos { get; set; }

    public virtual DbSet<CuocTroChuyen> CuocTroChuyens { get; set; }

    public virtual DbSet<DanhGium> DanhGia { get; set; }

    public virtual DbSet<DanhMuc> DanhMucs { get; set; }

    public virtual DbSet<GiaoDich> GiaoDiches { get; set; }

    public virtual DbSet<GoiQuangCao> GoiQuangCaos { get; set; }

    public virtual DbSet<HinhAnhSanPham> HinhAnhSanPhams { get; set; }

    public virtual DbSet<HoSoNguoiDung> HoSoNguoiDungs { get; set; }

    public virtual DbSet<LichSuTimKiem> LichSuTimKiems { get; set; }

    public virtual DbSet<NguoiDung> NguoiDungs { get; set; }

    public virtual DbSet<QuanTriVien> QuanTriViens { get; set; }

    public virtual DbSet<QuangCao> QuangCaos { get; set; }

    public virtual DbSet<SanPham> SanPhams { get; set; }

    public virtual DbSet<TheoDoi> TheoDois { get; set; }

    public virtual DbSet<ThongBao> ThongBaos { get; set; }

    public virtual DbSet<ThuocTinhSanPham> ThuocTinhSanPhams { get; set; }

    public virtual DbSet<TinNhan> TinNhans { get; set; }

    public virtual DbSet<TuKhoaTimKiem> TuKhoaTimKiems { get; set; }

    public virtual DbSet<VanChuyen> VanChuyens { get; set; }

    public virtual DbSet<YeuThich> YeuThiches { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=WebsiteMuaBanDoCu;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BaoCao>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__BAO_CAO__3214EC279983B52D");

            entity.ToTable("BAO_CAO");

            entity.HasIndex(e => e.TrangThai, "IX_TRANG_THAI");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.IdNguoiBaoCao).HasColumnName("ID_NGUOI_BAO_CAO");
            entity.Property(e => e.IdSanPham).HasColumnName("ID_SAN_PHAM");
            entity.Property(e => e.LyDo)
                .HasMaxLength(100)
                .HasColumnName("LY_DO");
            entity.Property(e => e.MoTa)
                .HasMaxLength(2000)
                .HasColumnName("MO_TA");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("NGAY_TAO");
            entity.Property(e => e.NgayXuLy)
                .HasColumnType("datetime")
                .HasColumnName("NGAY_XU_LY");
            entity.Property(e => e.PhanHoiAdmin)
                .HasMaxLength(2000)
                .HasColumnName("PHAN_HOI_ADMIN");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(30)
                .HasDefaultValue("Pending")
                .HasColumnName("TRANG_THAI");

            entity.HasOne(d => d.IdNguoiBaoCaoNavigation).WithMany(p => p.BaoCaos)
                .HasForeignKey(d => d.IdNguoiBaoCao)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__BAO_CAO__ID_NGUO__17F790F9");

            entity.HasOne(d => d.IdSanPhamNavigation).WithMany(p => p.BaoCaos)
                .HasForeignKey(d => d.IdSanPham)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__BAO_CAO__ID_SAN___18EBB532");
        });

        modelBuilder.Entity<CuocTroChuyen>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__CUOC_TRO__3214EC27623CBB53");

            entity.ToTable("CUOC_TRO_CHUYEN");

            entity.HasIndex(e => e.IdNguoiBan, "IX_ID_NGUOI_BAN");

            entity.HasIndex(e => e.IdNguoiMua, "IX_ID_NGUOI_MUA");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.IdNguoiBan).HasColumnName("ID_NGUOI_BAN");
            entity.Property(e => e.IdNguoiMua).HasColumnName("ID_NGUOI_MUA");
            entity.Property(e => e.IdSanPham).HasColumnName("ID_SAN_PHAM");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("NGAY_TAO");
            entity.Property(e => e.ThoiGianCuoi)
                .HasColumnType("datetime")
                .HasColumnName("THOI_GIAN_CUOI");
            entity.Property(e => e.TinNhanCuoi)
                .HasMaxLength(1000)
                .HasColumnName("TIN_NHAN_CUOI");

            entity.HasOne(d => d.IdNguoiBanNavigation).WithMany(p => p.CuocTroChuyenIdNguoiBanNavigations)
                .HasForeignKey(d => d.IdNguoiBan)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CUOC_TRO___ID_NG__74AE54BC");

            entity.HasOne(d => d.IdNguoiMuaNavigation).WithMany(p => p.CuocTroChuyenIdNguoiMuaNavigations)
                .HasForeignKey(d => d.IdNguoiMua)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CUOC_TRO___ID_NG__73BA3083");

            entity.HasOne(d => d.IdSanPhamNavigation).WithMany(p => p.CuocTroChuyens)
                .HasForeignKey(d => d.IdSanPham)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CUOC_TRO___ID_SA__75A278F5");
        });

        modelBuilder.Entity<DanhGium>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__DANH_GIA__3214EC2760FEE9EE");

            entity.ToTable("DANH_GIA");

            entity.HasIndex(e => e.IdNguoiDuocDanhGia, "IX_ID_NGUOI_DUOC_DANH_GIA");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.IdGiaoDich).HasColumnName("ID_GIAO_DICH");
            entity.Property(e => e.IdNguoiDanhGia).HasColumnName("ID_NGUOI_DANH_GIA");
            entity.Property(e => e.IdNguoiDuocDanhGia).HasColumnName("ID_NGUOI_DUOC_DANH_GIA");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("NGAY_TAO");
            entity.Property(e => e.NhanXet)
                .HasMaxLength(2000)
                .HasColumnName("NHAN_XET");
            entity.Property(e => e.SoSao).HasColumnName("SO_SAO");

            entity.HasOne(d => d.IdGiaoDichNavigation).WithMany(p => p.DanhGia)
                .HasForeignKey(d => d.IdGiaoDich)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DANH_GIA__ID_GIA__01142BA1");

            entity.HasOne(d => d.IdNguoiDanhGiaNavigation).WithMany(p => p.DanhGiumIdNguoiDanhGiaNavigations)
                .HasForeignKey(d => d.IdNguoiDanhGia)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DANH_GIA__ID_NGU__02084FDA");

            entity.HasOne(d => d.IdNguoiDuocDanhGiaNavigation).WithMany(p => p.DanhGiumIdNguoiDuocDanhGiaNavigations)
                .HasForeignKey(d => d.IdNguoiDuocDanhGia)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DANH_GIA__ID_NGU__02FC7413");
        });

        modelBuilder.Entity<DanhMuc>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__DANH_MUC__3214EC2767D1DE51");

            entity.ToTable("DANH_MUC");

            entity.HasIndex(e => e.IdCha, "IX_ID_CHA");

            entity.HasIndex(e => e.Slug, "IX_SLUG");

            entity.HasIndex(e => e.Slug, "UQ__DANH_MUC__A43AD45C5149CBC3").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Icon)
                .HasMaxLength(100)
                .HasColumnName("ICON");
            entity.Property(e => e.IdCha).HasColumnName("ID_CHA");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("NGAY_TAO");
            entity.Property(e => e.Slug)
                .HasMaxLength(200)
                .HasColumnName("SLUG");
            entity.Property(e => e.TenDanhMuc)
                .HasMaxLength(200)
                .HasColumnName("TEN_DANH_MUC");
            entity.Property(e => e.ThuTu)
                .HasDefaultValue(0)
                .HasColumnName("THU_TU");

            entity.HasOne(d => d.IdChaNavigation).WithMany(p => p.InverseIdChaNavigation)
                .HasForeignKey(d => d.IdCha)
                .HasConstraintName("FK__DANH_MUC__ID_CHA__4F7CD00D");
        });

        modelBuilder.Entity<GiaoDich>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__GIAO_DIC__3214EC274BBA55B7");

            entity.ToTable("GIAO_DICH");

            entity.HasIndex(e => e.IdNguoiBan, "IX_ID_NGUOI_BAN");

            entity.HasIndex(e => e.IdNguoiMua, "IX_ID_NGUOI_MUA");

            entity.HasIndex(e => e.MaGiaoDich, "IX_MA_GIAO_DICH");

            entity.HasIndex(e => e.TrangThai, "IX_TRANG_THAI");

            entity.HasIndex(e => e.MaGiaoDich, "UQ__GIAO_DIC__FA3A123E99D25A4C").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.DiaChiGiaoHang)
                .HasMaxLength(500)
                .HasColumnName("DIA_CHI_GIAO_HANG");
            entity.Property(e => e.GhiChu)
                .HasMaxLength(1000)
                .HasColumnName("GHI_CHU");
            entity.Property(e => e.IdNguoiBan).HasColumnName("ID_NGUOI_BAN");
            entity.Property(e => e.IdNguoiMua).HasColumnName("ID_NGUOI_MUA");
            entity.Property(e => e.IdSanPham).HasColumnName("ID_SAN_PHAM");
            entity.Property(e => e.LyDoHuy)
                .HasMaxLength(1000)
                .HasColumnName("LY_DO_HUY");
            entity.Property(e => e.MaGiaoDich)
                .HasMaxLength(50)
                .HasColumnName("MA_GIAO_DICH");
            entity.Property(e => e.MaThanhToanBenThuBa)
                .HasMaxLength(100)
                .HasColumnName("MA_THANH_TOAN_BEN_THU_BA");
            entity.Property(e => e.NgayHoanThanh)
                .HasColumnType("datetime")
                .HasColumnName("NGAY_HOAN_THANH");
            entity.Property(e => e.NgayHuy)
                .HasColumnType("datetime")
                .HasColumnName("NGAY_HUY");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("NGAY_TAO");
            entity.Property(e => e.NgayThanhToan)
                .HasColumnType("datetime")
                .HasColumnName("NGAY_THANH_TOAN");
            entity.Property(e => e.PhiDichVu)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("PHI_DICH_VU");
            entity.Property(e => e.PhuongThucThanhToan)
                .HasMaxLength(50)
                .HasColumnName("PHUONG_THUC_THANH_TOAN");
            entity.Property(e => e.SoDienThoaiNhan)
                .HasMaxLength(15)
                .HasColumnName("SO_DIEN_THOAI_NHAN");
            entity.Property(e => e.SoTien)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("SO_TIEN");
            entity.Property(e => e.TenNguoiNhan)
                .HasMaxLength(200)
                .HasColumnName("TEN_NGUOI_NHAN");
            entity.Property(e => e.ThongTinThanhToan).HasColumnName("THONG_TIN_THANH_TOAN");
            entity.Property(e => e.TongTien)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("TONG_TIEN");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(30)
                .HasDefaultValue("Pending")
                .HasColumnName("TRANG_THAI");

            entity.HasOne(d => d.IdNguoiBanNavigation).WithMany(p => p.GiaoDichIdNguoiBanNavigations)
                .HasForeignKey(d => d.IdNguoiBan)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__GIAO_DICH__ID_NG__6754599E");

            entity.HasOne(d => d.IdNguoiMuaNavigation).WithMany(p => p.GiaoDichIdNguoiMuaNavigations)
                .HasForeignKey(d => d.IdNguoiMua)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__GIAO_DICH__ID_NG__66603565");

            entity.HasOne(d => d.IdSanPhamNavigation).WithMany(p => p.GiaoDiches)
                .HasForeignKey(d => d.IdSanPham)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__GIAO_DICH__ID_SA__68487DD7");
        });

        modelBuilder.Entity<GoiQuangCao>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__GOI_QUAN__3214EC275B020DFD");

            entity.ToTable("GOI_QUANG_CAO");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Gia)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("GIA");
            entity.Property(e => e.HeSoBoost)
                .HasDefaultValue(10.0)
                .HasColumnName("HE_SO_BOOST");
            entity.Property(e => e.MoTa)
                .HasMaxLength(1000)
                .HasColumnName("MO_TA");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("NGAY_TAO");
            entity.Property(e => e.SoNgay).HasColumnName("SO_NGAY");
            entity.Property(e => e.TenGoi)
                .HasMaxLength(100)
                .HasColumnName("TEN_GOI");
        });

        modelBuilder.Entity<HinhAnhSanPham>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__HINH_ANH__3214EC275B8F888C");

            entity.ToTable("HINH_ANH_SAN_PHAM");

            entity.HasIndex(e => e.IdSanPham, "IX_ID_SAN_PHAM");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.IdSanPham).HasColumnName("ID_SAN_PHAM");
            entity.Property(e => e.LaAnhDaiDien)
                .HasDefaultValue(false)
                .HasColumnName("LA_ANH_DAI_DIEN");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("NGAY_TAO");
            entity.Property(e => e.ThuTu)
                .HasDefaultValue(0)
                .HasColumnName("THU_TU");
            entity.Property(e => e.UrlAnh)
                .HasMaxLength(500)
                .HasColumnName("URL_ANH");
            entity.Property(e => e.UrlThumbnail)
                .HasMaxLength(500)
                .HasColumnName("URL_THUMBNAIL");

            entity.HasOne(d => d.IdSanPhamNavigation).WithMany(p => p.HinhAnhSanPhams)
                .HasForeignKey(d => d.IdSanPham)
                .HasConstraintName("FK__HINH_ANH___ID_SA__5CD6CB2B");
        });

        modelBuilder.Entity<HoSoNguoiDung>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__HO_SO_NG__3214EC27CBF7B1C0");

            entity.ToTable("HO_SO_NGUOI_DUNG");

            entity.HasIndex(e => e.IdNguoiDung, "IX_ID_NGUOI_DUNG");

            entity.HasIndex(e => e.IdNguoiDung, "UQ__HO_SO_NG__866064F067B20D0E").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.AnhDaiDien)
                .HasMaxLength(500)
                .HasColumnName("ANH_DAI_DIEN");
            entity.Property(e => e.DiaChi)
                .HasMaxLength(500)
                .HasColumnName("DIA_CHI");
            entity.Property(e => e.DiemUyTin)
                .HasDefaultValue(30.0)
                .HasColumnName("DIEM_UY_TIN");
            entity.Property(e => e.GioiTinh)
                .HasMaxLength(20)
                .HasColumnName("GIOI_TINH");
            entity.Property(e => e.HoVaTen)
                .HasMaxLength(200)
                .HasColumnName("HO_VA_TEN");
            entity.Property(e => e.IdNguoiDung).HasColumnName("ID_NGUOI_DUNG");
            entity.Property(e => e.NgaySinh).HasColumnName("NGAY_SINH");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("NGAY_TAO");
            entity.Property(e => e.QuanHuyen)
                .HasMaxLength(100)
                .HasColumnName("QUAN_HUYEN");
            entity.Property(e => e.SoSanPhamDaBan)
                .HasDefaultValue(0)
                .HasColumnName("SO_SAN_PHAM_DA_BAN");
            entity.Property(e => e.SoSanPhamDaMua)
                .HasDefaultValue(0)
                .HasColumnName("SO_SAN_PHAM_DA_MUA");
            entity.Property(e => e.TinhThanh)
                .HasMaxLength(100)
                .HasColumnName("TINH_THANH");

            entity.HasOne(d => d.IdNguoiDungNavigation).WithOne(p => p.HoSoNguoiDung)
                .HasForeignKey<HoSoNguoiDung>(d => d.IdNguoiDung)
                .HasConstraintName("FK__HO_SO_NGU__ID_NG__44FF419A");
        });

        modelBuilder.Entity<LichSuTimKiem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__LICH_SU___3214EC271A7E2334");

            entity.ToTable("LICH_SU_TIM_KIEM");

            entity.HasIndex(e => e.IdNguoiDung, "IX_ID_NGUOI_DUNG");

            entity.HasIndex(e => e.NgayTim, "IX_NGAY_TIM");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.IdNguoiDung).HasColumnName("ID_NGUOI_DUNG");
            entity.Property(e => e.KetQuaTimThay)
                .HasDefaultValue(0)
                .HasColumnName("KET_QUA_TIM_THAY");
            entity.Property(e => e.NgayTim)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("NGAY_TIM");
            entity.Property(e => e.TuKhoa)
                .HasMaxLength(200)
                .HasColumnName("TU_KHOA");

            entity.HasOne(d => d.IdNguoiDungNavigation).WithMany(p => p.LichSuTimKiems)
                .HasForeignKey(d => d.IdNguoiDung)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__LICH_SU_T__ID_NG__22751F6C");
        });

        modelBuilder.Entity<NguoiDung>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__NGUOI_DU__3214EC2779DDD775");

            entity.ToTable("NGUOI_DUNG");

            entity.HasIndex(e => e.Email, "IX_EMAIL");

            entity.HasIndex(e => e.TrangThai, "IX_TRANG_THAI");

            entity.HasIndex(e => e.Email, "UQ__NGUOI_DU__161CF724DBD50BF3").IsUnique();

            entity.HasIndex(e => e.TenDangNhap, "UQ__NGUOI_DU__7C8CF1DF99400013").IsUnique();

            entity.HasIndex(e => e.SoDienThoai, "UQ__NGUOI_DU__C724375ED3EEDEDF").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Email)
                .HasMaxLength(200)
                .HasColumnName("EMAIL");
            entity.Property(e => e.MatKhauHash)
                .HasMaxLength(255)
                .HasColumnName("MAT_KHAU_HASH");
            entity.Property(e => e.NgayCapNhat)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("NGAY_CAP_NHAT");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("NGAY_TAO");
            entity.Property(e => e.SoDienThoai)
                .HasMaxLength(15)
                .HasColumnName("SO_DIEN_THOAI");
            entity.Property(e => e.TenDangNhap)
                .HasMaxLength(100)
                .HasColumnName("TEN_DANG_NHAP");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(20)
                .HasDefaultValue("Pending")
                .HasColumnName("TRANG_THAI");
            entity.Property(e => e.XacThucEmail)
                .HasDefaultValue(false)
                .HasColumnName("XAC_THUC_EMAIL");
        });

        modelBuilder.Entity<QuanTriVien>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__QUAN_TRI__3214EC27A3415F61");

            entity.ToTable("QUAN_TRI_VIEN");

            entity.HasIndex(e => e.IdNguoiDung, "IX_ID_NGUOI_DUNG");

            entity.HasIndex(e => e.IdNguoiDung, "UQ__QUAN_TRI__866064F08A50CC7D").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.IdNguoiDung).HasColumnName("ID_NGUOI_DUNG");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("NGAY_TAO");
            entity.Property(e => e.QuyenHan).HasColumnName("QUYEN_HAN");
            entity.Property(e => e.VaiTro)
                .HasMaxLength(50)
                .HasColumnName("VAI_TRO");

            entity.HasOne(d => d.IdNguoiDungNavigation).WithOne(p => p.QuanTriVien)
                .HasForeignKey<QuanTriVien>(d => d.IdNguoiDung)
                .HasConstraintName("FK__QUAN_TRI___ID_NG__49C3F6B7");
        });

        modelBuilder.Entity<QuangCao>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__QUANG_CA__3214EC27555A087B");

            entity.ToTable("QUANG_CAO");

            entity.HasIndex(e => e.NgayKetThuc, "IX_NGAY_KET_THUC");

            entity.HasIndex(e => e.TrangThai, "IX_TRANG_THAI");

            entity.HasIndex(e => e.IdSanPham, "UQ__QUANG_CA__B83A023EE5A201F7").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.IdGoiQuangCao).HasColumnName("ID_GOI_QUANG_CAO");
            entity.Property(e => e.IdNguoiDung).HasColumnName("ID_NGUOI_DUNG");
            entity.Property(e => e.IdSanPham).HasColumnName("ID_SAN_PHAM");
            entity.Property(e => e.LuotClick)
                .HasDefaultValue(0)
                .HasColumnName("LUOT_CLICK");
            entity.Property(e => e.LuotHienThi)
                .HasDefaultValue(0)
                .HasColumnName("LUOT_HIEN_THI");
            entity.Property(e => e.NgayBatDau)
                .HasColumnType("datetime")
                .HasColumnName("NGAY_BAT_DAU");
            entity.Property(e => e.NgayKetThuc)
                .HasColumnType("datetime")
                .HasColumnName("NGAY_KET_THUC");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("NGAY_TAO");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(30)
                .HasDefaultValue("Active")
                .HasColumnName("TRANG_THAI");

            entity.HasOne(d => d.IdGoiQuangCaoNavigation).WithMany(p => p.QuangCaos)
                .HasForeignKey(d => d.IdGoiQuangCao)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__QUANG_CAO__ID_GO__2FCF1A8A");

            entity.HasOne(d => d.IdNguoiDungNavigation).WithMany(p => p.QuangCaos)
                .HasForeignKey(d => d.IdNguoiDung)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__QUANG_CAO__ID_NG__2EDAF651");

            entity.HasOne(d => d.IdSanPhamNavigation).WithOne(p => p.QuangCao)
                .HasForeignKey<QuangCao>(d => d.IdSanPham)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__QUANG_CAO__ID_SA__2DE6D218");
        });

        modelBuilder.Entity<SanPham>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__SAN_PHAM__3214EC27A9F3BB73");

            entity.ToTable("SAN_PHAM");

            entity.HasIndex(e => e.Gia, "IX_GIA");

            entity.HasIndex(e => e.IdDanhMuc, "IX_ID_DANH_MUC");

            entity.HasIndex(e => e.IdNguoiDung, "IX_ID_NGUOI_DUNG");

            entity.HasIndex(e => e.NgayTao, "IX_NGAY_TAO");

            entity.HasIndex(e => e.TrangThai, "IX_TRANG_THAI");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.DaBan)
                .HasDefaultValue(false)
                .HasColumnName("DA_BAN");
            entity.Property(e => e.Gia)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("GIA");
            entity.Property(e => e.IdDanhMuc).HasColumnName("ID_DANH_MUC");
            entity.Property(e => e.IdNguoiDung).HasColumnName("ID_NGUOI_DUNG");
            entity.Property(e => e.MoTa).HasColumnName("MO_TA");
            entity.Property(e => e.NgayHetHan)
                .HasColumnType("datetime")
                .HasColumnName("NGAY_HET_HAN");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("NGAY_TAO");
            entity.Property(e => e.QuanHuyen)
                .HasMaxLength(100)
                .HasColumnName("QUAN_HUYEN");
            entity.Property(e => e.SoLuotXem)
                .HasDefaultValue(0)
                .HasColumnName("SO_LUOT_XEM");
            entity.Property(e => e.TieuDe)
                .HasMaxLength(300)
                .HasColumnName("TIEU_DE");
            entity.Property(e => e.TinhThanh)
                .HasMaxLength(100)
                .HasColumnName("TINH_THANH");
            entity.Property(e => e.TinhTrang)
                .HasMaxLength(50)
                .HasColumnName("TINH_TRANG");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(30)
                .HasDefaultValue("Pending")
                .HasColumnName("TRANG_THAI");

            entity.HasOne(d => d.IdDanhMucNavigation).WithMany(p => p.SanPhams)
                .HasForeignKey(d => d.IdDanhMuc)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__SAN_PHAM__ID_DAN__571DF1D5");

            entity.HasOne(d => d.IdNguoiDungNavigation).WithMany(p => p.SanPhams)
                .HasForeignKey(d => d.IdNguoiDung)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__SAN_PHAM__ID_NGU__5629CD9C");
        });

        modelBuilder.Entity<TheoDoi>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__THEO_DOI__3214EC27CFFFA074");

            entity.ToTable("THEO_DOI");

            entity.HasIndex(e => e.IdNguoiDuocTheoDoi, "IX_ID_NGUOI_DUOC_THEO_DOI");

            entity.HasIndex(e => e.IdNguoiTheoDoi, "IX_ID_NGUOI_THEO_DOI");

            entity.HasIndex(e => new { e.IdNguoiTheoDoi, e.IdNguoiDuocTheoDoi }, "UQ__THEO_DOI__0717E3CC8D91FB38").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.IdNguoiDuocTheoDoi).HasColumnName("ID_NGUOI_DUOC_THEO_DOI");
            entity.Property(e => e.IdNguoiTheoDoi).HasColumnName("ID_NGUOI_THEO_DOI");
            entity.Property(e => e.NgayTheoDoi)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("NGAY_THEO_DOI");

            entity.HasOne(d => d.IdNguoiDuocTheoDoiNavigation).WithMany(p => p.TheoDoiIdNguoiDuocTheoDoiNavigations)
                .HasForeignKey(d => d.IdNguoiDuocTheoDoi)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__THEO_DOI__ID_NGU__0E6E26BF");

            entity.HasOne(d => d.IdNguoiTheoDoiNavigation).WithMany(p => p.TheoDoiIdNguoiTheoDoiNavigations)
                .HasForeignKey(d => d.IdNguoiTheoDoi)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__THEO_DOI__ID_NGU__0D7A0286");
        });

        modelBuilder.Entity<ThongBao>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__THONG_BA__3214EC27774D62E2");

            entity.ToTable("THONG_BAO");

            entity.HasIndex(e => e.DaDoc, "IX_DA_DOC");

            entity.HasIndex(e => e.IdNguoiDung, "IX_ID_NGUOI_DUNG");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.DaDoc)
                .HasDefaultValue(false)
                .HasColumnName("DA_DOC");
            entity.Property(e => e.IdNguoiDung).HasColumnName("ID_NGUOI_DUNG");
            entity.Property(e => e.LienKet)
                .HasMaxLength(500)
                .HasColumnName("LIEN_KET");
            entity.Property(e => e.LoaiThongBao)
                .HasMaxLength(50)
                .HasColumnName("LOAI_THONG_BAO");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("NGAY_TAO");
            entity.Property(e => e.NoiDung)
                .HasMaxLength(1000)
                .HasColumnName("NOI_DUNG");
            entity.Property(e => e.TieuDe)
                .HasMaxLength(300)
                .HasColumnName("TIEU_DE");

            entity.HasOne(d => d.IdNguoiDungNavigation).WithMany(p => p.ThongBaos)
                .HasForeignKey(d => d.IdNguoiDung)
                .HasConstraintName("FK__THONG_BAO__ID_NG__1332DBDC");
        });

        modelBuilder.Entity<ThuocTinhSanPham>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__THUOC_TI__3214EC2727F790AE");

            entity.ToTable("THUOC_TINH_SAN_PHAM");

            entity.HasIndex(e => e.IdSanPham, "IX_ID_SAN_PHAM");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.GiaTri)
                .HasMaxLength(500)
                .HasColumnName("GIA_TRI");
            entity.Property(e => e.IdSanPham).HasColumnName("ID_SAN_PHAM");
            entity.Property(e => e.TenThuocTinh)
                .HasMaxLength(100)
                .HasColumnName("TEN_THUOC_TINH");

            entity.HasOne(d => d.IdSanPhamNavigation).WithMany(p => p.ThuocTinhSanPhams)
                .HasForeignKey(d => d.IdSanPham)
                .HasConstraintName("FK__THUOC_TIN__ID_SA__5FB337D6");
        });

        modelBuilder.Entity<TinNhan>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TIN_NHAN__3214EC273E950FED");

            entity.ToTable("TIN_NHAN");

            entity.HasIndex(e => e.IdCuocTroChuyen, "IX_ID_CUOC_TRO_CHUYEN");

            entity.HasIndex(e => e.NgayGui, "IX_NGAY_GUI");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.DaDoc)
                .HasDefaultValue(false)
                .HasColumnName("DA_DOC");
            entity.Property(e => e.IdCuocTroChuyen).HasColumnName("ID_CUOC_TRO_CHUYEN");
            entity.Property(e => e.IdNguoiGui).HasColumnName("ID_NGUOI_GUI");
            entity.Property(e => e.LoaiTinNhan)
                .HasMaxLength(20)
                .HasDefaultValue("text")
                .HasColumnName("LOAI_TIN_NHAN");
            entity.Property(e => e.NgayGui)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("NGAY_GUI");
            entity.Property(e => e.NoiDung)
                .HasMaxLength(2000)
                .HasColumnName("NOI_DUNG");

            entity.HasOne(d => d.IdCuocTroChuyenNavigation).WithMany(p => p.TinNhans)
                .HasForeignKey(d => d.IdCuocTroChuyen)
                .HasConstraintName("FK__TIN_NHAN__ID_CUO__7B5B524B");

            entity.HasOne(d => d.IdNguoiGuiNavigation).WithMany(p => p.TinNhans)
                .HasForeignKey(d => d.IdNguoiGui)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TIN_NHAN__ID_NGU__7C4F7684");
        });

        modelBuilder.Entity<TuKhoaTimKiem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TU_KHOA___3214EC27D200E90B");

            entity.ToTable("TU_KHOA_TIM_KIEM");

            entity.HasIndex(e => e.SoLanTim, "IX_SO_LAN_TIM").IsDescending();

            entity.HasIndex(e => e.TuKhoa, "UQ__TU_KHOA___EBBA9DB1F718A4A3").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.NgayCapNhat)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("NGAY_CAP_NHAT");
            entity.Property(e => e.SoLanTim)
                .HasDefaultValue(1)
                .HasColumnName("SO_LAN_TIM");
            entity.Property(e => e.TuKhoa)
                .HasMaxLength(200)
                .HasColumnName("TU_KHOA");
        });

        modelBuilder.Entity<VanChuyen>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__VAN_CHUY__3214EC27A32494A0");

            entity.ToTable("VAN_CHUYEN");

            entity.HasIndex(e => e.IdGiaoDich, "IX_ID_GIAO_DICH");

            entity.HasIndex(e => e.MaVanDon, "IX_MA_VAN_DON");

            entity.HasIndex(e => e.MaVanDon, "UQ__VAN_CHUY__712708EA56C084CC").IsUnique();

            entity.HasIndex(e => e.IdGiaoDich, "UQ__VAN_CHUY__86209C3BF4188084").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.AnhXacNhanGiao)
                .HasMaxLength(500)
                .HasColumnName("ANH_XAC_NHAN_GIAO");
            entity.Property(e => e.DiaChiNguoiNhan)
                .HasMaxLength(500)
                .HasColumnName("DIA_CHI_NGUOI_NHAN");
            entity.Property(e => e.DonViVanChuyen)
                .HasMaxLength(100)
                .HasColumnName("DON_VI_VAN_CHUYEN");
            entity.Property(e => e.IdGiaoDich).HasColumnName("ID_GIAO_DICH");
            entity.Property(e => e.IdSanPham).HasColumnName("ID_SAN_PHAM");
            entity.Property(e => e.MaVanDon)
                .HasMaxLength(50)
                .HasColumnName("MA_VAN_DON");
            entity.Property(e => e.MoTaTrangThai)
                .HasMaxLength(500)
                .HasColumnName("MO_TA_TRANG_THAI");
            entity.Property(e => e.NgayDuKienGiao)
                .HasColumnType("datetime")
                .HasColumnName("NGAY_DU_KIEN_GIAO");
            entity.Property(e => e.NgayGiaoThanhCong)
                .HasColumnType("datetime")
                .HasColumnName("NGAY_GIAO_THANH_CONG");
            entity.Property(e => e.NgayGuiHang)
                .HasColumnType("datetime")
                .HasColumnName("NGAY_GUI_HANG");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("NGAY_TAO");
            entity.Property(e => e.PhiVanChuyen)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("PHI_VAN_CHUYEN");
            entity.Property(e => e.SdtNguoiNhan)
                .HasMaxLength(15)
                .HasColumnName("SDT_NGUOI_NHAN");
            entity.Property(e => e.TenNguoiNhan)
                .HasMaxLength(200)
                .HasColumnName("TEN_NGUOI_NHAN");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(50)
                .HasDefaultValue("Pending")
                .HasColumnName("TRANG_THAI");
            entity.Property(e => e.ViTriHienTai)
                .HasMaxLength(200)
                .HasColumnName("VI_TRI_HIEN_TAI");

            entity.HasOne(d => d.IdGiaoDichNavigation).WithOne(p => p.VanChuyen)
                .HasForeignKey<VanChuyen>(d => d.IdGiaoDich)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__VAN_CHUYE__ID_GI__6EF57B66");

            entity.HasOne(d => d.IdSanPhamNavigation).WithMany(p => p.VanChuyens)
                .HasForeignKey(d => d.IdSanPham)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__VAN_CHUYE__ID_SA__6FE99F9F");
        });

        modelBuilder.Entity<YeuThich>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__YEU_THIC__3214EC27386FA22B");

            entity.ToTable("YEU_THICH");

            entity.HasIndex(e => e.IdNguoiDung, "IX_ID_NGUOI_DUNG");

            entity.HasIndex(e => e.IdSanPham, "IX_ID_SAN_PHAM");

            entity.HasIndex(e => new { e.IdNguoiDung, e.IdSanPham }, "UQ__YEU_THIC__6DE3C4D3383DAB6D").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.IdNguoiDung).HasColumnName("ID_NGUOI_DUNG");
            entity.Property(e => e.IdSanPham).HasColumnName("ID_SAN_PHAM");
            entity.Property(e => e.NgayThem)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("NGAY_THEM");

            entity.HasOne(d => d.IdNguoiDungNavigation).WithMany(p => p.YeuThiches)
                .HasForeignKey(d => d.IdNguoiDung)
                .HasConstraintName("FK__YEU_THICH__ID_NG__07C12930");

            entity.HasOne(d => d.IdSanPhamNavigation).WithMany(p => p.YeuThiches)
                .HasForeignKey(d => d.IdSanPham)
                .HasConstraintName("FK__YEU_THICH__ID_SA__08B54D69");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
