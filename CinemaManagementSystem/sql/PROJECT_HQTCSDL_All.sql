CREATE DATABASE PROJECT_HQTCSDL
GO
USE PROJECT_HQTCSDL
GO

-- Bang tai khoan nguoi dung
CREATE TABLE TaiKhoan (
    TaiKhoanID INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(50) NOT NULL,
    LoaiNguoiDung NVARCHAR(20) NOT NULL CHECK (LoaiNguoiDung IN (N'QuanLy', N'NhanVien')),
    NgayTao DATETIME DEFAULT GETDATE()
)
GO
INSERT INTO TaiKhoan (Username, Password, LoaiNguoiDung)
VALUES (N'quanly007', N'123456', N'QuanLy');

-- Bang phong chieu
CREATE TABLE Phong (
    PhongID INT PRIMARY KEY IDENTITY(1,1),
    TenPhong NVARCHAR(50) NOT NULL UNIQUE,
    SoGhe INT NOT NULL,
    CONSTRAINT CHK_SoGhe CHECK (SoGhe >= 30 AND SoGhe <= 1000)
)
GO

-- Lich su phong
CREATE TABLE LichSuPhong (
    LichSuID INT PRIMARY KEY IDENTITY(1,1),
    PhongID INT,
    TenPhong NVARCHAR(50),
    SoGhe INT,
    ThaoTac NVARCHAR(20),
    NgayThaoTac DATETIME DEFAULT GETDATE(),
    NguoiThaoTac NVARCHAR(100)
)
GO

-- Bang phim
CREATE TABLE Phim (
    PhimID INT PRIMARY KEY IDENTITY(1,1),
    TenPhim NVARCHAR(100) NOT NULL UNIQUE,
    TheLoai NVARCHAR(50) NOT NULL,
    DaoDien NVARCHAR(50) NOT NULL,
    ThoiLuong INT NOT NULL,
    MoTa NVARCHAR(255),
    AnhPhim VARBINARY(MAX),
	CONSTRAINT CHK_TheLoai CHECK (LTRIM(RTRIM(TheLoai)) <> ''),
    CONSTRAINT CHK_DaoDien CHECK (LTRIM(RTRIM(DaoDien)) <> ''),
    CONSTRAINT CHK_ThoiLuong CHECK (ThoiLuong >= 30)
)
GO

-- Lich su phim
CREATE TABLE LichSuPhim (
    LichSuID INT PRIMARY KEY IDENTITY(1,1),
    PhimID INT,
    TenPhim NVARCHAR(100),
    TheLoai NVARCHAR(50),
    DaoDien NVARCHAR(50),
    ThoiLuong INT,
    MoTa NVARCHAR(255),
    ThaoTac NVARCHAR(20),
    NgayThaoTac DATETIME DEFAULT GETDATE(),
    NguoiThaoTac NVARCHAR(100)
)
GO

-- Bang suat chieu
CREATE TABLE SuatChieu (
    SuatChieuID INT PRIMARY KEY IDENTITY(1,1),
    PhimID INT NOT NULL,
    PhongID INT NOT NULL,
    ThoiGianBatDau DATETIME NOT NULL,
    ThoiGianKetThuc DATETIME NOT NULL,
    GiaVe DECIMAL(18,2) NOT NULL DEFAULT 50000,
    SoGheConLai INT NOT NULL,
    CONSTRAINT FK_SuatChieu_Phim FOREIGN KEY (PhimID) REFERENCES Phim(PhimID) ON DELETE CASCADE,
    CONSTRAINT FK_SuatChieu_Phong FOREIGN KEY (PhongID) REFERENCES Phong(PhongID) ON DELETE CASCADE,
    CONSTRAINT CHK_GiaVe CHECK (GiaVe > 0 AND GiaVe <= 1000000),
    CONSTRAINT CHK_SoGheConLai CHECK (SoGheConLai >= 0),
    CONSTRAINT CHK_ThoiGianBatDau CHECK (ThoiGianBatDau >= DATEADD(MINUTE, -10, GETDATE())),
    CONSTRAINT CHK_ThoiGianKetThuc CHECK (ThoiGianKetThuc > ThoiGianBatDau)
)
GO

-- Lich su suat chieu
CREATE TABLE LichSuSuatChieu (
    LichSuID INT PRIMARY KEY IDENTITY(1,1),
    SuatChieuID INT,
    PhimID INT,
    PhongID INT,
    ThoiGianBatDau DATETIME,
    ThoiGianKetThuc DATETIME,
    GiaVe DECIMAL(18,2),
    SoGheConLai INT,
    ThaoTac NVARCHAR(20),
    NgayThaoTac DATETIME DEFAULT GETDATE(),
    NguoiThaoTac NVARCHAR(100)
)
GO

-- Lich su ve
CREATE TABLE LichSuVe (
    LichSuID INT PRIMARY KEY IDENTITY(1,1),
    VeID INT,
    SuatChieuID INT,
    GiaVe02 DECIMAL(18,2),
    NgayMua DATETIME,
    TenKhachHang NVARCHAR(100),
    SoDienThoai NVARCHAR(15),
    ThaoTac NVARCHAR(20),
    NgayThaoTac DATETIME DEFAULT GETDATE(),
    NguoiThaoTac NVARCHAR(100)
)
GO

-- Bang ve
CREATE TABLE Ve (
    VeID INT PRIMARY KEY IDENTITY(1,1),
    SuatChieuID INT NOT NULL,
    GiaVe02 DECIMAL(18,2) NOT NULL,
    NgayMua DATETIME NOT NULL DEFAULT GETDATE(),
    TenKhachHang NVARCHAR(100) NOT NULL,
    SoDienThoai NVARCHAR(11) NOT NULL,
    CONSTRAINT FK_Ve_SuatChieu FOREIGN KEY (SuatChieuID) REFERENCES SuatChieu(SuatChieuID) ON DELETE CASCADE,
    CONSTRAINT CHK_GiaVe02 CHECK (GiaVe02 > 0 AND GiaVe02 <= 1000000),
    CONSTRAINT CHK_TenKhachHang CHECK (LTRIM(RTRIM(TenKhachHang)) <> ''),
    CONSTRAINT CHK_SoDienThoai CHECK (LEN(SoDienThoai) BETWEEN 10 AND 11 AND SoDienThoai NOT LIKE '%[^0-9]%')
)
GO

-- Proc: them phong
CREATE PROCEDURE ThemPhong
    @TenPhong NVARCHAR(50),
    @SoGhe INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF EXISTS (SELECT 1 FROM Phong WHERE TenPhong = @TenPhong)
        BEGIN RAISERROR (N'Tên phòng đã tồn tại!', 16, 1); ROLLBACK TRANSACTION; RETURN; END
        IF @SoGhe < 30 OR @SoGhe > 1000
        BEGIN RAISERROR (N'Số ghế phải từ 30 - 1000 ghế!', 16, 1); ROLLBACK TRANSACTION; RETURN; END
        INSERT INTO Phong (TenPhong, SoGhe) VALUES (@TenPhong, @SoGhe);
        SELECT N'Thêm phòng thành công!' AS ThongBao;
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION; DECLARE @ErrorMessage NVARCHAR(4000)=ERROR_MESSAGE(); RAISERROR (@ErrorMessage,16,1);
    END CATCH
END
GO

-- Proc: xoa phong
CREATE PROCEDURE XoaPhong
    @PhongID INT,
    @Result INT OUTPUT,
    @Message NVARCHAR(255) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET @Result=0; SET @Message='';
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM Phong WHERE PhongID=@PhongID)
        BEGIN SET @Result=1; SET @Message=N'Phòng không tồn tại.'; RAISERROR(@Message,16,1); END
        ELSE IF EXISTS (
            SELECT 1 FROM SuatChieu sc INNER JOIN Ve v ON sc.SuatChieuID=v.SuatChieuID WHERE sc.PhongID=@PhongID)
        BEGIN SET @Result=2; SET @Message=N'Không thể xóa phòng vì có suất chiếu liên quan đã có vé.'; RAISERROR(@Message,16,1); END
        ELSE
        BEGIN
            DECLARE @CoSuatChieu BIT=0; IF EXISTS (SELECT 1 FROM SuatChieu WHERE PhongID=@PhongID) SET @CoSuatChieu=1;
            DELETE FROM Phong WHERE PhongID=@PhongID;
            IF @CoSuatChieu=1 SET @Message=N'Xóa phòng và các suất chiếu liên quan thành công.' ELSE SET @Message=N'Xóa phòng thành công.';
            SET @Result=0;
        END
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT>0 ROLLBACK TRANSACTION; IF @Result=0 BEGIN SET @Result=ERROR_NUMBER(); SET @Message=ERROR_MESSAGE(); END
    END CATCH
END
GO

