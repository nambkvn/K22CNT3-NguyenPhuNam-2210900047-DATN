USE master;
GO
IF EXISTS (SELECT * FROM sys.databases WHERE name = 'WebsiteMuaBanDoCu')
BEGIN
    ALTER DATABASE WebsiteMuaBanDoCu SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE WebsiteMuaBanDoCu;
END
BACKUP DATABASE WebsiteMuaBanDoCu 
TO DISK = 'C:\Users\Nam\OneDrive\Desktop\Backup ĐATN\WebsiteMuaBanDoCu_Backup.bak'
WITH FORMAT;
GO
GO
CREATE DATABASE WebsiteMuaBanDoCu;
GO
USE WebsiteMuaBanDoCu;
GO
-- =============================================
-- BẢNG 1: NGUOI_DUNG
-- =============================================
CREATE TABLE NGUOI_DUNG (
    ID BIGINT PRIMARY KEY IDENTITY(1,1),
    TEN_DANG_NHAP NVARCHAR(100) UNIQUE NOT NULL,
    EMAIL NVARCHAR(200) UNIQUE NOT NULL,
    SO_DIEN_THOAI NVARCHAR(15) UNIQUE NOT NULL,
    MAT_KHAU_HASH NVARCHAR(255) NOT NULL,
    TRANG_THAI NVARCHAR(20) DEFAULT 'Pending',
    XAC_THUC_EMAIL BIT DEFAULT 0,
    NGAY_TAO DATETIME DEFAULT GETDATE(),
    NGAY_CAP_NHAT DATETIME DEFAULT GETDATE(),
    INDEX IX_EMAIL (EMAIL),
    INDEX IX_TRANG_THAI (TRANG_THAI)
);
GO
-- =============================================
-- BẢNG 2: HO_SO_NGUOI_DUNG
-- =============================================
CREATE TABLE HO_SO_NGUOI_DUNG (
    ID BIGINT PRIMARY KEY IDENTITY(1,1),
    ID_NGUOI_DUNG BIGINT UNIQUE NOT NULL,
    HO_VA_TEN NVARCHAR(200),
    NGAY_SINH DATE,
    GIOI_TINH NVARCHAR(20),
    DIA_CHI NVARCHAR(500),
    TINH_THANH NVARCHAR(100),
    QUAN_HUYEN NVARCHAR(100),
    ANH_DAI_DIEN NVARCHAR(500),
    DIEM_UY_TIN FLOAT DEFAULT 3.0,
    SO_SAN_PHAM_DA_BAN INT DEFAULT 0,
    SO_SAN_PHAM_DA_MUA INT DEFAULT 0,
    NGAY_TAO DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (ID_NGUOI_DUNG) REFERENCES NGUOI_DUNG(ID) ON DELETE CASCADE,
    INDEX IX_ID_NGUOI_DUNG (ID_NGUOI_DUNG)
);
GO
-- =============================================
-- BẢNG 3: QUAN_TRI_VIEN
-- =============================================
CREATE TABLE QUAN_TRI_VIEN (
    ID BIGINT PRIMARY KEY IDENTITY(1,1),
    ID_NGUOI_DUNG BIGINT UNIQUE NOT NULL,
    VAI_TRO NVARCHAR(50) NOT NULL,
    QUYEN_HAN NVARCHAR(MAX),
    NGAY_TAO DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (ID_NGUOI_DUNG) REFERENCES NGUOI_DUNG(ID) ON DELETE CASCADE,
    INDEX IX_ID_NGUOI_DUNG (ID_NGUOI_DUNG)
);
GO
-- =============================================
-- BẢNG 4: DANH_MUC
-- =============================================
CREATE TABLE DANH_MUC (
    ID BIGINT PRIMARY KEY IDENTITY(1,1),
    TEN_DANH_MUC NVARCHAR(200) NOT NULL,
    SLUG NVARCHAR(200) UNIQUE NOT NULL,
    ID_CHA BIGINT,
    ICON NVARCHAR(100),
    THU_TU INT DEFAULT 0,
    NGAY_TAO DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (ID_CHA) REFERENCES DANH_MUC(ID),
    INDEX IX_SLUG (SLUG),
    INDEX IX_ID_CHA (ID_CHA)
);
GO
-- =============================================
-- BẢNG 5: SAN_PHAM
-- =============================================
CREATE TABLE SAN_PHAM (
    ID BIGINT PRIMARY KEY IDENTITY(1,1),
    ID_NGUOI_DUNG BIGINT NOT NULL,
    ID_DANH_MUC BIGINT NOT NULL,
    TIEU_DE NVARCHAR(300) NOT NULL,
    MO_TA NVARCHAR(MAX),
    GIA DECIMAL(18,2) NOT NULL,
    TINH_TRANG NVARCHAR(50) NOT NULL,
    TINH_THANH NVARCHAR(100),
    QUAN_HUYEN NVARCHAR(100),
    TRANG_THAI NVARCHAR(30) DEFAULT 'Pending',
    SO_LUOT_XEM INT DEFAULT 0,
    DA_BAN BIT DEFAULT 0,
    NGAY_TAO DATETIME DEFAULT GETDATE(),
    NGAY_HET_HAN DATETIME,
    FOREIGN KEY (ID_NGUOI_DUNG) REFERENCES NGUOI_DUNG(ID),
    FOREIGN KEY (ID_DANH_MUC) REFERENCES DANH_MUC(ID),
    INDEX IX_ID_NGUOI_DUNG (ID_NGUOI_DUNG),
    INDEX IX_ID_DANH_MUC (ID_DANH_MUC),
    INDEX IX_TRANG_THAI (TRANG_THAI),
    INDEX IX_GIA (GIA),
    INDEX IX_NGAY_TAO (NGAY_TAO)
);
GO
-- =============================================
-- BẢNG 6: HINH_ANH_SAN_PHAM
-- =============================================
CREATE TABLE HINH_ANH_SAN_PHAM (
    ID BIGINT PRIMARY KEY IDENTITY(1,1),
    ID_SAN_PHAM BIGINT NOT NULL,
    URL_ANH NVARCHAR(500) NOT NULL,
    URL_THUMBNAIL NVARCHAR(500),
    THU_TU INT DEFAULT 0,
    LA_ANH_DAI_DIEN BIT DEFAULT 0,
    NGAY_TAO DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (ID_SAN_PHAM) REFERENCES SAN_PHAM(ID) ON DELETE CASCADE,
    INDEX IX_ID_SAN_PHAM (ID_SAN_PHAM)
);
GO
-- =============================================
-- BẢNG 7: THUOC_TINH_SAN_PHAM
-- =============================================
CREATE TABLE THUOC_TINH_SAN_PHAM (
    ID BIGINT PRIMARY KEY IDENTITY(1,1),
    ID_SAN_PHAM BIGINT NOT NULL,
    TEN_THUOC_TINH NVARCHAR(100) NOT NULL,
    GIA_TRI NVARCHAR(500) NOT NULL,
    FOREIGN KEY (ID_SAN_PHAM) REFERENCES SAN_PHAM(ID) ON DELETE CASCADE,
    INDEX IX_ID_SAN_PHAM (ID_SAN_PHAM)
);
GO
-- =============================================
-- BẢNG 8: GIAO_DICH
-- =============================================
CREATE TABLE GIAO_DICH (
    ID BIGINT PRIMARY KEY IDENTITY(1,1),
    ID_NGUOI_MUA BIGINT NOT NULL,
    ID_NGUOI_BAN BIGINT NOT NULL,
    ID_SAN_PHAM BIGINT NOT NULL,
    MA_GIAO_DICH NVARCHAR(50) UNIQUE NOT NULL,
    SO_TIEN DECIMAL(18,2) NOT NULL,
    PHI_DICH_VU DECIMAL(18,2) DEFAULT 0,
    TONG_TIEN DECIMAL(18,2) NOT NULL,
    PHUONG_THUC_THANH_TOAN NVARCHAR(50) NOT NULL,
    TRANG_THAI NVARCHAR(30) DEFAULT 'Pending',
    DIA_CHI_GIAO_HANG NVARCHAR(500),
    SO_DIEN_THOAI_NHAN NVARCHAR(15),
    TEN_NGUOI_NHAN NVARCHAR(200),
    MA_THANH_TOAN_BEN_THU_BA NVARCHAR(100),
    THONG_TIN_THANH_TOAN NVARCHAR(MAX),
    NGAY_TAO DATETIME DEFAULT GETDATE(),
    NGAY_THANH_TOAN DATETIME,
    NGAY_HOAN_THANH DATETIME,
    NGAY_HUY DATETIME,
    GHI_CHU NVARCHAR(1000),
    LY_DO_HUY NVARCHAR(1000),
    FOREIGN KEY (ID_NGUOI_MUA) REFERENCES NGUOI_DUNG(ID),
    FOREIGN KEY (ID_NGUOI_BAN) REFERENCES NGUOI_DUNG(ID),
    FOREIGN KEY (ID_SAN_PHAM) REFERENCES SAN_PHAM(ID),
    INDEX IX_MA_GIAO_DICH (MA_GIAO_DICH),
    INDEX IX_ID_NGUOI_MUA (ID_NGUOI_MUA),
    INDEX IX_ID_NGUOI_BAN (ID_NGUOI_BAN),
    INDEX IX_TRANG_THAI (TRANG_THAI)
);
GO
-- =============================================
-- BẢNG 9: VAN_CHUYEN
-- =============================================
CREATE TABLE VAN_CHUYEN (
    ID BIGINT PRIMARY KEY IDENTITY(1,1),
    ID_GIAO_DICH BIGINT UNIQUE NOT NULL,
    ID_SAN_PHAM BIGINT NOT NULL,
    MA_VAN_DON NVARCHAR(50) UNIQUE,
    DON_VI_VAN_CHUYEN NVARCHAR(100),
    TRANG_THAI NVARCHAR(50) DEFAULT 'Pending',
    TEN_NGUOI_NHAN NVARCHAR(200),
    SDT_NGUOI_NHAN NVARCHAR(15),
    DIA_CHI_NGUOI_NHAN NVARCHAR(500),
    PHI_VAN_CHUYEN DECIMAL(18,2),
    NGAY_GUI_HANG DATETIME,
    NGAY_DU_KIEN_GIAO DATETIME,
    NGAY_GIAO_THANH_CONG DATETIME,
    VI_TRI_HIEN_TAI NVARCHAR(200),
    MO_TA_TRANG_THAI NVARCHAR(500),
    ANH_XAC_NHAN_GIAO NVARCHAR(500),
    NGAY_TAO DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (ID_GIAO_DICH) REFERENCES GIAO_DICH(ID),
    FOREIGN KEY (ID_SAN_PHAM) REFERENCES SAN_PHAM(ID),
    INDEX IX_ID_GIAO_DICH (ID_GIAO_DICH),
    INDEX IX_MA_VAN_DON (MA_VAN_DON)
);
GO
-- =============================================
-- BẢNG 10: CUOC_TRO_CHUYEN
-- =============================================
CREATE TABLE CUOC_TRO_CHUYEN (
    ID BIGINT PRIMARY KEY IDENTITY(1,1),
    ID_NGUOI_MUA BIGINT NOT NULL,
    ID_NGUOI_BAN BIGINT NOT NULL,
    ID_SAN_PHAM BIGINT NOT NULL,
    TIN_NHAN_CUOI NVARCHAR(1000),
    THOI_GIAN_CUOI DATETIME,
    NGAY_TAO DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (ID_NGUOI_MUA) REFERENCES NGUOI_DUNG(ID),
    FOREIGN KEY (ID_NGUOI_BAN) REFERENCES NGUOI_DUNG(ID),
    FOREIGN KEY (ID_SAN_PHAM) REFERENCES SAN_PHAM(ID),
    INDEX IX_ID_NGUOI_MUA (ID_NGUOI_MUA),
    INDEX IX_ID_NGUOI_BAN (ID_NGUOI_BAN)
);
GO
-- =============================================
-- BẢNG 11: TIN_NHAN
-- =============================================
CREATE TABLE TIN_NHAN (
    ID BIGINT PRIMARY KEY IDENTITY(1,1),
    ID_CUOC_TRO_CHUYEN BIGINT NOT NULL,
    ID_NGUOI_GUI BIGINT NOT NULL,
    NOI_DUNG NVARCHAR(2000) NOT NULL,
    LOAI_TIN_NHAN NVARCHAR(20) DEFAULT 'text',
    DA_DOC BIT DEFAULT 0,
    NGAY_GUI DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (ID_CUOC_TRO_CHUYEN) REFERENCES CUOC_TRO_CHUYEN(ID) ON DELETE CASCADE,
    FOREIGN KEY (ID_NGUOI_GUI) REFERENCES NGUOI_DUNG(ID),
    INDEX IX_ID_CUOC_TRO_CHUYEN (ID_CUOC_TRO_CHUYEN),
    INDEX IX_NGAY_GUI (NGAY_GUI)
);
GO
-- =============================================
-- BẢNG 12: DANH_GIA
-- =============================================
CREATE TABLE DANH_GIA (
    ID BIGINT PRIMARY KEY IDENTITY(1,1),
    ID_GIAO_DICH BIGINT NOT NULL,
    ID_NGUOI_DANH_GIA BIGINT NOT NULL,
    ID_NGUOI_DUOC_DANH_GIA BIGINT NOT NULL,
    SO_SAO INT CHECK (SO_SAO >= 1 AND SO_SAO <= 5),
    NHAN_XET NVARCHAR(2000),
    NGAY_TAO DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (ID_GIAO_DICH) REFERENCES GIAO_DICH(ID),
    FOREIGN KEY (ID_NGUOI_DANH_GIA) REFERENCES NGUOI_DUNG(ID),
    FOREIGN KEY (ID_NGUOI_DUOC_DANH_GIA) REFERENCES NGUOI_DUNG(ID),
    INDEX IX_ID_NGUOI_DUOC_DANH_GIA (ID_NGUOI_DUOC_DANH_GIA)
);
GO
-- =============================================
-- BẢNG 13: YEU_THICH
-- =============================================
CREATE TABLE YEU_THICH (
    ID BIGINT PRIMARY KEY IDENTITY(1,1),
    ID_NGUOI_DUNG BIGINT NOT NULL,
    ID_SAN_PHAM BIGINT NOT NULL,
    NGAY_THEM DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (ID_NGUOI_DUNG) REFERENCES NGUOI_DUNG(ID) ON DELETE CASCADE,
    FOREIGN KEY (ID_SAN_PHAM) REFERENCES SAN_PHAM(ID) ON DELETE CASCADE,
    INDEX IX_ID_NGUOI_DUNG (ID_NGUOI_DUNG),
    INDEX IX_ID_SAN_PHAM (ID_SAN_PHAM),
    UNIQUE (ID_NGUOI_DUNG, ID_SAN_PHAM)
);
GO
-- =============================================
-- BẢNG 14: THEO_DOI
-- =============================================
CREATE TABLE THEO_DOI (
    ID BIGINT PRIMARY KEY IDENTITY(1,1),
    ID_NGUOI_THEO_DOI BIGINT NOT NULL,
    ID_NGUOI_DUOC_THEO_DOI BIGINT NOT NULL,
    NGAY_THEO_DOI DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (ID_NGUOI_THEO_DOI) REFERENCES NGUOI_DUNG(ID),
    FOREIGN KEY (ID_NGUOI_DUOC_THEO_DOI) REFERENCES NGUOI_DUNG(ID),
    INDEX IX_ID_NGUOI_THEO_DOI (ID_NGUOI_THEO_DOI),
    INDEX IX_ID_NGUOI_DUOC_THEO_DOI (ID_NGUOI_DUOC_THEO_DOI),
    UNIQUE (ID_NGUOI_THEO_DOI, ID_NGUOI_DUOC_THEO_DOI)
);
GO
-- =============================================
-- BẢNG 15: THONG_BAO
-- =============================================
CREATE TABLE THONG_BAO (
    ID BIGINT PRIMARY KEY IDENTITY(1,1),
    ID_NGUOI_DUNG BIGINT NOT NULL,
    LOAI_THONG_BAO NVARCHAR(50) NOT NULL,
    TIEU_DE NVARCHAR(300) NOT NULL,
    NOI_DUNG NVARCHAR(1000) NOT NULL,
    LIEN_KET NVARCHAR(500),
    DA_DOC BIT DEFAULT 0,
    NGAY_TAO DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (ID_NGUOI_DUNG) REFERENCES NGUOI_DUNG(ID) ON DELETE CASCADE,
    INDEX IX_ID_NGUOI_DUNG (ID_NGUOI_DUNG),
    INDEX IX_DA_DOC (DA_DOC)
);
GO
-- =============================================
-- BẢNG 16: BAO_CAO
-- =============================================
CREATE TABLE BAO_CAO (
    ID BIGINT PRIMARY KEY IDENTITY(1,1),
    ID_NGUOI_BAO_CAO BIGINT NOT NULL,
    ID_SAN_PHAM BIGINT NOT NULL,
    LY_DO NVARCHAR(100) NOT NULL,
    MO_TA NVARCHAR(2000),
    TRANG_THAI NVARCHAR(30) DEFAULT 'Pending',
    PHAN_HOI_ADMIN NVARCHAR(2000),
    NGAY_TAO DATETIME DEFAULT GETDATE(),
    NGAY_XU_LY DATETIME,
    FOREIGN KEY (ID_NGUOI_BAO_CAO) REFERENCES NGUOI_DUNG(ID),
    FOREIGN KEY (ID_SAN_PHAM) REFERENCES SAN_PHAM(ID),
    INDEX IX_TRANG_THAI (TRANG_THAI)
);
GO
-- =============================================
-- BẢNG 17: TU_KHOA_TIM_KIEM
-- =============================================
CREATE TABLE TU_KHOA_TIM_KIEM (
    ID BIGINT PRIMARY KEY IDENTITY(1,1),
    TU_KHOA NVARCHAR(200) UNIQUE NOT NULL,
    SO_LAN_TIM INT DEFAULT 1,
    NGAY_CAP_NHAT DATETIME DEFAULT GETDATE(),
    INDEX IX_SO_LAN_TIM (SO_LAN_TIM DESC)
);
GO
-- =============================================
-- BẢNG 18: LICH_SU_TIM_KIEM
-- =============================================
CREATE TABLE LICH_SU_TIM_KIEM (
    ID BIGINT PRIMARY KEY IDENTITY(1,1),
    ID_NGUOI_DUNG BIGINT,
    TU_KHOA NVARCHAR(200) NOT NULL,
    KET_QUA_TIM_THAY INT DEFAULT 0,
    NGAY_TIM DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (ID_NGUOI_DUNG) REFERENCES NGUOI_DUNG(ID) ON DELETE CASCADE,
    INDEX IX_ID_NGUOI_DUNG (ID_NGUOI_DUNG),
    INDEX IX_NGAY_TIM (NGAY_TIM)
);
GO
-- =============================================
-- BẢNG 19: GOI_QUANG_CAO
-- =============================================
CREATE TABLE GOI_QUANG_CAO (
    ID BIGINT PRIMARY KEY IDENTITY(1,1),
    TEN_GOI NVARCHAR(100) NOT NULL,
    MO_TA NVARCHAR(1000),
    GIA DECIMAL(18,2) NOT NULL,
    SO_NGAY INT NOT NULL,
    HE_SO_BOOST FLOAT DEFAULT 1.0,
    NGAY_TAO DATETIME DEFAULT GETDATE()
);
GO
-- =============================================
-- BẢNG 20: QUANG_CAO
-- =============================================
CREATE TABLE QUANG_CAO (
    ID BIGINT PRIMARY KEY IDENTITY(1,1),
    ID_SAN_PHAM BIGINT UNIQUE NOT NULL,
    ID_NGUOI_DUNG BIGINT NOT NULL,
    ID_GOI_QUANG_CAO BIGINT NOT NULL,
    NGAY_BAT_DAU DATETIME NOT NULL,
    NGAY_KET_THUC DATETIME NOT NULL,
    LUOT_HIEN_THI INT DEFAULT 0,
    LUOT_CLICK INT DEFAULT 0,
    TRANG_THAI NVARCHAR(30) DEFAULT 'Active',
    NGAY_TAO DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (ID_SAN_PHAM) REFERENCES SAN_PHAM(ID),
    FOREIGN KEY (ID_NGUOI_DUNG) REFERENCES NGUOI_DUNG(ID),
    FOREIGN KEY (ID_GOI_QUANG_CAO) REFERENCES GOI_QUANG_CAO(ID),
    INDEX IX_TRANG_THAI (TRANG_THAI),
    INDEX IX_NGAY_KET_THUC (NGAY_KET_THUC)
);
GO
-- =============================================
-- INSERT DỮ LIỆU MẪU
-- =============================================

