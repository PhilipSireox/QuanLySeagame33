IF DB_ID('QuanLySeagame33') IS NULL
BEGIN
    CREATE DATABASE QuanLySeagame33
END
GO

USE QuanLySeagame33
GO

IF OBJECT_ID('dbo.HuyChuong', 'U') IS NOT NULL
    DROP TABLE dbo.HuyChuong
GO

IF OBJECT_ID('dbo.NoiDungThiDau', 'U') IS NOT NULL
    DROP TABLE dbo.NoiDungThiDau
GO

IF OBJECT_ID('dbo.VanDongVien', 'U') IS NOT NULL
    DROP TABLE dbo.VanDongVien
GO

CREATE TABLE dbo.VanDongVien
(
    MaVDV nvarchar(10) NOT NULL PRIMARY KEY,
    TenVDV nvarchar(100) NOT NULL,
    GioiTinh bit NOT NULL,
    QuocGia nvarchar(50) NOT NULL
)
GO

CREATE TABLE dbo.NoiDungThiDau
(
    MaNoiDung int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    TenNoiDung nvarchar(100) NOT NULL,
    MonThi nvarchar(50) NULL
)
GO

CREATE TABLE dbo.HuyChuong
(
    MaHuyChuong int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    MaVDV nvarchar(10) NOT NULL,
    MaNoiDung int NOT NULL,
    LoaiHuyChuong nvarchar(20) NULL,
    CONSTRAINT FK_HuyChuong_VanDongVien FOREIGN KEY (MaVDV) REFERENCES dbo.VanDongVien(MaVDV),
    CONSTRAINT FK_HuyChuong_NoiDungThiDau FOREIGN KEY (MaNoiDung) REFERENCES dbo.NoiDungThiDau(MaNoiDung),
    CONSTRAINT UQ_HuyChuong_VDV_NoiDung UNIQUE (MaVDV, MaNoiDung)
)
GO

INSERT INTO dbo.VanDongVien (MaVDV, TenVDV, GioiTinh, QuocGia)
VALUES
    (N'HTMT001', N'Huỳnh Thị Mỹ Tiên', 0, N'Việt Nam'),
    (N'VDV002', N'Nguyễn Huy Hoàng', 1, N'Việt Nam'),
    (N'VDV003', N'Somchai Jaidee', 1, N'Thái Lan')
GO

INSERT INTO dbo.NoiDungThiDau (TenNoiDung, MonThi)
VALUES
    (N'Bơi tự do 100m nữ', N'Bơi'),
    (N'Chạy 100 mét nam', NULL),
    (N'1500m tự do nam', N'Bơi')
GO

INSERT INTO dbo.HuyChuong (MaVDV, MaNoiDung, LoaiHuyChuong)
VALUES
    (N'HTMT001', 1, N'Vàng'),
    (N'VDV002', 3, N'Vàng'),
    (N'VDV003', 3, N'Bạc')
GO

BEGIN
    SELECT * FROM dbo.VanDongVien
    SELECT * FROM dbo.NoiDungThiDau
    SELECT * FROM dbo.HuyChuong
END
GO