-- Proc: sua phong
CREATE PROCEDURE SuaPhong
    @PhongID INT,
    @TenPhongMoi NVARCHAR(50) = NULL,
    @SoGheMoi INT = NULL,
    @Result INT OUTPUT,
    @Message NVARCHAR(255) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Result = 0;
    SET @Message = '';

    BEGIN TRY
        BEGIN TRANSACTION;

        -- Kiểm tra phòng có tồn tại không
        IF NOT EXISTS (SELECT 1 FROM Phong WHERE PhongID = @PhongID)
        BEGIN
            SET @Result = 1;
            SET @Message = N'Phòng không tồn tại.';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Kiểm tra suất chiếu và vé
        DECLARE @CoSuatChieu BIT = 0, @CoVe BIT = 0;
        IF EXISTS (SELECT 1 FROM SuatChieu WHERE PhongID = @PhongID)
        BEGIN
            SET @CoSuatChieu = 1;
            IF EXISTS (SELECT 1 
                      FROM SuatChieu sc 
                      INNER JOIN Ve v ON sc.SuatChieuID = v.SuatChieuID 
                      WHERE sc.PhongID = @PhongID)
            BEGIN
                SET @CoVe = 1;
            END
        END

        -- Trường hợp có suất chiếu và vé
        IF @CoSuatChieu = 1 AND @CoVe = 1
        BEGIN
            SET @Result = 4;
            SET @Message = N'Không thể sửa vì đã có suất chiếu và vé.';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Kiểm tra số ghế mới
        IF @SoGheMoi IS NOT NULL
        BEGIN
            IF @SoGheMoi < 10 OR @SoGheMoi > 500
            BEGIN
                SET @Result = 3;
                SET @Message = N'Số ghế phải trong [10..500].';
                RAISERROR(@Message, 16, 1);
                ROLLBACK TRANSACTION;
                RETURN;
            END
        END

        -- Lấy thông tin phòng hiện tại
        DECLARE @TenPhongHienTai NVARCHAR(50), @SoGheHienTai INT;
        SELECT @TenPhongHienTai = TenPhong, @SoGheHienTai = SoGhe 
        FROM Phong 
        WHERE PhongID = @PhongID;

        -- Kiểm tra có thay đổi gì không
        IF (@TenPhongMoi IS NULL OR @TenPhongMoi = @TenPhongHienTai)
           AND (@SoGheMoi IS NULL OR @SoGheMoi = @SoGheHienTai)
        BEGIN
            SET @Result = 0;
            SET @Message = N'Không có thay đổi.';
            COMMIT TRANSACTION;
            RETURN;
        END

        -- Cập nhật thông tin phòng
        UPDATE Phong
        SET TenPhong = ISNULL(@TenPhongMoi, TenPhong),
            SoGhe = ISNULL(@SoGheMoi, SoGhe)
        WHERE PhongID = @PhongID;

        -- Cập nhật số ghế còn lại cho suất chiếu (nếu có)
        IF @SoGheMoi IS NOT NULL AND @CoSuatChieu = 1
        BEGIN
            UPDATE SuatChieu
            SET SoGheConLai = @SoGheMoi
            WHERE PhongID = @PhongID;
        END

        SET @Result = 0;
        SET @Message = N'Sửa phòng thành công.';
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        SET @Result = ERROR_NUMBER();
        SET @Message = ERROR_MESSAGE();
        ROLLBACK TRANSACTION;
    END CATCH
END
GO

-- Proc: them phim
CREATE PROCEDURE ThemPhim
    @TenPhim NVARCHAR(100),
    @TheLoai NVARCHAR(50),
    @DaoDien NVARCHAR(50),
    @ThoiLuong INT,
    @MoTa NVARCHAR(255) = NULL,
    @AnhPhim VARBINARY(MAX) = NULL,
    @Result INT OUTPUT,
    @Message NVARCHAR(255) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Result = 0;
    SET @Message = '';

    BEGIN TRY
        BEGIN TRANSACTION;

        -- Kiểm tra tên phim không được để trống
        IF @TenPhim IS NULL OR LTRIM(RTRIM(@TenPhim)) = ''
        BEGIN
            SET @Result = 1;
            SET @Message = N'Tên phim không được để trống.';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Kiểm tra thể loại không được để trống
        IF @TheLoai IS NULL OR LTRIM(RTRIM(@TheLoai)) = ''
        BEGIN
            SET @Result = 2;
            SET @Message = N'Thể loại không được để trống.';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Kiểm tra đạo diễn không được để trống
        IF @DaoDien IS NULL OR LTRIM(RTRIM(@DaoDien)) = ''
        BEGIN
            SET @Result = 3;
            SET @Message = N'Đạo diễn không được để trống.';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Kiểm tra thời lượng tối thiểu
        IF @ThoiLuong < 30
        BEGIN
            SET @Result = 4;
            SET @Message = N'Thời lượng phải >= 30.';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Kiểm tra tên phim có trùng không
        IF EXISTS (SELECT 1 FROM Phim WHERE TenPhim = @TenPhim)
        BEGIN
            SET @Result = 5;
            SET @Message = N'Tên phim đã tồn tại.';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Thêm phim mới vào bảng Phim
        INSERT INTO Phim (TenPhim, TheLoai, DaoDien, ThoiLuong, MoTa, AnhPhim)
        VALUES (@TenPhim, @TheLoai, @DaoDien, @ThoiLuong, @MoTa, @AnhPhim);

        -- Trả về kết quả thành công
        SET @Result = 0;
        SET @Message = N'Thêm phim thành công.';
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        -- Xử lý lỗi và rollback giao dịch nếu cần
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        IF @Result = 0
        BEGIN
            SET @Result = ERROR_NUMBER();
            SET @Message = ERROR_MESSAGE();
        END
    END CATCH
END
GO

-- Proc: xoa phim
CREATE PROCEDURE XoaPhim
    @PhimID INT,
    @Result INT OUTPUT,
    @Message NVARCHAR(255) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Result = 0;
    SET @Message = '';

    BEGIN TRY
        BEGIN TRANSACTION;

        -- Kiểm tra phim có tồn tại không
        IF NOT EXISTS (SELECT 1 FROM Phim WHERE PhimID = @PhimID)
        BEGIN
            SET @Result = 1;
            SET @Message = N'Phim không tồn tại.';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Kiểm tra có vé bán ra không
        IF EXISTS (SELECT 1 
                  FROM SuatChieu sc 
                  INNER JOIN Ve v ON sc.SuatChieuID = v.SuatChieuID 
                  WHERE sc.PhimID = @PhimID)
        BEGIN
            SET @Result = 2;
            SET @Message = N'Không thể xóa phim vì đã có vé bán ra.';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Xóa phim và các suất chiếu liên quan (nếu có)
        DELETE FROM SuatChieu WHERE PhimID = @PhimID;
        DELETE FROM Phim WHERE PhimID = @PhimID;

        SET @Result = 0;
        SET @Message = N'Xóa phim và các suất chiếu liên quan thành công (nếu có).';
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        IF @Result = 0
        BEGIN
            SET @Result = ERROR_NUMBER();
            SET @Message = ERROR_MESSAGE();
        END
    END CATCH
END
GO