-- NGUOI_DUNG
INSERT INTO NGUOI_DUNG (TEN_DANG_NHAP, EMAIL, SO_DIEN_THOAI, MAT_KHAU_HASH, TRANG_THAI, XAC_THUC_EMAIL)
VALUES 
(N'admin', N'admin@phunam.com', N'0902069171', N'$2a$11$3DvXxOXiYj2bSFeTsSbIWeBjUqIpqTZYotspqN8H2N/dh8NEfgLGK', N'Active', 1),
(N'hoangquocminh', N'hoangquocminh@gmail.com', N'0912345678', N'$2a$11$6pGP5SQMrxqSd/zpNojFwOnETkvKevRVAJRgJj7Z7SPWGiyA9MuPa', N'Active', 1),
(N'vuthikimthao', N'vuthikimthao@gmail.com', N'0923456789', N'$2a$11$T9OEed6TIv8.vzgq71ymvuKA.3UYAvvlEkNH97UthrsZjqoq1Un2u', N'Active', 1),
(N'phamgiaphucbao', N'phamgiaphucbao@gmail.com', N'0934567890', N'$2a$11$VIbbj.PLdy43xYGx9A4ITOak2MEOa/afIi/WWg6Ft3NBXXhvI1v7u', N'Active', 1),
(N'phamthicuc', N'phamthicuc@gmail.com', N'0945678901', N'$2a$11$3Ep8HxHUDKfRVJVq3p/q8.zH1JSIMFVQtRYCUIwaatqoFC9uki2hS', N'Active', 1),
(N'dinhquocdat', N'dinhquocdat@gmail.com', N'0956789012', N'$2a$11$W//7uAie/mgdPbqiSb6hVuoveftQmibL7fgy93q7SKTIB2czpy6j2', N'Pending', 0);
GO
-- HO_SO_NGUOI_DUNG
INSERT INTO HO_SO_NGUOI_DUNG (ID_NGUOI_DUNG, HO_VA_TEN, NGAY_SINH, GIOI_TINH, DIA_CHI, TINH_THANH, QUAN_HUYEN, DIEM_UY_TIN)
VALUES 
(1, N'Quản Trị Viên', '2004-07-26', N'Nam', N'12 Phố Triều Khúc', N'Hà Nội', N'Thanh Xuân', 5.0),
(2, N'Hoàng Quốc Minh', '1995-05-15', N'Nam', N'45 Đường Tây Sơn', N'Hà Nội', N'Đống Đa', 4.5),
(3, N'Vũ Thị Kim Thảo', '1998-08-20', N'Nữ', N'78 Đường Tân Bình', N'TP.HCM', N'Quận 1', 4.2),
(4, N'Phạm Gia Phúc Bảo', '1992-03-10', N'Nam', N'32 Đường Than', N'Đà Nẵng', N'Hải Châu', 3.8),
(5, N'Phạm Thị Cúc', '1997-11-25', N'Nữ', N'65 Đường Lê Duẩn', N'TP.HCM', N'Quận 3', 4.0),
(6, N'Đinh Quốc Đạt', '1993-07-30', N'Nam', N'98 Đường Trung Kính', N'Hà Nội', N'Cầu Giấy', 3.0);
GO