-- Proc: sua phim
CREATE PROCEDURE SuaPhim
    @PhimID INT,
    @TenPhimMoi NVARCHAR(100) = NULL,
    @TheLoaiMoi NVARCHAR(50) = NULL,
    @DaoDienMoi NVARCHAR(50) = NULL,
    @ThoiLuongMoi INT = NULL,
    @MoTaMoi NVARCHAR(255) = NULL,
    @AnhPhimMoi VARBINARY(MAX) = NULL,
    @Result INT OUTPUT,
    @Message NVARCHAR(255) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Result = 0;
    SET @Message = '';

    BEGIN TRY
        BEGIN TRANSACTION;

        -- Kiểm tra phim có tồn tại không
        IF NOT EXISTS (SELECT 1 FROM Phim WHERE PhimID = @PhimID)
        BEGIN
            SET @Result = 1;
            SET @Message = N'Phim không tồn tại.';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Kiểm tra suất chiếu và vé
        DECLARE @CoSuatChieu BIT = 0, @CoVe BIT = 0;
        IF EXISTS (SELECT 1 FROM SuatChieu WHERE PhimID = @PhimID)
        BEGIN
            SET @CoSuatChieu = 1;
            IF EXISTS (SELECT 1 
                      FROM SuatChieu sc 
                      INNER JOIN Ve v ON sc.SuatChieuID = v.SuatChieuID 
                      WHERE sc.PhimID = @PhimID)
                SET @CoVe = 1;
        END

        -- Trường hợp có suất chiếu và vé
        IF @CoSuatChieu = 1 AND @CoVe = 1
        BEGIN
            SET @Result = 7;
            SET @Message = N'Không thể sửa phim vì đã có suất chiếu và vé.';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Kiểm tra xung đột lịch chiếu nếu có thời lượng mới
        IF @CoSuatChieu = 1 AND @ThoiLuongMoi IS NOT NULL
        BEGIN
            IF EXISTS (
                SELECT 1
                FROM SuatChieu sc1
                INNER JOIN SuatChieu sc2 ON sc1.PhongID = sc2.PhongID 
                    AND sc1.SuatChieuID <> sc2.SuatChieuID
                WHERE sc1.PhimID = @PhimID
                    AND sc2.ThoiGianBatDau <= DATEADD(MINUTE, @ThoiLuongMoi, sc1.ThoiGianBatDau)
                    AND sc1.ThoiGianBatDau <= sc2.ThoiGianKetThuc
            )
            BEGIN
                SET @Result = 8;
                SET @Message = N'Thời lượng mới gây xung đột lịch chiếu.';
                RAISERROR(@Message, 16, 1);
                ROLLBACK TRANSACTION;
                RETURN;
            END
        END

        -- Kiểm tra tên phim mới không được rỗng
        IF @TenPhimMoi IS NOT NULL AND LTRIM(RTRIM(@TenPhimMoi)) = ''
        BEGIN
            SET @Result = 2;
            SET @Message = N'Tên phim mới không được trống.';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Kiểm tra tên phim mới có trùng không
        IF @TenPhimMoi IS NOT NULL AND EXISTS (SELECT 1 FROM Phim WHERE TenPhim = @TenPhimMoi AND PhimID <> @PhimID)
        BEGIN
            SET @Result = 3;
            SET @Message = N'Tên phim mới đã tồn tại.';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Kiểm tra thể loại mới không được rỗng
        IF @TheLoaiMoi IS NOT NULL AND LTRIM(RTRIM(@TheLoaiMoi)) = ''
        BEGIN
            SET @Result = 4;
            SET @Message = N'Thể loại mới không được trống.';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Kiểm tra đạo diễn mới không được rỗng
        IF @DaoDienMoi IS NOT NULL AND LTRIM(RTRIM(@DaoDienMoi)) = ''
        BEGIN
            SET @Result = 5;
            SET @Message = N'Đạo diễn mới không được trống.';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Kiểm tra thời lượng mới tối thiểu
        IF @ThoiLuongMoi IS NOT NULL AND @ThoiLuongMoi < 30
        BEGIN
            SET @Result = 6;
            SET @Message = N'Thời lượng mới phải >= 30.';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Cập nhật thời gian kết thúc suất chiếu nếu có thời lượng mới
        IF @CoSuatChieu = 1 AND @ThoiLuongMoi IS NOT NULL
        BEGIN
            UPDATE SuatChieu
            SET ThoiGianKetThuc = DATEADD(MINUTE, @ThoiLuongMoi, ThoiGianBatDau)
            WHERE PhimID = @PhimID;
        END

        -- Cập nhật thông tin phim
        UPDATE Phim
        SET TenPhim = ISNULL(@TenPhimMoi, TenPhim),
            TheLoai = ISNULL(@TheLoaiMoi, TheLoai),
            DaoDien = ISNULL(@DaoDienMoi, DaoDien),
            ThoiLuong = ISNULL(@ThoiLuongMoi, ThoiLuong),
            MoTa = ISNULL(@MoTaMoi, MoTa),
            AnhPhim = ISNULL(@AnhPhimMoi, AnhPhim)
        WHERE PhimID = @PhimID;

        SET @Result = 0;
        SET @Message = N'Sửa phim thành công.';
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        IF @Result = 0
        BEGIN
            SET @Result = ERROR_NUMBER();
            SET @Message = ERROR_MESSAGE();
        END
    END CATCH
END
GO
USE PROJECT_HQTCSDL
-- Proc: them suat chieu
CREATE PROCEDURE ThemSuatChieu
    @PhimID INT,
    @PhongID INT,
    @ThoiGianBatDau DATETIME,
    @GiaVe DECIMAL(18,2),
    @Result INT OUTPUT,
    @Message NVARCHAR(255) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Result = 0;
    SET @Message = '';

    BEGIN TRY
        BEGIN TRANSACTION;

        -- Kiểm tra phim có tồn tại không
        IF NOT EXISTS (SELECT 1 FROM Phim WHERE PhimID = @PhimID)
        BEGIN
            SET @Result = 1;
            SET @Message = N'Phim không tồn tại.';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Kiểm tra phòng có tồn tại không
        IF NOT EXISTS (SELECT 1 FROM Phong WHERE PhongID = @PhongID)
        BEGIN
            SET @Result = 2;
            SET @Message = N'Phòng không tồn tại.';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Kiểm tra thời gian bắt đầu không được NULL
        IF @ThoiGianBatDau IS NULL
        BEGIN
            SET @Result = 3;
            SET @Message = N'Thời gian bắt đầu không được để trống.';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Kiểm tra thời gian bắt đầu không được trong quá khứ
        IF @ThoiGianBatDau < DATEADD(MINUTE, -10, GETDATE())
        BEGIN
            SET @Result = 6;
            SET @Message = N'Thời gian bắt đầu phải từ 10 phút tới trở đi.';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Kiểm tra giá vé hợp lệ
        IF @GiaVe IS NULL OR @GiaVe <= 0 OR @GiaVe > 1000000
        BEGIN
            SET @Result = 4;
            SET @Message = N'Giá vé phải trong khoảng (0 - 1tr VND).';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Lấy thời lượng phim và tính thời gian kết thúc
        DECLARE @ThoiLuong INT;
        SELECT @ThoiLuong = ThoiLuong FROM Phim WHERE PhimID = @PhimID;
        DECLARE @ThoiGianKetThuc DATETIME = DATEADD(MINUTE, @ThoiLuong, @ThoiGianBatDau);

        -- Kiểm tra xung đột lịch chiếu với khoảng đệm 15 phút
        IF EXISTS (
            SELECT 1 
            FROM SuatChieu 
            WHERE PhongID = @PhongID 
                AND (
                    -- Suất chiếu mới bắt đầu trong khoảng thời gian của suất chiếu hiện có
                    (@ThoiGianBatDau >= ThoiGianBatDau 
                     AND @ThoiGianBatDau <= ThoiGianKetThuc)
                    OR 
                    -- Suất chiếu mới kết thúc trong khoảng thời gian của suất chiếu hiện có
                    (@ThoiGianKetThuc >= ThoiGianBatDau 
                     AND @ThoiGianKetThuc <= ThoiGianKetThuc)
                    OR 
                    -- Suất chiếu mới bao phủ toàn bộ suất chiếu hiện có
                    (@ThoiGianBatDau <= ThoiGianBatDau 
                     AND @ThoiGianKetThuc >= ThoiGianKetThuc)
                    OR 
                    -- Suất chiếu mới bắt đầu quá gần suất chiếu trước (chưa đủ 15 phút đệm)
                    (@ThoiGianBatDau >= ThoiGianBatDau 
                     AND @ThoiGianBatDau < DATEADD(MINUTE, 15, ThoiGianKetThuc))
                )
        )
        BEGIN
            SET @Result = 5;
            SET @Message = N'Phòng đã có suất chiếu hoặc chưa sẵn sàng trong khoảng thời gian này.';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Lấy số ghế còn lại từ phòng
        DECLARE @SoGheConLai INT;
        SELECT @SoGheConLai = SoGhe FROM Phong WHERE PhongID = @PhongID;

        -- Thêm suất chiếu mới
        INSERT INTO SuatChieu (PhimID, PhongID, ThoiGianBatDau, ThoiGianKetThuc, GiaVe, SoGheConLai)
        VALUES (@PhimID, @PhongID, @ThoiGianBatDau, @ThoiGianKetThuc, @GiaVe, @SoGheConLai);

        SET @Result = 0;
        SET @Message = N'Thêm suất chiếu thành công.';
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        IF @Result = 0
        BEGIN
            SET @Result = ERROR_NUMBER();
            SET @Message = ERROR_MESSAGE();
        END
    END CATCH
END
GO

-- Proc: xoa suat chieu
CREATE PROCEDURE XoaSuatChieu
    @SuatChieuID INT,
    @Result INT OUTPUT,
    @Message NVARCHAR(255) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Result = 0;
    SET @Message = '';

    BEGIN TRY
        BEGIN TRANSACTION;

        -- Kiểm tra suất chiếu có tồn tại không
        IF NOT EXISTS (SELECT 1 FROM SuatChieu WHERE SuatChieuID = @SuatChieuID)
        BEGIN
            SET @Result = 1;
            SET @Message = N'Suất chiếu không tồn tại.';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Kiểm tra thời gian suất chiếu (sắp bắt đầu hoặc đang diễn ra)
        IF EXISTS (
            SELECT 1 
            FROM SuatChieu 
            WHERE SuatChieuID = @SuatChieuID 
                AND ThoiGianBatDau <= DATEADD(MINUTE, 10, DATEADD(HOUR, 7, GETUTCDATE()))
        )
        BEGIN
            SET @Result = 3;
            SET @Message = N'Không thể xóa vì suất chiếu sắp bắt đầu hoặc đang diễn ra.';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Kiểm tra có vé liên quan không
        IF EXISTS (SELECT 1 FROM Ve WHERE SuatChieuID = @SuatChieuID)
        BEGIN
            SET @Result = 2;
            SET @Message = N'Không thể xóa vì đã có vé được bán.';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Xóa suất chiếu
        DELETE FROM SuatChieu WHERE SuatChieuID = @SuatChieuID;

        SET @Result = 0;
        SET @Message = N'Xóa suất chiếu thành công.';
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        IF @Result = 0
        BEGIN
            SET @Result = ERROR_NUMBER();
            SET @Message = ERROR_MESSAGE();
        END
    END CATCH
END
GO

-- Proc: sua suat chieu
CREATE PROCEDURE SuaSuatChieu
    @SuatChieuID INT,
    @PhimID INT = NULL,
    @PhongID INT = NULL,
    @ThoiGianBatDau DATETIME = NULL,
    @GiaVe DECIMAL(18,2) = NULL,
    @SoGheConLai INT = NULL,
    @Result INT OUTPUT,
    @Message NVARCHAR(255) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Result = 0;
    SET @Message = '';

    BEGIN TRY
        BEGIN TRANSACTION;

        -- Kiểm tra SuatChieuID tồn tại
        IF NOT EXISTS (SELECT 1 FROM SuatChieu WHERE SuatChieuID = @SuatChieuID)
        BEGIN
            SET @Result = 1;
            SET @Message = N'Suất chiếu không tồn tại.';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Kiểm tra có vé liên quan không
        DECLARE @CoVe BIT = 0;
        IF EXISTS (SELECT 1 FROM Ve WHERE SuatChieuID = @SuatChieuID)
            SET @CoVe = 1;

        -- Trường hợp 1: Có vé được tạo - chỉ cho phép sửa SoGheConLai
        IF @CoVe = 1
        BEGIN
            IF @PhimID IS NOT NULL OR @PhongID IS NOT NULL OR @ThoiGianBatDau IS NOT NULL OR @GiaVe IS NOT NULL
            BEGIN
                SET @Result = 2;
                SET @Message = N'Khi đã có vé chỉ được sửa số ghế còn lại.';
                RAISERROR(@Message, 16, 1);
                ROLLBACK TRANSACTION;
                RETURN;
            END

            IF @SoGheConLai IS NOT NULL AND @SoGheConLai < 0
            BEGIN
                SET @Result = 3;
                SET @Message = N'Số ghế còn lại phải lớn hơn hoặc bằng 0.';
                RAISERROR(@Message, 16, 1);
                ROLLBACK TRANSACTION;
                RETURN;
            END

            -- Nếu SoGheConLai được cung cấp, cập nhật; nếu không, giữ nguyên
            IF @SoGheConLai IS NOT NULL
            BEGIN
                UPDATE SuatChieu
                SET SoGheConLai = @SoGheConLai
                WHERE SuatChieuID = @SuatChieuID;
                SET @Result = 0;
                SET @Message = N'Sửa số ghế còn lại thành công.';
            END
            ELSE
            BEGIN
                SET @Result = 0;
                SET @Message = N'Không có thay đổi số ghế còn lại.';
            END
        END
        ELSE
        BEGIN
            -- Trường hợp 2: Chưa có vé - có thể sửa tất cả
            IF @PhimID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM Phim WHERE PhimID = @PhimID)
            BEGIN
                SET @Result = 5;
                SET @Message = N'Phim mới không tồn tại.';
                RAISERROR(@Message, 16, 1);
                ROLLBACK TRANSACTION;
                RETURN;
            END

            IF @PhongID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM Phong WHERE PhongID = @PhongID)
            BEGIN
                SET @Result = 6;
                SET @Message = N'Phòng mới không tồn tại.';
                RAISERROR(@Message, 16, 1);
                ROLLBACK TRANSACTION;
                RETURN;
            END

            IF @ThoiGianBatDau IS NOT NULL AND @ThoiGianBatDau < DATEADD(MINUTE, -10, GETDATE())
            BEGIN
                SET @Result = 7;
                SET @Message = N'Thời gian bắt đầu phải từ 10 phút tới trở đi.';
                RAISERROR(@Message, 16, 1);
                ROLLBACK TRANSACTION;
                RETURN;
            END

            IF @GiaVe IS NOT NULL AND (@GiaVe <= 0 OR @GiaVe > 1000000)
            BEGIN
                SET @Result = 8;
                SET @Message = N'Giá vé phải trong khoảng (0 - 1tr VND).';
                RAISERROR(@Message, 16, 1);
                ROLLBACK TRANSACTION;
                RETURN;
            END

            IF @SoGheConLai IS NOT NULL AND @SoGheConLai < 0
            BEGIN
                SET @Result = 9;
                SET @Message = N'Số ghế còn lại phải lớn hơn hoặc bằng 0.';
                RAISERROR(@Message, 16, 1);
                ROLLBACK TRANSACTION;
                RETURN;
            END

            -- Kiểm tra SoGheConLai không vượt quá SoGhe của phòng
            IF @SoGheConLai IS NOT NULL
            BEGIN
                DECLARE @SoGhePhong INT;
                SELECT @SoGhePhong = SoGhe FROM Phong WHERE PhongID = ISNULL(@PhongID, (SELECT PhongID FROM SuatChieu WHERE SuatChieuID = @SuatChieuID));
                IF @SoGheConLai > @SoGhePhong
                BEGIN
                    SET @Result = 11;
                    SET @Message = N'Số ghế còn lại không được vượt quá số ghế của phòng.';
                    RAISERROR(@Message, 16, 1);
                    ROLLBACK TRANSACTION;
                    RETURN;
                END
            END

            -- Lấy các giá trị hiện tại
            DECLARE @CurrentPhimID INT, @CurrentPhongID INT, @CurrentThoiGianBatDau DATETIME, @CurrentGiaVe DECIMAL(18,2), @CurrentSoGheConLai INT;
            SELECT
                @CurrentPhimID = PhimID,
                @CurrentPhongID = PhongID,
                @CurrentThoiGianBatDau = ThoiGianBatDau,
                @CurrentGiaVe = GiaVe,
                @CurrentSoGheConLai = SoGheConLai
            FROM SuatChieu
            WHERE SuatChieuID = @SuatChieuID;

            -- Xác định các giá trị cuối cùng
            DECLARE @FinalPhimID INT = ISNULL(@PhimID, @CurrentPhimID);
            DECLARE @FinalPhongID INT = ISNULL(@PhongID, @CurrentPhongID);
            DECLARE @FinalThoiGianBatDau DATETIME = ISNULL(@ThoiGianBatDau, @CurrentThoiGianBatDau);
            DECLARE @FinalGiaVe DECIMAL(18,2) = ISNULL(@GiaVe, @CurrentGiaVe);
            DECLARE @FinalSoGheConLai INT;

            -- Tính SoGheConLai
            IF @SoGheConLai IS NOT NULL
                SET @FinalSoGheConLai = @SoGheConLai;
            ELSE
                SELECT @FinalSoGheConLai = SoGhe FROM Phong WHERE PhongID = @FinalPhongID;

            -- Lấy ThoiLuong và tính ThoiGianKetThuc
            DECLARE @ThoiLuong INT;
            SELECT @ThoiLuong = ThoiLuong FROM Phim WHERE PhimID = @FinalPhimID;
            DECLARE @ThoiGianKetThuc DATETIME = DATEADD(MINUTE, @ThoiLuong, @FinalThoiGianBatDau);

            -- Kiểm tra xung đột lịch chiếu với khoảng đệm 15 phút
            IF @PhongID IS NOT NULL OR @ThoiGianBatDau IS NOT NULL
            BEGIN
                IF EXISTS (
                    SELECT 1 FROM SuatChieu
                    WHERE PhongID = @FinalPhongID
                    AND SuatChieuID != @SuatChieuID
                    AND (
                        (@FinalThoiGianBatDau <= ThoiGianKetThuc AND @ThoiGianKetThuc >= ThoiGianBatDau)
                        OR (@FinalThoiGianBatDau < DATEADD(MINUTE, 15, ThoiGianKetThuc))
                    )
                )
                BEGIN
                    SET @Result = 10;
                    SET @Message = N'Phòng đã có suất chiếu hoặc chưa sẵn sàng trong khoảng thời gian này.';
                    RAISERROR(@Message, 16, 1);
                    ROLLBACK TRANSACTION;
                    RETURN;
                END
            END

            -- Cập nhật suất chiếu
            UPDATE SuatChieu
            SET
                PhimID = @FinalPhimID,
                PhongID = @FinalPhongID,
                ThoiGianBatDau = @FinalThoiGianBatDau,
                ThoiGianKetThuc = @ThoiGianKetThuc,
                GiaVe = @FinalGiaVe,
                SoGheConLai = @FinalSoGheConLai
            WHERE SuatChieuID = @SuatChieuID;

            SET @Result = 0;
            SET @Message = N'Sửa suất chiếu thành công.';
        END

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        IF @Result = 0
        BEGIN
            SET @Result = ERROR_NUMBER();
            SET @Message = ERROR_MESSAGE();
        END
    END CATCH