-- QUAN_TRI_VIEN
INSERT INTO QUAN_TRI_VIEN (ID_NGUOI_DUNG, VAI_TRO, QUYEN_HAN)
VALUES 
(1, N'Super Admin', N'{"all": true}');
GO

-- DANH_MUC
INSERT INTO DANH_MUC (TEN_DANH_MUC, SLUG, ID_CHA, ICON, THU_TU)
VALUES 
(N'Điện tử', N'dien-tu', NULL, N'fa-laptop', 1),
(N'Điện thoại', N'dien-thoai', 1, N'fa-mobile', 1),
(N'Laptop', N'laptop', 1, N'fa-laptop', 2),
(N'Thời trang', N'thoi-trang', NULL, N'fa-tshirt', 2),
(N'Quần áo nam', N'quan-ao-nam', 4, N'fa-male', 1),
(N'Quần áo nữ', N'quan-ao-nu', 4, N'fa-female', 2),
(N'Đồ gia dụng', N'do-gia-dung', NULL, N'fa-home', 3),
(N'Nội thất', N'noi-that', 7, N'fa-couch', 1),
(N'Xe cộ', N'xe-co', NULL, N'fa-motorcycle', 4),
(N'Xe máy', N'xe-may', 9, N'fa-motorcycle', 1);
GO