END
GO
-- tìm kiếm
CREATE OR ALTER PROCEDURE sp_GetSuatChieuFiltered
    @SearchTerm NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        sc.SuatChieuID,
        p.TenPhim,
        p.TheLoai,
        ph.TenPhong,
        sc.ThoiGianBatDau,
        DATEADD(MINUTE, p.ThoiLuong, sc.ThoiGianBatDau) AS ThoiGianKetThuc,
        sc.GiaVe,
        (SELECT ph.SoGhe - COUNT(v.VeID) 
         FROM Ve v 
         WHERE v.SuatChieuID = sc.SuatChieuID) AS SoGheConLai,
        p.AnhPhim
    FROM SuatChieu sc
    INNER JOIN Phim p ON sc.PhimID = p.PhimID
    INNER JOIN Phong ph ON sc.PhongID = ph.PhongID
    WHERE 
        sc.ThoiGianBatDau > GETDATE()  -- Chỉ lấy suất chiếu sắp tới
        AND ( @SearchTerm IS NULL 
              OR p.TenPhim LIKE '%' + @SearchTerm + '%'
              OR p.TheLoai LIKE '%' + @SearchTerm + '%' )
    GROUP BY 
        sc.SuatChieuID,
        p.TenPhim,
        p.TheLoai,
        ph.TenPhong,
        sc.ThoiGianBatDau,
        p.ThoiLuong,
        sc.GiaVe,
        p.AnhPhim,
        ph.SoGhe
    ORDER BY sc.ThoiGianBatDau;
END
GO

CREATE PROCEDURE sp_GetPhongFiltered
    @SearchTerm NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        PhongID,
        TenPhong,
        SoGhe
    FROM Phong
    WHERE 
        @SearchTerm IS NULL 
        OR TenPhong LIKE '%' + @SearchTerm + '%'
    ORDER BY TenPhong;
END
GO

CREATE PROCEDURE sp_GetPhimFiltered
    @SearchTerm NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        PhimID,
        TenPhim,
        TheLoai,
        DaoDien,
        ThoiLuong,
        MoTa,
        AnhPhim
    FROM Phim
    WHERE 
        @SearchTerm IS NULL 
        OR TenPhim LIKE '%' + @SearchTerm + '%'
        OR TheLoai LIKE '%' + @SearchTerm + '%'
        OR DaoDien LIKE '%' + @SearchTerm + '%'
    ORDER BY TenPhim;
END
GO

-- Proc: them ve
CREATE PROCEDURE ThemVe
    @SuatChieuID INT,
    @TenKhachHang NVARCHAR(100),
    @SoDienThoai NVARCHAR(20),
    @Result INT OUTPUT,
    @Message NVARCHAR(255) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Result = 0;
    SET @Message = '';

    BEGIN TRY
        BEGIN TRANSACTION;

        -- Kiểm tra SuatChieuID tồn tại
        IF NOT EXISTS (SELECT 1 FROM SuatChieu WHERE SuatChieuID = @SuatChieuID)
        BEGIN
            SET @Result = 1;
            SET @Message = N'Suất chiếu không tồn tại.';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Kiểm tra số ghế còn lại
        IF (SELECT SoGheConLai FROM SuatChieu WHERE SuatChieuID = @SuatChieuID) <= 0
        BEGIN
            SET @Result = 2;
            SET @Message = N'Đã hết ghế.';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Kiểm tra suất chiếu đã bắt đầu hoặc đã kết thúc
        IF EXISTS (
            SELECT 1 FROM SuatChieu
            WHERE SuatChieuID = @SuatChieuID
            AND (ThoiGianBatDau <= GETDATE() OR ThoiGianKetThuc <= GETDATE())
        )
        BEGIN
            SET @Result = 3;
            SET @Message = N'Suất chiếu đã bắt đầu hoặc đã kết thúc.';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Kiểm tra tên khách hàng
        IF @TenKhachHang IS NULL OR LTRIM(RTRIM(@TenKhachHang)) = ''
        BEGIN
            SET @Result = 4;
            SET @Message = N'Tên khách hàng không được trống.';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Kiểm tra số điện thoại
        IF @SoDienThoai IS NULL OR LEN(@SoDienThoai) NOT BETWEEN 10 AND 11 OR @SoDienThoai LIKE '%[^0-9]%'
        BEGIN
            SET @Result = 5;
            SET @Message = N'Số điện thoại không hợp lệ.';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Lấy và kiểm tra giá vé từ SuatChieu
        DECLARE @GiaVe DECIMAL(18,2);
        SELECT @GiaVe = GiaVe FROM SuatChieu WHERE SuatChieuID = @SuatChieuID;
        IF @GiaVe IS NULL OR @GiaVe <= 0 OR @GiaVe > 1000000
        BEGIN
            SET @Result = 6;
            SET @Message = N'Giá vé không hợp lệ.';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Thêm vé
        INSERT INTO Ve (SuatChieuID, GiaVe02, NgayMua, TenKhachHang, SoDienThoai)
        VALUES (@SuatChieuID, @GiaVe, GETDATE(), @TenKhachHang, @SoDienThoai);

        -- Cập nhật số ghế còn lại
        UPDATE SuatChieu
        SET SoGheConLai = SoGheConLai - 1
        WHERE SuatChieuID = @SuatChieuID;

        SET @Result = 0;
        SET @Message = N'Thêm vé thành công.';
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        SET @Result = 7;
        SET @Message = ERROR_MESSAGE();
        RAISERROR(@Message, 16, 1);
        RETURN;
    END CATCH
END
GO

-- Procedure để lấy danh sách suất chiếu cho vé
CREATE PROCEDURE sp_GetSuatChieuForUcVe
AS
BEGIN
    SELECT 
        sc.SuatChieuID,
        p.TenPhim,
        p.TheLoai,
        sc.ThoiGianBatDau,
        sc.GiaVe,
        p.AnhPhim
    FROM SuatChieu sc
    INNER JOIN Phim p ON sc.PhimID = p.PhimID
    WHERE sc.ThoiGianBatDau > GETDATE()
    ORDER BY sc.ThoiGianBatDau;
END

-- Thêm tài khoản
CREATE PROCEDURE sp_AddTaiKhoan
    @Username       NVARCHAR(50),
    @Password       NVARCHAR(50),
    @LoaiNguoiDung  NVARCHAR(20), -- 'QuanLy' | 'NhanVien'
    @Result         INT OUTPUT,
    @Message        NVARCHAR(255) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Result = 0; SET @Message = N'';

    BEGIN TRY
        BEGIN TRANSACTION;

        IF @Username IS NULL OR LTRIM(RTRIM(@Username)) = ''
        BEGIN SET @Result = 1; SET @Message = N'Username không được trống.'; RAISERROR(@Message,16,1); END

        IF @Password IS NULL OR LTRIM(RTRIM(@Password)) = ''
        BEGIN SET @Result = 2; SET @Message = N'Password không được trống.'; RAISERROR(@Message,16,1); END

        IF @LoaiNguoiDung NOT IN (N'QuanLy', N'NhanVien')
        BEGIN SET @Result = 3; SET @Message = N'Loại người dùng chỉ nhận QuanLy/NhanVien.'; RAISERROR(@Message,16,1); END

        IF EXISTS (SELECT 1 FROM TaiKhoan WHERE Username = @Username)
        BEGIN SET @Result = 4; SET @Message = N'Username đã tồn tại.'; RAISERROR(@Message,16,1); END

        INSERT INTO TaiKhoan (Username, Password, LoaiNguoiDung)
        VALUES (@Username, @Password, @LoaiNguoiDung);

        SET @Result = 0; SET @Message = N'Thêm tài khoản thành công.';
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        IF @Result = 0
        BEGIN
            SET @Result = ERROR_NUMBER();
            SET @Message = ERROR_MESSAGE();
        END
    END CATCH
END
GO