-- SAN_PHAM
INSERT INTO SAN_PHAM (ID_NGUOI_DUNG, ID_DANH_MUC, TIEU_DE, MO_TA, GIA, TINH_TRANG, TINH_THANH, QUAN_HUYEN, TRANG_THAI, NGAY_HET_HAN)
VALUES 
(2, 2, N'iPhone 13 Pro Max 256GB', N'iPhone 13 Pro Max màu xanh, 256GB, máy đẹp 98%, pin 95%, fullbox chính hãng VN/A', 18500000, N'Như mới', N'Hà Nội', N'Đống Đa', N'Active', DATEADD(DAY, 30, GETDATE())),
(2, 2, N'Samsung Galaxy S22 Ultra', N'S22 Ultra 512GB màu đen, máy đẹp, không trầy xước, còn bảo hành 6 tháng', 22000000, N'Như mới', N'Hà Nội', N'Đống Đa', N'Active', DATEADD(DAY, 30, GETDATE())),
(3, 3, N'Macbook Pro M1 2020', N'Macbook Pro 13 inch M1, RAM 16GB, SSD 512GB, máy đẹp như mới', 25000000, N'Như mới', N'TP.HCM', N'Quận 1', N'Active', DATEADD(DAY, 30, GETDATE())),
(3, 3, N'Dell XPS 15 9520', N'Dell XPS 15, i7-12700H, RTX 3050Ti, 16GB RAM, 1TB SSD, màn OLED 4K', 35000000, N'Đã sử dụng', N'TP.HCM', N'Quận 1', N'Active', DATEADD(DAY, 30, GETDATE())),
(4, 5, N'Áo khoác nam The North Face', N'Áo khoác chống nước The North Face size L, màu đen, mới 95%', 2500000, N'Như mới', N'Đà Nẵng', N'Hải Châu', N'Active', DATEADD(DAY, 30, GETDATE())),
(4, 5, N'Quần Jean Levi''s 511', N'Quần Jean Levi''s 511 size 32, màu xanh đen, ít mặc', 800000, N'Đã sử dụng', N'Đà Nẵng', N'Hải Châu', N'Active', DATEADD(DAY, 30, GETDATE())),
(5, 8, N'Bàn làm việc gỗ cao su', N'Bàn làm việc 1m2 x 60cm, gỗ cao su tự nhiên, chắc chắn', 1500000, N'Đã sử dụng', N'TP.HCM', N'Quận 3', N'Active', DATEADD(DAY, 30, GETDATE())),
(5, 8, N'Ghế gaming DXRacer', N'Ghế gaming DXRacer series Racing, còn mới 90%, thoải mái', 3500000, N'Như mới', N'TP.HCM', N'Quận 3', N'Active', DATEADD(DAY, 30, GETDATE())),
(2, 10, N'SH 150i 2020', N'SH 150i ABS màu đen, biển HN, đi 15000km, máy zin chưa động đến', 72000000, N'Đã sử dụng', N'Hà Nội', N'Đống Đa', N'Active', DATEADD(DAY, 30, GETDATE())),
(4, 10, N'Wave RSX Fi 2021', N'Wave RSX Fi màu đỏ đen, biển ĐN, đi 8000km, máy êm ru', 25000000, N'Đã sử dụng', N'Đà Nẵng', N'Hải Châu', N'Pending', DATEADD(DAY, 30, GETDATE()));
GO