-- Xóa tài khoản
CREATE PROCEDURE sp_DeleteTaiKhoan
    @Username   NVARCHAR(50),
    @Result     INT OUTPUT,
    @Message    NVARCHAR(255) OUTPUT\
AS
BEGIN
    SET NOCOUNT ON;
    SET @Result = 0; SET @Message = N'';

    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM TaiKhoan WHERE Username = @Username)
        BEGIN SET @Result = 1; SET @Message = N'Tài khoản không tồn tại.'; RAISERROR(@Message,16,1); END

        DELETE FROM TaiKhoan WHERE Username = @Username;

        SET @Result = 0; SET @Message = N'Xóa tài khoản thành công.';
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        IF @Result = 0
        BEGIN
            SET @Result = ERROR_NUMBER();
            SET @Message = ERROR_MESSAGE();
        END
    END CATCH
END
GO

-- TVF: phong trong theo thoi gian
CREATE FUNCTION fn_LayPhongTrong (@ThoiGianBatDau DATETIME, @ThoiGianKetThuc DATETIME)
RETURNS TABLE AS RETURN (
    SELECT p.PhongID, p.TenPhong, p.SoGhe
    FROM Phong p
    WHERE NOT EXISTS (
        SELECT 1 FROM SuatChieu sc WHERE sc.PhongID=p.PhongID AND (@ThoiGianBatDau<=sc.ThoiGianKetThuc AND @ThoiGianKetThuc>=sc.ThoiGianBatDau)
    )
)
GO

-- TVF: lich chieu theo phim
CREATE FUNCTION fn_LayLichChieuTheoPhim (@PhimID INT = NULL)
RETURNS TABLE AS RETURN (
    SELECT sc.SuatChieuID, p.TenPhim, ph.TenPhong, sc.ThoiGianBatDau, sc.ThoiGianKetThuc, sc.GiaVe, sc.SoGheConLai
    FROM SuatChieu sc INNER JOIN Phim p ON sc.PhimID=p.PhimID INNER JOIN Phong ph ON sc.PhongID=ph.PhongID
    WHERE @PhimID IS NULL OR sc.PhimID=@PhimID
)
GO

-- TVF: lich chieu theo phong
CREATE FUNCTION fn_LayLichChieuTheoPhong (@PhongID INT = NULL)
RETURNS TABLE AS RETURN (
    SELECT sc.SuatChieuID, p.TenPhim, ph.TenPhong, sc.ThoiGianBatDau, sc.ThoiGianKetThuc, sc.GiaVe, sc.SoGheConLai
    FROM SuatChieu sc INNER JOIN Phim p ON sc.PhimID=p.PhimID INNER JOIN Phong ph ON sc.PhongID=ph.PhongID
    WHERE @PhongID IS NULL OR sc.PhongID=@PhongID
)
GO

-- TVF: lich chieu theo khoang thoi gian
CREATE FUNCTION fn_LayLichChieuTheoKhoangThoiGian (@NgayBatDau DATETIME, @NgayKetThuc DATETIME)
RETURNS TABLE AS RETURN (
    SELECT sc.SuatChieuID, p.TenPhim, ph.TenPhong, sc.ThoiGianBatDau, sc.ThoiGianKetThuc, sc.GiaVe, sc.SoGheConLai
    FROM SuatChieu sc INNER JOIN Phim p ON sc.PhimID=p.PhimID INNER JOIN Phong ph ON sc.PhongID=ph.PhongID
    WHERE sc.ThoiGianBatDau BETWEEN @NgayBatDau AND @NgayKetThuc
)
GO

-- Scalar: dem suat chieu theo thoi gian
CREATE FUNCTION fn_DemSoSuatChieuTheoKhoangThoiGian (@NgayBatDau DATETIME, @NgayKetThuc DATETIME)
RETURNS INT AS
BEGIN
    DECLARE @SoSuatChieu INT;
    IF @NgayBatDau > @NgayKetThuc RETURN -1;
    SELECT @SoSuatChieu = COUNT(*) FROM SuatChieu WHERE ThoiGianBatDau BETWEEN @NgayBatDau AND @NgayKetThuc;
    RETURN @SoSuatChieu;
END
GO

-- Scalar: dem suat chieu theo phong
CREATE FUNCTION fn_DemSoSuatChieuPhong (@PhongID INT)
RETURNS INT AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM Phong WHERE PhongID=@PhongID) RETURN -1;
    RETURN (SELECT COUNT(*) FROM SuatChieu WHERE PhongID=@PhongID);
END
GO

-- Scalar: dem suat chieu theo phim
CREATE FUNCTION fn_DemSoSuatChieuPhim (@PhimID INT)
RETURNS INT AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM Phim WHERE PhimID=@PhimID) RETURN -1;
    RETURN (SELECT COUNT(*) FROM SuatChieu WHERE PhimID=@PhimID);
END
GO

-- Trigger: lich su phong
CREATE TRIGGER TRG_Phong_LichSu ON Phong AFTER INSERT, UPDATE, DELETE AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT * FROM inserted) AND NOT EXISTS (SELECT * FROM deleted)
        INSERT INTO LichSuPhong (PhongID,TenPhong,SoGhe,ThaoTac,NguoiThaoTac) SELECT i.PhongID,i.TenPhong,i.SoGhe,'INSERT',SUSER_NAME() FROM inserted i;
    IF EXISTS (SELECT * FROM inserted) AND EXISTS (SELECT * FROM deleted)
        INSERT INTO LichSuPhong (PhongID,TenPhong,SoGhe,ThaoTac,NguoiThaoTac) SELECT i.PhongID,i.TenPhong,i.SoGhe,'UPDATE',SUSER_NAME() FROM inserted i;
    IF EXISTS (SELECT * FROM deleted) AND NOT EXISTS (SELECT * FROM inserted)
        INSERT INTO LichSuPhong (PhongID,TenPhong,SoGhe,ThaoTac,NguoiThaoTac) SELECT d.PhongID,d.TenPhong,d.SoGhe,'DELETE',SUSER_NAME() FROM deleted d;
END
GO

-- Trigger: lich su phim
CREATE TRIGGER TRG_Phim_LichSu ON Phim AFTER INSERT, UPDATE, DELETE AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT * FROM inserted) AND NOT EXISTS (SELECT * FROM deleted)
        INSERT INTO LichSuPhim (PhimID,TenPhim,TheLoai,DaoDien,ThoiLuong,MoTa,ThaoTac,NguoiThaoTac) SELECT i.PhimID,i.TenPhim,i.TheLoai,i.DaoDien,i.ThoiLuong,i.MoTa,'INSERT',SUSER_NAME() FROM inserted i;
    IF EXISTS (SELECT * FROM inserted) AND EXISTS (SELECT * FROM deleted)
        INSERT INTO LichSuPhim (PhimID,TenPhim,TheLoai,DaoDien,ThoiLuong,MoTa,ThaoTac,NguoiThaoTac) SELECT i.PhimID,i.TenPhim,i.TheLoai,i.DaoDien,i.ThoiLuong,i.MoTa,'UPDATE',SUSER_NAME() FROM inserted i;
    IF EXISTS (SELECT * FROM deleted) AND NOT EXISTS (SELECT * FROM inserted)
        INSERT INTO LichSuPhim (PhimID,TenPhim,TheLoai,DaoDien,ThoiLuong,MoTa,ThaoTac,NguoiThaoTac) SELECT d.PhimID,d.TenPhim,d.TheLoai,d.DaoDien,d.ThoiLuong,d.MoTa,'DELETE',SUSER_NAME() FROM deleted d;
END
GO

-- Trigger: lich su suat chieu
CREATE TRIGGER TRG_SuatChieu_LichSu ON SuatChieu AFTER INSERT, UPDATE, DELETE AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT * FROM inserted) AND NOT EXISTS (SELECT * FROM deleted)
        INSERT INTO LichSuSuatChieu (SuatChieuID,PhimID,PhongID,ThoiGianBatDau,ThoiGianKetThuc,GiaVe,SoGheConLai,ThaoTac,NguoiThaoTac)
        SELECT i.SuatChieuID,i.PhimID,i.PhongID,i.ThoiGianBatDau,i.ThoiGianKetThuc,i.GiaVe,i.SoGheConLai,'INSERT',SUSER_NAME() FROM inserted i;
    IF EXISTS (SELECT * FROM inserted) AND EXISTS (SELECT * FROM deleted)
        INSERT INTO LichSuSuatChieu (SuatChieuID,PhimID,PhongID,ThoiGianBatDau,ThoiGianKetThuc,GiaVe,SoGheConLai,ThaoTac,NguoiThaoTac)
        SELECT i.SuatChieuID,i.PhimID,i.PhongID,i.ThoiGianBatDau,i.ThoiGianKetThuc,i.GiaVe,i.SoGheConLai,'UPDATE',SUSER_NAME() FROM inserted i;
    IF EXISTS (SELECT * FROM deleted) AND NOT EXISTS (SELECT * FROM inserted)
        INSERT INTO LichSuSuatChieu (SuatChieuID,PhimID,PhongID,ThoiGianBatDau,ThoiGianKetThuc,GiaVe,SoGheConLai,ThaoTac,NguoiThaoTac)
        SELECT d.SuatChieuID,d.PhimID,d.PhongID,d.ThoiGianBatDau,d.ThoiGianKetThuc,d.GiaVe,d.SoGheConLai,'DELETE',SUSER_NAME() FROM deleted d;
END
GO

-- Trigger: lich su ve
CREATE TRIGGER TRG_Ve_LichSu ON Ve AFTER INSERT, UPDATE, DELETE AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT * FROM inserted) AND NOT EXISTS (SELECT * FROM deleted)
        INSERT INTO LichSuVe (VeID,SuatChieuID,GiaVe02,NgayMua,TenKhachHang,SoDienThoai,ThaoTac,NguoiThaoTac)
        SELECT i.VeID,i.SuatChieuID,i.GiaVe02,i.NgayMua,i.TenKhachHang,i.SoDienThoai,'INSERT',SUSER_NAME() FROM inserted i;
    IF EXISTS (SELECT * FROM inserted) AND EXISTS (SELECT * FROM deleted)
        INSERT INTO LichSuVe (VeID,SuatChieuID,GiaVe02,NgayMua,TenKhachHang,SoDienThoai,ThaoTac,NguoiThaoTac)
        SELECT i.VeID,i.SuatChieuID,i.GiaVe02,i.NgayMua,i.TenKhachHang,i.SoDienThoai,'UPDATE',SUSER_NAME() FROM inserted i;
    IF EXISTS (SELECT * FROM deleted) AND NOT EXISTS (SELECT * FROM inserted)
        INSERT INTO LichSuVe (VeID,SuatChieuID,GiaVe02,NgayMua,TenKhachHang,SoDienThoai,ThaoTac,NguoiThaoTac)
        SELECT d.VeID,d.SuatChieuID,d.GiaVe02,d.NgayMua,d.TenKhachHang,d.SoDienThoai,'DELETE',
               CASE WHEN EXISTS (SELECT 1 FROM SuatChieu sc WHERE sc.SuatChieuID=d.SuatChieuID AND sc.ThoiGianKetThuc<GETDATE()) THEN 'SYSTEM' ELSE SUSER_NAME() END
        FROM deleted d;
END
GO

-- View cho thông tin tài khoản
CREATE VIEW vw_ThongTinTaiKhoan AS
SELECT 
    TaiKhoanID,
    Username,
	Password,
    LoaiNguoiDung,
    NgayTao
FROM TaiKhoan
GO

-- View: phong
CREATE VIEW vw_ThongTinPhong AS SELECT PhongID, TenPhong, SoGhe FROM Phong;
GO

-- View: phim
CREATE VIEW vw_ThongTinPhim AS SELECT PhimID, TenPhim, TheLoai, DaoDien, ThoiLuong, MoTa FROM Phim;
GO

-- View: suat chieu
CREATE VIEW vw_ThongTinSuatChieu AS
SELECT sc.SuatChieuID, p.TenPhim, ph.TenPhong, sc.ThoiGianBatDau, sc.ThoiGianKetThuc, sc.GiaVe, sc.SoGheConLai, p.AnhPhim
FROM SuatChieu sc INNER JOIN Phim p ON sc.PhimID=p.PhimID INNER JOIN Phong ph ON sc.PhongID=ph.PhongID;
GO

-- View: ve
CREATE VIEW vw_ThongTinVe AS
SELECT v.VeID, p.TenPhim, ph.TenPhong, sc.ThoiGianBatDau, v.GiaVe02 AS GiaVe, v.NgayMua, v.TenKhachHang, v.SoDienThoai
FROM Ve v INNER JOIN SuatChieu sc ON v.SuatChieuID=sc.SuatChieuID INNER JOIN Phim p ON sc.PhimID=p.PhimID INNER JOIN Phong ph ON sc.PhongID=ph.PhongID;
GO

-- View cho lịch sử phòng với thông tin đầy đủ
CREATE VIEW vw_LichSuPhong AS
SELECT 
    ls.LichSuID,
    ls.PhongID,
    ls.TenPhong,
    ls.SoGhe,
    ls.ThaoTac,
    ls.NgayThaoTac,
    ls.NguoiThaoTac,
    p.TenPhong AS TenPhongHienTai,
    p.SoGhe AS SoGheHienTai
FROM LichSuPhong ls
LEFT JOIN Phong p ON ls.PhongID = p.PhongID;
GO

-- View cho lịch sử phim với thông tin đầy đủ
CREATE VIEW vw_LichSuPhim AS
SELECT 
    ls.LichSuID,
    ls.PhimID,
    ls.TenPhim,
    ls.TheLoai,
    ls.DaoDien,
    ls.ThoiLuong,
    ls.MoTa,
    ls.ThaoTac,
    ls.NgayThaoTac,
    ls.NguoiThaoTac,
    p.TenPhim AS TenPhimHienTai,
    p.TheLoai AS TheLoaiHienTai,
    p.DaoDien AS DaoDienHienTai,
    p.ThoiLuong AS ThoiLuongHienTai,
    p.MoTa AS MoTaHienTai
FROM LichSuPhim ls
LEFT JOIN Phim p ON ls.PhimID = p.PhimID;
GO

-- View cho lịch sử suất chiếu với thông tin đầy đủ
CREATE VIEW vw_LichSuSuatChieu AS
SELECT 
    ls.LichSuID,
    ls.SuatChieuID,
    ls.PhimID,
    p.TenPhim,
    ls.PhongID,
    ph.TenPhong,
    ls.ThoiGianBatDau,
    ls.ThoiGianKetThuc,
    ls.GiaVe,
    ls.SoGheConLai,
    ls.ThaoTac,
    ls.NgayThaoTac,
    ls.NguoiThaoTac,
    sc.ThoiGianBatDau AS ThoiGianBatDauHienTai,
    sc.ThoiGianKetThuc AS ThoiGianKetThucHienTai,
    sc.GiaVe AS GiaVeHienTai,
    sc.SoGheConLai AS SoGheConLaiHienTai
FROM LichSuSuatChieu ls
LEFT JOIN Phim p ON ls.PhimID = p.PhimID
LEFT JOIN Phong ph ON ls.PhongID = ph.PhongID
LEFT JOIN SuatChieu sc ON ls.SuatChieuID = sc.SuatChieuID;
GO

-- View cho lịch sử vé với thông tin đầy đủ
CREATE VIEW vw_LichSuVe AS
SELECT 
    ls.LichSuID,
    ls.VeID,
    ls.SuatChieuID,
    p.TenPhim,
    ph.TenPhong,
    sc.ThoiGianBatDau,
    sc.GiaVe,
    ls.TenKhachHang,
    ls.SoDienThoai,
    ls.ThaoTac,
    ls.NgayThaoTac,
    ls.NguoiThaoTac,
    v.TenKhachHang AS TenKhachHangHienTai,
    v.SoDienThoai AS SoDienThoaiHienTai