-- HINH_ANH_SAN_PHAM
INSERT INTO HINH_ANH_SAN_PHAM (ID_SAN_PHAM, URL_ANH, URL_THUMBNAIL, THU_TU, LA_ANH_DAI_DIEN)
VALUES 
(1, N'C:\Đồ án tốt nghiệp\images\products\iphone13-1.jpg', N'C:\Đồ án tốt nghiệp\images\products\iphone13-1-thumb.jpg', 1, 1),
(1, N'C:\Đồ án tốt nghiệp\images\products\iphone13-2.jpg', N'C:\Đồ án tốt nghiệp\images\products\iphone13-2-thumb.jpg', 2, 0),
(1, N'C:\Đồ án tốt nghiệp\images\products\iphone13-3.jpg', N'C:\Đồ án tốt nghiệp\images\products\iphone13-3-thumb.jpg', 3, 0),
(2, N'C:\Đồ án tốt nghiệp\images\products\s22ultra-1.jpg', N'C:\Đồ án tốt nghiệp\images\products\s22ultra-1-thumb.jpg', 1, 1),
(2, N'C:\Đồ án tốt nghiệp\images\products\s22ultra-2.jpg', N'C:\Đồ án tốt nghiệp\images\products\s22ultra-2-thumb.jpg', 2, 0),
(3, N'C:\Đồ án tốt nghiệp\images\products\macbook-1.jpg', N'C:\Đồ án tốt nghiệp\images\products\macbook-1-thumb.jpg', 1, 1),
(3, N'C:\Đồ án tốt nghiệp\images\products\macbook-2.jpg', N'C:\Đồ án tốt nghiệp\images\products\macbook-2-thumb.jpg', 2, 0),
(4, N'C:\Đồ án tốt nghiệp\images\products\dell-1.jpg', N'C:\Đồ án tốt nghiệp\images\products\dell-1-thumb.jpg', 1, 1),
(5, N'C:\Đồ án tốt nghiệp\images\products\aokhoac-1.jpg', N'C:\Đồ án tốt nghiệp\images\products\aokhoac-1-thumb.jpg', 1, 1),
(6, N'C:\Đồ án tốt nghiệp\images\products\jean-1.jpg', N'C:\Đồ án tốt nghiệp\images\products\jean-1-thumb.jpg', 1, 1);
GO

-- THUOC_TINH_SAN_PHAM
INSERT INTO THUOC_TINH_SAN_PHAM (ID_SAN_PHAM, TEN_THUOC_TINH, GIA_TRI)
VALUES 
(1, N'Hãng', N'Apple'),
(1, N'Dung lượng', N'256GB'),
(1, N'Màu sắc', N'Xanh'),
(1, N'Tình trạng pin', N'95%'),
(2, N'Hãng', N'Samsung'),
(2, N'Dung lượng', N'512GB'),
(2, N'Màu sắc', N'Đen'),
(3, N'Hãng', N'Apple'),
(3, N'CPU', N'Apple M1'),
(3, N'RAM', N'16GB'),
(3, N'SSD', N'512GB'),
(4, N'Hãng', N'Dell'),
(4, N'CPU', N'Intel i7-12700H'),
(4, N'RAM', N'16GB'),
(4, N'GPU', N'RTX 3050Ti');
GO

-- GIAO_DICH
INSERT INTO GIAO_DICH (ID_NGUOI_MUA, ID_NGUOI_BAN, ID_SAN_PHAM, MA_GIAO_DICH, SO_TIEN, PHI_DICH_VU, TONG_TIEN, PHUONG_THUC_THANH_TOAN, TRANG_THAI, DIA_CHI_GIAO_HANG, SO_DIEN_THOAI_NHAN, TEN_NGUOI_NHAN, NGAY_THANH_TOAN, NGAY_HOAN_THANH)
VALUES 
(3, 2, 1, N'GD20260123001', 18500000, 370000, 18870000, N'VNPay', N'Completed', N'78 Đường Tân Bình, Quận 1, TP.HCM', N'0923456789', N'Vũ Thị Kim Thảo', DATEADD(DAY, -5, GETDATE()), DATEADD(DAY, -2, GETDATE())),
(4, 3, 3, N'GD20260123002', 25000000, 500000, 25500000, N'Bank Transfer', N'Completed', N'32 Đường Than, Hải Châu, Đà Nẵng', N'0934567890', N'Phạm Gia Phúc Bảo', DATEADD(DAY, -3, GETDATE()), DATEADD(DAY, -1, GETDATE())),
(5, 2, 2, N'GD20260123003', 22000000, 440000, 22440000, N'COD', N'Shipped', N'65 Đường Lê Duẩn, Quận 3, TP.HCM', N'0945678901', N'Phạm Thị Cúc', NULL, NULL);
GO

-- VAN_CHUYEN
INSERT INTO VAN_CHUYEN (ID_GIAO_DICH, ID_SAN_PHAM, MA_VAN_DON, DON_VI_VAN_CHUYEN, TRANG_THAI, TEN_NGUOI_NHAN, SDT_NGUOI_NHAN, DIA_CHI_NGUOI_NHAN, PHI_VAN_CHUYEN, NGAY_GUI_HANG, NGAY_DU_KIEN_GIAO, NGAY_GIAO_THANH_CONG, VI_TRI_HIEN_TAI)
VALUES 
(1, 1, N'GHN987654321', N'Giao Hàng Nhanh', N'Delivered', N'Trần Thị B', N'0923456789', N'78 Đường Tân Bình, Quận 1, TP.HCM', 35000, DATEADD(DAY, -4, GETDATE()), DATEADD(DAY, -2, GETDATE()), DATEADD(DAY, -2, GETDATE()), N'Đã giao'),
(2, 3, N'GHTK123456789', N'Giao Hàng Tiết Kiệm', N'Delivered', N'Lê Văn C', N'0934567890', N'32 Đường Than, Hải Châu, Đà Nẵng', 50000, DATEADD(DAY, -2, GETDATE()), DATEADD(DAY, -1, GETDATE()), DATEADD(DAY, -1, GETDATE()), N'Đã giao'),
(3, 2, N'VTP456789123', N'Viettel Post', N'InTransit', N'Phạm Thị D', N'0945678901', N'65 Đường Lê Duẩn, Quận 3, TP.HCM', 40000, DATEADD(HOUR, -12, GETDATE()), DATEADD(DAY, 1, GETDATE()), NULL, N'Bưu cục Quận 3');
GO