FROM LichSuVe ls
LEFT JOIN SuatChieu sc ON ls.SuatChieuID = sc.SuatChieuID
LEFT JOIN Phim p ON sc.PhimID = p.PhimID
LEFT JOIN Phong ph ON sc.PhongID = ph.PhongID
LEFT JOIN Ve v ON ls.VeID = v.VeID;
GO

 -- Role: QuanLy & NhanVien
 IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE type='R' AND name=N'QuanLy') CREATE ROLE [QuanLy];
 IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE type='R' AND name=N'NhanVien') CREATE ROLE [NhanVien];
 GO

 -- Phan quyen: NhanVien (chi ban ve + tra cuu) theo mau GRANT
 GRANT EXECUTE ON [dbo].[ThemVe] TO NhanVien;
 GRANT SELECT ON dbo.fn_LayPhongTrong TO NhanVien;
 GRANT SELECT ON dbo.fn_LayLichChieuTheoPhim TO NhanVien;
 GRANT SELECT ON dbo.fn_LayLichChieuTheoPhong TO NhanVien;
 GRANT SELECT ON dbo.fn_LayLichChieuTheoKhoangThoiGian TO NhanVien;
 GRANT EXECUTE ON dbo.fn_DemSoSuatChieuTheoKhoangThoiGian TO NhanVien;
 GRANT EXECUTE ON dbo.fn_DemSoSuatChieuPhong TO NhanVien;
 GRANT EXECUTE ON dbo.fn_DemSoSuatChieuPhim TO NhanVien;
 GRANT SELECT ON dbo.vw_ThongTinPhong TO NhanVien;
 GRANT SELECT ON dbo.vw_ThongTinPhim TO NhanVien;
 GRANT SELECT ON dbo.vw_ThongTinSuatChieu TO NhanVien;
 GRANT SELECT ON dbo.vw_ThongTinVe TO NhanVien;
 GO

 -- Phan quyen: QuanLy (toan quyen) theo mau GRANT
 GRANT EXECUTE ON [dbo].[ThemPhim] TO QuanLy;
 GRANT EXECUTE ON [dbo].[XoaPhim] TO QuanLy;
 GRANT EXECUTE ON [dbo].[SuaPhim] TO QuanLy;
 GRANT EXECUTE ON [dbo].[ThemPhong] TO QuanLy;
 GRANT EXECUTE ON [dbo].[XoaPhong] TO QuanLy;
 GRANT EXECUTE ON [dbo].[SuaPhong] TO QuanLy;
 GRANT EXECUTE ON [dbo].[ThemSuatChieu] TO QuanLy;
 GRANT EXECUTE ON [dbo].[XoaSuatChieu] TO QuanLy;
 GRANT EXECUTE ON [dbo].[SuaSuatChieu] TO QuanLy;
 GRANT EXECUTE ON [dbo].[ThemVe] TO QuanLy;
 GRANT EXECUTE ON [dbo].[XoaVeQuaHan] TO QuanLy;
 GRANT SELECT ON dbo.fn_LayPhongTrong TO QuanLy;
 GRANT SELECT ON dbo.fn_LayLichChieuTheoPhim TO QuanLy;
 GRANT SELECT ON dbo.fn_LayLichChieuTheoPhong TO QuanLy;
 GRANT SELECT ON dbo.fn_LayLichChieuTheoKhoangThoiGian TO QuanLy;
 GRANT EXECUTE ON dbo.fn_DemSoSuatChieuTheoKhoangThoiGian TO QuanLy;
 GRANT EXECUTE ON dbo.fn_DemSoSuatChieuPhong TO QuanLy;
 GRANT EXECUTE ON dbo.fn_DemSoSuatChieuPhim TO QuanLy;
 GRANT SELECT ON dbo.vw_ThongTinPhong TO QuanLy;
 GRANT SELECT ON dbo.vw_ThongTinPhim TO QuanLy;
 GRANT SELECT ON dbo.vw_ThongTinSuatChieu TO QuanLy;
 GRANT SELECT ON dbo.vw_ThongTinVe TO QuanLy;
 GRANT SELECT, INSERT, UPDATE, DELETE ON dbo.TaiKhoan TO QuanLy;
 GRANT SELECT, INSERT, UPDATE, DELETE ON dbo.Phim TO QuanLy;
 GRANT SELECT, INSERT, UPDATE, DELETE ON dbo.Phong TO QuanLy;
 GRANT SELECT, INSERT, UPDATE, DELETE ON dbo.SuatChieu TO QuanLy;
 GRANT SELECT, INSERT, UPDATE, DELETE ON dbo.Ve TO QuanLy;
 GO

 -- Trigger: tao login/user va gan role (mau theo yeu cau)
 CREATE TRIGGER [dbo].[trg_CreateSQLAccount]
 ON [dbo].[TaiKhoan]
 AFTER INSERT
 AS
 DECLARE @username nvarchar(50), @password nvarchar(50), @loainguoidung nvarchar(50);
 SELECT @username = nl.username, @password = nl.password, @loainguoidung = nl.LoaiNguoiDung FROM inserted nl;
 BEGIN
     DECLARE @sqlString nvarchar(MAX);
     -- Tao login
     SET @sqlString = 'CREATE LOGIN [' + @username + '] WITH PASSWORD = ''' + @password + ''', DEFAULT_DATABASE = [PROJECT_HQTCSDL], CHECK_EXPIRATION = OFF, CHECK_POLICY = OFF';
     EXEC (@sqlString);
     -- Tao user
     SET @sqlString = 'CREATE USER [' + @username + '] FOR LOGIN [' + @username + ']';
     EXEC (@sqlString);
     -- Gan vai tro
     IF (@loainguoidung = N'QuanLy')
     BEGIN
         SET @sqlString = 'ALTER ROLE [QuanLy] ADD MEMBER [' + @username + ']';
     END
     ELSE IF (@loainguoidung = N'NhanVien')
     BEGIN
         SET @sqlString = 'ALTER ROLE [NhanVien] ADD MEMBER [' + @username + ']';
     END
     EXEC (@sqlString);
 END;
 GO

 -- Trigger: xoa user/login khi xoa TaiKhoan (mau theo yeu cau)
 CREATE TRIGGER [dbo].[trg_DeleteSQLAccount]
 ON [dbo].[TaiKhoan]
 AFTER DELETE
 AS
 BEGIN
     SET NOCOUNT ON;
     DECLARE @username nvarchar(50);
     DECLARE @SessionID INT;
     DECLARE @sql nvarchar(MAX);
     SELECT @username = deleted.username FROM deleted;
     SELECT @SessionID = session_id FROM sys.dm_exec_sessions WHERE login_name = @username;
     IF @SessionID IS NOT NULL
     BEGIN
         SET @sql = 'KILL ' + CONVERT(nvarchar(20), @SessionID);
         EXEC (@sql);
     END
     BEGIN TRY
         SET @sql = 'DROP USER [' + @username + ']'; EXEC (@sql);
         SET @sql = 'DROP LOGIN [' + @username + ']'; EXEC (@sql);
     END TRY
     BEGIN CATCH
         DECLARE @err NVARCHAR(MAX);
         SELECT @err = N'Lỗi khi xóa tài khoản: ' + ERROR_MESSAGE();
         RAISERROR(@err, 16, 1);
     END CATCH
 END;
 GO

 -- Ham: dang nhap tra ve role (mau theo yeu cau)
 CREATE FUNCTION [dbo].[fn_LoginAndGetRole]
 (
  @username NVARCHAR(50),
  @password NVARCHAR(50)
 )
 RETURNS NVARCHAR(50)
 AS
 BEGIN
  DECLARE @role NVARCHAR(50);
  DECLARE @isValid BIT;
  SELECT @isValid = CASE WHEN EXISTS (
      SELECT 1 FROM TaiKhoan WHERE username = @username AND TaiKhoan.password = @password
  ) THEN 1 ELSE 0 END;
  IF @isValid = 1
  BEGIN
    SELECT @role = dp.name
    FROM sys.database_role_members AS drm
    JOIN sys.database_principals AS dp ON drm.role_principal_id = dp.principal_id
    JOIN sys.database_principals AS dp2 ON drm.member_principal_id = dp2.principal_id
    WHERE dp2.name = @username;
    IF @role IS NULL SET @role = N'User này không có role nào';
  END
  ELSE
  BEGIN
    SET @role = N'Đăng nhập thất bại';
  END
  RETURN @role;
END;
GO

-- Tạo trigger mới
CREATE TRIGGER XoaSuatChieuTuDong
ON SuatChieu
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- Chỉ thực hiện khi có INSERT hoặc UPDATE
    IF EXISTS (SELECT * FROM inserted)
    BEGIN
        BEGIN TRY
            -- Bắt đầu giao dịch
            BEGIN TRANSACTION;

            -- Ghi lịch sử cho các suất chiếu quá hạn không có vé
            INSERT INTO LichSuSuatChieu (SuatChieuID, PhimID, PhongID, ThoiGianBatDau, ThoiGianKetThuc, GiaVe, SoGheConLai, ThaoTac, NguoiThaoTac)
            SELECT sc.SuatChieuID, sc.PhimID, sc.PhongID, sc.ThoiGianBatDau, sc.ThoiGianKetThuc, sc.GiaVe, sc.SoGheConLai, 'DELETE', 'SYSTEM'
            FROM SuatChieu sc
            WHERE sc.ThoiGianBatDau < GETDATE()
            AND NOT EXISTS (SELECT 1 FROM Ve v WHERE v.SuatChieuID = sc.SuatChieuID);

            -- Xóa các suất chiếu quá hạn không có vé
            DELETE FROM SuatChieu
            WHERE ThoiGianBatDau < GETDATE()
            AND NOT EXISTS (SELECT 1 FROM Ve v WHERE v.SuatChieuID = SuatChieu.SuatChieuID);

            -- Kết thúc giao dịch
            COMMIT TRANSACTION;
        END TRY
        BEGIN CATCH
            -- Nếu có lỗi, rollback giao dịch trong trigger nhưng không ném RAISERROR
            IF @@TRANCOUNT > 0
                ROLLBACK TRANSACTION;
            -- Log lỗi để debug
            DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
            PRINT 'Lỗi trong XoaSuatChieuTuDong: ' + @ErrorMessage;
        END CATCH
    END
END
GO