-- CUOC_TRO_CHUYEN
INSERT INTO CUOC_TRO_CHUYEN (ID_NGUOI_MUA, ID_NGUOI_BAN, ID_SAN_PHAM, TIN_NHAN_CUOI, THOI_GIAN_CUOI)
VALUES 
(3, 2, 1, N'Cảm ơn bạn, sản phẩm rất tốt!', DATEADD(DAY, -2, GETDATE())),
(4, 3, 3, N'Máy chạy rất mượt, thanks!', DATEADD(DAY, -1, GETDATE())),
(5, 2, 2, N'Bao giờ giao hàng được bạn?', DATEADD(HOUR, -2, GETDATE())),
(6, 4, 5, N'Áo khoác còn không bạn?', DATEADD(MINUTE, -30, GETDATE()));
GO

-- TIN_NHAN
INSERT INTO TIN_NHAN (ID_CUOC_TRO_CHUYEN, ID_NGUOI_GUI, NOI_DUNG, DA_DOC)
VALUES 
(1, 3, N'Chào bạn, iPhone còn không?', 1),
(1, 2, N'Còn bạn ơi, máy đẹp lắm', 1),
(1, 3, N'Giá có bớt được không?', 1),
(1, 2, N'Giá fix rồi bạn ơi', 1),
(1, 3, N'OK, mình lấy', 1),
(2, 4, N'Macbook đã dùng bao lâu?', 1),
(2, 3, N'Dùng được 1 năm thôi bạn', 1),
(2, 4, N'Có kèm sạc không?', 1),
(2, 3, N'Có đầy đủ sạc + cáp', 1),
(3, 5, N'S22 Ultra có bảo hành không?', 1),
(3, 2, N'Còn 6 tháng bảo hành', 1),
(3, 5, N'Bao giờ giao hàng được bạn?', 0),
(4, 6, N'Áo khoác còn không bạn?', 0);
GO

-- DANH_GIA
INSERT INTO DANH_GIA (ID_GIAO_DICH, ID_NGUOI_DANH_GIA, ID_NGUOI_DUOC_DANH_GIA, SO_SAO, NHAN_XET)
VALUES 
(1, 3, 2, 5, N'Sản phẩm đúng mô tả, người bán nhiệt tình. Rất hài lòng!'),
(1, 2, 3, 5, N'Người mua dễ thương, thanh toán nhanh'),
(2, 4, 3, 5, N'Macbook chất lượng, giao hàng nhanh. Recommend!'),
(2, 3, 4, 5, N'Người mua uy tín, giao dịch dễ dàng');
GO

-- YEU_THICH
INSERT INTO YEU_THICH (ID_NGUOI_DUNG, ID_SAN_PHAM)
VALUES 
(3, 4),
(3, 7),
(4, 1),
(4, 8),
(5, 3),
(5, 9),
(6, 2),
(6, 5);
GO

-- THEO_DOI
INSERT INTO THEO_DOI (ID_NGUOI_THEO_DOI, ID_NGUOI_DUOC_THEO_DOI)
VALUES 
(3, 2),
(4, 2),
(4, 3),
(5, 2),
(5, 3),
(6, 4);
GO

-- THONG_BAO
INSERT INTO THONG_BAO (ID_NGUOI_DUNG, LOAI_THONG_BAO, TIEU_DE, NOI_DUNG, LIEN_KET, DA_DOC)
VALUES 
(2, N'NewMessage', N'Tin nhắn mới từ Phạm Thị D', N'Bạn có tin nhắn mới về sản phẩm Samsung Galaxy S22 Ultra', N'/chat/3', 0),
(2, N'SaleSuccess', N'Sản phẩm đã được bán', N'Sản phẩm iPhone 13 Pro Max của bạn đã được bán thành công', N'/transaction/GD20260123001', 1),
(3, N'ProductShipped', N'Đơn hàng đang giao', N'Đơn hàng iPhone 13 Pro Max đang được giao đến bạn', N'/transaction/GD20260123001', 1),
(4, N'NewFollower', N'Người theo dõi mới', N'Phạm Thị D đã theo dõi bạn', N'/profile/5', 0);
GO

-- BAO_CAO
INSERT INTO BAO_CAO (ID_NGUOI_BAO_CAO, ID_SAN_PHAM, LY_DO, MO_TA, TRANG_THAI)
VALUES 
(6, 10, N'Spam', N'Tin đăng này spam nhiều lần trên hệ thống', N'Pending');
GO

-- TU_KHOA_TIM_KIEM
INSERT INTO TU_KHOA_TIM_KIEM (TU_KHOA, SO_LAN_TIM)
VALUES 
(N'iphone', 245),
(N'macbook', 189),
(N'samsung', 156),
(N'laptop', 234),
(N'xe sh', 123),
(N'áo khoác', 98),
(N'giày thể thao', 167),
(N'đồng hồ', 145),
(N'máy ảnh', 112),
(N'tai nghe', 201);
GO

-- LICH_SU_TIM_KIEM
INSERT INTO LICH_SU_TIM_KIEM (ID_NGUOI_DUNG, TU_KHOA, KET_QUA_TIM_THAY)
VALUES 
(3, N'iphone 13', 15),
(3, N'macbook pro', 8),
(4, N'samsung galaxy', 12),
(4, N'laptop dell', 6),
(5, N'áo khoác nam', 23),
(5, N'giày nike', 18),
(6, N'xe sh 150', 5),
(6, N'wave rsx', 7);
GO

-- GOI_QUANG_CAO
INSERT INTO GOI_QUANG_CAO (TEN_GOI, MO_TA, GIA, SO_NGAY, HE_SO_BOOST)
VALUES 
(N'Gói Basic', N'Đẩy tin lên top trong 3 ngày', 50000, 3, 1.5),
(N'Gói Standard', N'Đẩy tin lên top trong 7 ngày, nổi bật hơn', 100000, 7, 2.0),
(N'Gói Premium', N'Đẩy tin lên top trong 15 ngày, hiển thị trang chủ', 200000, 15, 3.0),
(N'Gói VIP', N'Đẩy tin lên top trong 30 ngày, ưu tiên tối đa', 350000, 30, 5.0);
GO

-- QUANG_CAO
INSERT INTO QUANG_CAO (ID_SAN_PHAM, ID_NGUOI_DUNG, ID_GOI_QUANG_CAO, NGAY_BAT_DAU, NGAY_KET_THUC, LUOT_HIEN_THI, LUOT_CLICK, TRANG_THAI)
VALUES 
(1, 2, 2, DATEADD(DAY, -5, GETDATE()), DATEADD(DAY, 2, GETDATE()), 1250, 89, N'Active'),
(3, 3, 3, DATEADD(DAY, -3, GETDATE()), DATEADD(DAY, 12, GETDATE()), 2340, 156, N'Active'),
(9, 2, 4, GETDATE(), DATEADD(DAY, 30, GETDATE()), 450, 32, N'Active');
GO

-- =============================================
-- SELECT QUERIES - XEM DỮ LIỆU
-- =============================================

-- 1. Xem tất cả người dùng
SELECT * FROM NGUOI_DUNG;
GO

-- 2. Xem hồ sơ người dùng kèm thông tin tài khoản
SELECT 
    nd.ID,
    nd.TEN_DANG_NHAP,
    nd.EMAIL,
    nd.SO_DIEN_THOAI,
    nd.TRANG_THAI,
    hs.HO_VA_TEN,
    hs.TINH_THANH,
    hs.DIEM_UY_TIN,
    hs.SO_SAN_PHAM_DA_BAN,
    hs.SO_SAN_PHAM_DA_MUA
FROM NGUOI_DUNG nd
LEFT JOIN HO_SO_NGUOI_DUNG hs ON nd.ID = hs.ID_NGUOI_DUNG;
GO

-- 3. Xem danh sách sản phẩm kèm người bán và danh mục
SELECT 
    sp.ID,
    sp.TIEU_DE,
    sp.GIA,
    sp.TINH_TRANG,
    sp.TRANG_THAI,
    nd.TEN_DANG_NHAP AS NGUOI_BAN,
    dm.TEN_DANH_MUC,
    sp.NGAY_TAO
FROM SAN_PHAM sp
INNER JOIN NGUOI_DUNG nd ON sp.ID_NGUOI_DUNG = nd.ID
INNER JOIN DANH_MUC dm ON sp.ID_DANH_MUC = dm.ID
ORDER BY sp.NGAY_TAO DESC;
GO

-- 4. Xem sản phẩm kèm hình ảnh
SELECT 
    sp.ID,
    sp.TIEU_DE,
    sp.GIA,
    ha.URL_ANH,
    ha.LA_ANH_DAI_DIEN
FROM SAN_PHAM sp
INNER JOIN HINH_ANH_SAN_PHAM ha ON sp.ID = ha.ID_SAN_PHAM
ORDER BY sp.ID, ha.THU_TU;
GO

-- 5. Xem giao dịch chi tiết
SELECT 
    gd.MA_GIAO_DICH,
    buyer.TEN_DANG_NHAP AS NGUOI_MUA,
    seller.TEN_DANG_NHAP AS NGUOI_BAN,
    sp.TIEU_DE AS SAN_PHAM,
    gd.SO_TIEN,
    gd.PHI_DICH_VU,
    gd.TONG_TIEN,
    gd.PHUONG_THUC_THANH_TOAN,
    gd.TRANG_THAI,
    gd.NGAY_TAO
FROM GIAO_DICH gd
INNER JOIN NGUOI_DUNG buyer ON gd.ID_NGUOI_MUA = buyer.ID
INNER JOIN NGUOI_DUNG seller ON gd.ID_NGUOI_BAN = seller.ID
INNER JOIN SAN_PHAM sp ON gd.ID_SAN_PHAM = sp.ID
ORDER BY gd.NGAY_TAO DESC;
GO

-- 6. Xem vận chuyển kèm thông tin giao dịch
SELECT 
    vc.MA_VAN_DON,
    gd.MA_GIAO_DICH,
    sp.TIEU_DE AS SAN_PHAM,
    vc.DON_VI_VAN_CHUYEN,
    vc.TRANG_THAI,
    vc.VI_TRI_HIEN_TAI,
    vc.NGAY_GUI_HANG,
    vc.NGAY_DU_KIEN_GIAO
FROM VAN_CHUYEN vc
INNER JOIN GIAO_DICH gd ON vc.ID_GIAO_DICH = gd.ID
INNER JOIN SAN_PHAM sp ON vc.ID_SAN_PHAM = sp.ID;
GO

-- 7. Xem cuộc trò chuyện và tin nhắn
SELECT 
    ctc.ID AS CUOC_TRO_CHUYEN_ID,
    buyer.TEN_DANG_NHAP AS NGUOI_MUA,
    seller.TEN_DANG_NHAP AS NGUOI_BAN,
    sp.TIEU_DE AS SAN_PHAM,
    tn.NOI_DUNG,
    sender.TEN_DANG_NHAP AS NGUOI_GUI,
    tn.DA_DOC,
    tn.NGAY_GUI
FROM CUOC_TRO_CHUYEN ctc
INNER JOIN NGUOI_DUNG buyer ON ctc.ID_NGUOI_MUA = buyer.ID
INNER JOIN NGUOI_DUNG seller ON ctc.ID_NGUOI_BAN = seller.ID
INNER JOIN SAN_PHAM sp ON ctc.ID_SAN_PHAM = sp.ID
LEFT JOIN TIN_NHAN tn ON ctc.ID = tn.ID_CUOC_TRO_CHUYEN
LEFT JOIN NGUOI_DUNG sender ON tn.ID_NGUOI_GUI = sender.ID
ORDER BY tn.NGAY_GUI;
GO

-- 8. Xem đánh giá
SELECT 
    dg.ID,
    reviewer.TEN_DANG_NHAP AS NGUOI_DANH_GIA,
    reviewee.TEN_DANG_NHAP AS NGUOI_DUOC_DANH_GIA,
    dg.SO_SAO,
    dg.NHAN_XET,
    gd.MA_GIAO_DICH,
    dg.NGAY_TAO
FROM DANH_GIA dg
INNER JOIN NGUOI_DUNG reviewer ON dg.ID_NGUOI_DANH_GIA = reviewer.ID
INNER JOIN NGUOI_DUNG reviewee ON dg.ID_NGUOI_DUOC_DANH_GIA = reviewee.ID
INNER JOIN GIAO_DICH gd ON dg.ID_GIAO_DICH = gd.ID
ORDER BY dg.NGAY_TAO DESC;
GO

-- 9. Xem sản phẩm yêu thích
SELECT 
    nd.TEN_DANG_NHAP,
    sp.TIEU_DE,
    sp.GIA,
    yth.NGAY_THEM
FROM YEU_THICH yth
INNER JOIN NGUOI_DUNG nd ON yth.ID_NGUOI_DUNG = nd.ID
INNER JOIN SAN_PHAM sp ON yth.ID_SAN_PHAM = sp.ID
ORDER BY yth.NGAY_THEM DESC;
GO

-- 10. Xem người theo dõi
SELECT 
    follower.TEN_DANG_NHAP AS NGUOI_THEO_DOI,
    followee.TEN_DANG_NHAP AS NGUOI_DUOC_THEO_DOI,
    td.NGAY_THEO_DOI
FROM THEO_DOI td
INNER JOIN NGUOI_DUNG follower ON td.ID_NGUOI_THEO_DOI = follower.ID
INNER JOIN NGUOI_DUNG followee ON td.ID_NGUOI_DUOC_THEO_DOI = followee.ID
ORDER BY td.NGAY_THEO_DOI DESC;
GO

-- 11. Xem thông báo
SELECT 
    nd.TEN_DANG_NHAP,
    tb.LOAI_THONG_BAO,
    tb.TIEU_DE,
    tb.NOI_DUNG,
    tb.DA_DOC,
    tb.NGAY_TAO
FROM THONG_BAO tb
INNER JOIN NGUOI_DUNG nd ON tb.ID_NGUOI_DUNG = nd.ID
ORDER BY tb.NGAY_TAO DESC;
GO

-- 12. Xem báo cáo
SELECT 
    nd.TEN_DANG_NHAP AS NGUOI_BAO_CAO,
    sp.TIEU_DE AS SAN_PHAM,
    bc.LY_DO,
    bc.MO_TA,
    bc.TRANG_THAI,
    bc.NGAY_TAO
FROM BAO_CAO bc
INNER JOIN NGUOI_DUNG nd ON bc.ID_NGUOI_BAO_CAO = nd.ID
INNER JOIN SAN_PHAM sp ON bc.ID_SAN_PHAM = sp.ID
ORDER BY bc.NGAY_TAO DESC;
GO

-- 13. Xem từ khóa tìm kiếm phổ biến
SELECT TOP 10
    TU_KHOA,
    SO_LAN_TIM
FROM TU_KHOA_TIM_KIEM
ORDER BY SO_LAN_TIM DESC;
GO

-- 14. Xem lịch sử tìm kiếm của người dùng
SELECT 
    nd.TEN_DANG_NHAP,
    ls.TU_KHOA,
    ls.KET_QUA_TIM_THAY,
    ls.NGAY_TIM
FROM LICH_SU_TIM_KIEM ls
INNER JOIN NGUOI_DUNG nd ON ls.ID_NGUOI_DUNG = nd.ID
ORDER BY ls.NGAY_TIM DESC;
GO

-- 15. Xem gói quảng cáo
SELECT * FROM GOI_QUANG_CAO;
GO

-- 16. Xem quảng cáo đang chạy
SELECT 
    sp.TIEU_DE AS SAN_PHAM,
    nd.TEN_DANG_NHAP AS NGUOI_DUNG,
    goi.TEN_GOI,
    qc.NGAY_BAT_DAU,
    qc.NGAY_KET_THUC,
    qc.LUOT_HIEN_THI,
    qc.LUOT_CLICK,
    qc.TRANG_THAI
FROM QUANG_CAO qc
INNER JOIN SAN_PHAM sp ON qc.ID_SAN_PHAM = sp.ID
INNER JOIN NGUOI_DUNG nd ON qc.ID_NGUOI_DUNG = nd.ID
INNER JOIN GOI_QUANG_CAO goi ON qc.ID_GOI_QUANG_CAO = goi.ID
ORDER BY qc.NGAY_BAT_DAU DESC;
GO

-- 17. Thống kê sản phẩm theo danh mục
SELECT 
    dm.TEN_DANH_MUC,
    COUNT(sp.ID) AS SO_LUONG_SAN_PHAM,
    AVG(sp.GIA) AS GIA_TRUNG_BINH,
    SUM(sp.SO_LUOT_XEM) AS TONG_LUOT_XEM
FROM DANH_MUC dm
LEFT JOIN SAN_PHAM sp ON dm.ID = sp.ID_DANH_MUC
GROUP BY dm.TEN_DANH_MUC
ORDER BY SO_LUONG_SAN_PHAM DESC;
GO

-- 18. Thống kê người bán hàng đầu
SELECT TOP 5
    nd.TEN_DANG_NHAP,
    hs.HO_VA_TEN,
    hs.SO_SAN_PHAM_DA_BAN,
    hs.DIEM_UY_TIN,
    COUNT(sp.ID) AS SO_SAN_PHAM_DANG_BAN
FROM NGUOI_DUNG nd
INNER JOIN HO_SO_NGUOI_DUNG hs ON nd.ID = hs.ID_NGUOI_DUNG
LEFT JOIN SAN_PHAM sp ON nd.ID = sp.ID_NGUOI_DUNG AND sp.TRANG_THAI = 'Active'
GROUP BY nd.TEN_DANG_NHAP, hs.HO_VA_TEN, hs.SO_SAN_PHAM_DA_BAN, hs.DIEM_UY_TIN
ORDER BY hs.SO_SAN_PHAM_DA_BAN DESC, hs.DIEM_UY_TIN DESC;
GO

-- 19. Thống kê doanh thu theo tháng
SELECT 
    YEAR(NGAY_TAO) AS NAM,
    MONTH(NGAY_TAO) AS THANG,
    COUNT(*) AS SO_GIAO_DICH,
    SUM(SO_TIEN) AS TONG_GIA_TRI_SAN_PHAM,
    SUM(PHI_DICH_VU) AS TONG_PHI_DICH_VU,
    SUM(TONG_TIEN) AS TONG_DOANH_THU
FROM GIAO_DICH
WHERE TRANG_THAI = 'Completed'
GROUP BY YEAR(NGAY_TAO), MONTH(NGAY_TAO)
ORDER BY NAM DESC, THANG DESC;
GO

-- 20. Xem tất cả bảng
SELECT * FROM NGUOI_DUNG;
SELECT * FROM HO_SO_NGUOI_DUNG;
SELECT * FROM QUAN_TRI_VIEN;
SELECT * FROM DANH_MUC;
SELECT * FROM SAN_PHAM;
SELECT * FROM HINH_ANH_SAN_PHAM;
SELECT * FROM THUOC_TINH_SAN_PHAM;
SELECT * FROM GIAO_DICH;
SELECT * FROM VAN_CHUYEN;
SELECT * FROM CUOC_TRO_CHUYEN;
SELECT * FROM TIN_NHAN;
SELECT * FROM DANH_GIA;
SELECT * FROM YEU_THICH;
SELECT * FROM THEO_DOI;
SELECT * FROM THONG_BAO;
SELECT * FROM BAO_CAO;
SELECT * FROM TU_KHOA_TIM_KIEM;
SELECT * FROM LICH_SU_TIM_KIEM;
SELECT * FROM GOI_QUANG_CAO;
SELECT * FROM QUANG_CAO;
SELECT TOP 5 
    TEN_DANG_NHAP, 
    EMAIL, 
    MAT_KHAU_HASH,
    LEN(MAT_KHAU_HASH) as Password_Length
FROM NGUOI_DUNG;
SELECT 
    TEN_DANG_NHAP,
    EMAIL,
    LEFT(MAT_KHAU_HASH, 10) AS Hash_Preview,
    LEN(MAT_KHAU_HASH) AS Hash_Length
FROM NGUOI_DUNG;
SELECT 
    TEN_DANG_NHAP,
    EMAIL,
    MAT_KHAU_HASH,
    LEN(MAT_KHAU_HASH) AS Hash_Length,
    LEFT(MAT_KHAU_HASH, 10) AS First_10_Chars
FROM NGUOI_DUNG
WHERE EMAIL = 'admin@phunam.com';
-- Check column definition
SELECT 
    COLUMN_NAME,
    DATA_TYPE,
    CHARACTER_MAXIMUM_LENGTH
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'NGUOI_DUNG' 
  AND COLUMN_NAME = 'MAT_KHAU_HASH';