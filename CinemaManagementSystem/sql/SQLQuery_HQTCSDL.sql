CREATE DATABASE PROJECT_HQTCSDL
GO
USE PROJECT_HQTCSDL
GO

CREATE TABLE TaiKhoan (
    TaiKhoanID INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(50) NOT NULL,
    LoaiNguoiDung NVARCHAR(20) NOT NULL CHECK (LoaiNguoiDung IN ('QuanLy', 'NhanVien')),
    NgayTao DATETIME DEFAULT GETDATE()
);
GO

CREATE TABLE Phong (
    PhongID INT PRIMARY KEY IDENTITY(1,1),
    TenPhong NVARCHAR(50) NOT NULL UNIQUE,
    SoGhe INT NOT NULL,
    CONSTRAINT CHK_SoGhe CHECK (SoGhe > 0 AND SoGhe <= 500)	
)
GO

CREATE TABLE LichSuPhong (
    LichSuID INT PRIMARY KEY IDENTITY(1,1),
    PhongID INT,
    TenPhong NVARCHAR(50), -- Tên phòng
    SoGhe INT, -- Số ghế
    ThaoTac NVARCHAR(20), -- Loại thao tác: INSERT, UPDATE, DELETE
    NgayThaoTac DATETIME DEFAULT GETDATE(), -- lấy thời gian là lúc thao tác
    NguoiThaoTac NVARCHAR(100)
);
GO

CREATE TABLE Phim (
    PhimID INT PRIMARY KEY IDENTITY(1,1),
    TenPhim NVARCHAR(100) NOT NULL UNIQUE,
    TheLoai NVARCHAR(50) NOT NULL,
	DaoDien NVARCHAR(50) NOT NULL,
    ThoiLuong INT NOT NULL,
	MoTa NVARCHAR(255),
	AnhPhim VARBINARY(MAX),
    CONSTRAINT CHK_ThoiLuong CHECK (ThoiLuong >= 30)
)
GO

CREATE TABLE LichSuPhim (
    LichSuID INT PRIMARY KEY IDENTITY(1,1),
    PhimID INT, -- ID của phim được thao tác
    TenPhim NVARCHAR(100), -- Tên phim
    TheLoai NVARCHAR(50), -- Thể loại
    DaoDien NVARCHAR(50), -- Đạo diễn
    ThoiLuong INT, -- Thời lượng
    MoTa NVARCHAR(255), -- Mô tả
    ThaoTac NVARCHAR(20), -- Loại thao tác: INSERT, UPDATE, DELETE
    NgayThaoTac DATETIME DEFAULT GETDATE(), -- Thời gian thực hiện
    NguoiThaoTac NVARCHAR(100) -- Người thực hiện (lấy từ hệ thống)
);
GO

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
    CONSTRAINT CHK_GiaVe CHECK (GiaVe > 0),
    CONSTRAINT CHK_SoGheConLai CHECK (SoGheConLai >= 0),
    CONSTRAINT CHK_ThoiGianBatDau CHECK (ThoiGianBatDau > GETDATE())
);
GO

CREATE TABLE LichSuSuatChieu (
    LichSuID INT PRIMARY KEY IDENTITY(1,1),
    SuatChieuID INT, -- ID của suất chiếu được thao tác
    PhimID INT, -- ID của phim
    PhongID INT, -- ID của phòng
    ThoiGianBatDau DATETIME, -- Thời gian bắt đầu
    ThoiGianKetThuc DATETIME, -- Thời gian kết thúc
    GiaVe DECIMAL(18,2), -- Giá vé
    SoGheConLai INT, -- Số ghế còn lại
    ThaoTac NVARCHAR(20), -- Loại thao tác: INSERT, UPDATE, DELETE
    NgayThaoTac DATETIME DEFAULT GETDATE(), -- Thời gian thực hiện
    NguoiThaoTac NVARCHAR(100) -- Người thực hiện (lấy từ hệ thống)
);
GO

CREATE TABLE LichSuVe (
    LichSuID INT PRIMARY KEY IDENTITY(1,1),
    VeID INT, -- ID của vé được thao tác
    SuatChieuID INT, -- ID của suất chiếu
    GiaVe02 DECIMAL(18,2), -- Giá vé
    NgayMua DATETIME, -- Ngày mua vé
    TenKhachHang NVARCHAR(100), -- Tên khách hàng
    SoDienThoai NVARCHAR(15), -- Số điện thoại
    ThaoTac NVARCHAR(20), -- Loại thao tác: INSERT, UPDATE, DELETE
    NgayThaoTac DATETIME DEFAULT GETDATE(), -- Thời gian thực hiện
    NguoiThaoTac NVARCHAR(100) -- Người thực hiện (lấy từ hệ thống)
);
GO

CREATE TABLE Ve (
    VeID INT PRIMARY KEY IDENTITY(1,1),
    SuatChieuID INT NOT NULL,
    GiaVe02 DECIMAL(18,2) NOT NULL,
    NgayMua DATETIME NOT NULL DEFAULT GETDATE(),
    TenKhachHang NVARCHAR(100) NOT NULL,
    SoDienThoai NVARCHAR(15) NOT NULL,
    CONSTRAINT FK_Ve_SuatChieu FOREIGN KEY (SuatChieuID) REFERENCES SuatChieu(SuatChieuID) ON DELETE CASCADE,
    CONSTRAINT CHK_TenKhachHang CHECK (LTRIM(RTRIM(TenKhachHang)) <> ''),
    CONSTRAINT CHK_SoDienThoai CHECK (LEN(SoDienThoai) >= 10 AND SoDienThoai NOT LIKE '%[^0-9]%')
);
GO
------------------------------------------------------
--Thêm phòng
CREATE PROCEDURE ThemPhong
    @TenPhong NVARCHAR(50),
    @SoGhe INT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Kiểm tra xem tên phòng đã tồn tại chưa
        IF EXISTS (SELECT 1 FROM Phong WHERE TenPhong = @TenPhong)
        BEGIN
            RAISERROR ('Tên phòng đã tồn tại!', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END
        
        -- Kiểm tra số ghế hợp lệ
        IF @SoGhe <= 0 OR @SoGhe > 500
        BEGIN
            RAISERROR ('Số ghế phải lớn hơn 0 và nhỏ hơn hoặc bằng 500!', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END
        
        -- Thêm phòng mới
        INSERT INTO Phong (TenPhong, SoGhe)
        VALUES (@TenPhong, @SoGhe);
        
        -- Trả về thông báo thành công
        SELECT 'Thêm phòng thành công!' AS ThongBao;
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR (@ErrorMessage, 16, 1);
    END CATCH
END
GO

-- xóa phòng
CREATE PROCEDURE XoaPhong
    @PhongID INT,
    @Result INT OUTPUT,
    @Message NVARCHAR(255) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Result = 0;
    SET @Message = '';

    BEGIN TRY
        BEGIN TRANSACTION;

        -- Kiểm tra xem phòng có tồn tại không
        IF NOT EXISTS (SELECT 1 FROM Phong WHERE PhongID = @PhongID)
        BEGIN
            SET @Result = 1;
            SET @Message = N'Phòng không tồn tại.';
            RAISERROR(@Message, 16, 1);
        END
        -- Kiểm tra xem phòng có vé liên quan qua suất chiếu không
        ELSE IF EXISTS (
            SELECT 1
            FROM SuatChieu sc
            INNER JOIN Ve v ON sc.SuatChieuID = v.SuatChieuID
            WHERE sc.PhongID = @PhongID
        )
        BEGIN
            SET @Result = 2;
            SET @Message = N'Không thể xóa phòng vì có suất chiếu liên quan đã có vé.';
            RAISERROR(@Message, 16, 1);
        END
        -- Xóa phòng (tự động xóa suất chiếu nhờ ON DELETE CASCADE)
        ELSE
        BEGIN
            DECLARE @CoSuatChieu BIT = 0;
            IF EXISTS (SELECT 1 FROM SuatChieu WHERE PhongID = @PhongID)
                SET @CoSuatChieu = 1;

            DELETE FROM Phong WHERE PhongID = @PhongID;
            
            IF @CoSuatChieu = 1
                SET @Message = N'Xóa phòng và các suất chiếu liên quan thành công.';
            ELSE
                SET @Message = N'Xóa phòng thành công.';
            SET @Result = 0;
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

-- sửa phòng
CREATE PROCEDURE SuaPhong
    @PhongID INT,
    @TenPhongMoi NVARCHAR(50) = NULL, -- Optional: Nếu NULL, không sửa tên
    @SoGheMoi INT = NULL, -- Optional: Nếu NULL, không sửa số ghế
    @Result INT OUTPUT,
    @Message NVARCHAR(255) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Result = 0;
    SET @Message = '';
 
    BEGIN TRY
        BEGIN TRANSACTION;
     
        -- Kiểm tra phòng tồn tại
        IF NOT EXISTS (SELECT 1 FROM Phong WHERE PhongID = @PhongID)
        BEGIN
            SET @Result = 1;
            SET @Message = N'Phòng không tồn tại.';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END
     
        -- Kiểm tra trường hợp dựa trên suất chiếu và vé
        DECLARE @CoSuatChieu BIT = 0, @CoVe BIT = 0;
        IF EXISTS (SELECT 1 FROM SuatChieu WHERE PhongID = @PhongID)
        BEGIN
            SET @CoSuatChieu = 1;
            IF EXISTS (
                SELECT 1
                FROM SuatChieu sc
                INNER JOIN Ve v ON sc.SuatChieuID = v.SuatChieuID
                WHERE sc.PhongID = @PhongID
            )
            BEGIN
                SET @CoVe = 1;
            END
        END
     
        -- Trường hợp 1: Có suất chiếu và đã có vé
        IF @CoSuatChieu = 1 AND @CoVe = 1
        BEGIN
            SET @Result = 4;
            SET @Message = N'Không thể sửa thông tin phòng vì đã có suất chiếu và vé được tạo.';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END
        -- Trường hợp 2: Có suất chiếu nhưng chưa có vé
        ELSE IF @CoSuatChieu = 1 AND @CoVe = 0
        BEGIN
            -- Kiểm tra nếu có suất chiếu sắp diễn ra (trong 24 giờ tới)
            IF EXISTS (
                SELECT 1
                FROM SuatChieu
                WHERE PhongID = @PhongID
                AND ThoiGianBatDau <= DATEADD(HOUR, 24, GETDATE())
            )
            BEGIN
                SET @Result = 8;
                SET @Message = N'Không thể sửa thông tin phòng vì có suất chiếu sắp diễn ra trong 24 giờ tới.';
                RAISERROR(@Message, 16, 1);
                ROLLBACK TRANSACTION;
                RETURN;
            END

            -- Kiểm tra nếu sửa tên: Đảm bảo UNIQUE
            IF @TenPhongMoi IS NOT NULL
            BEGIN
                IF EXISTS (SELECT 1 FROM Phong WHERE TenPhong = @TenPhongMoi AND PhongID <> @PhongID)
                BEGIN
                    SET @Result = 2;
                    SET @Message = N'Tên phòng mới đã tồn tại.';
                    RAISERROR(@Message, 16, 1);
                    ROLLBACK TRANSACTION;
                    RETURN;
                END
            END

            -- Kiểm tra nếu sửa số ghế: Đảm bảo CHECK (1-500) và tối thiểu 10
            IF @SoGheMoi IS NOT NULL
            BEGIN
                IF @SoGheMoi <= 0 OR @SoGheMoi > 500
                BEGIN
                    SET @Result = 3;
                    SET @Message = N'Số ghế phải lớn hơn 0 và nhỏ hơn hoặc bằng 500.';
                    RAISERROR(@Message, 16, 1);
                    ROLLBACK TRANSACTION;
                    RETURN;
                END
                IF @SoGheMoi < 10
                BEGIN
                    SET @Result = 9;
                    SET @Message = N'Số ghế mới phải lớn hơn hoặc bằng 10 để đảm bảo sức chứa tối thiểu của phòng.';
                    RAISERROR(@Message, 16, 1);
                    ROLLBACK TRANSACTION;
                    RETURN;
                END
            END

            -- Kiểm tra xem có thay đổi thực sự không
            IF (@TenPhongMoi IS NULL OR EXISTS (SELECT 1 FROM Phong WHERE PhongID = @PhongID AND TenPhong = @TenPhongMoi))
               AND (@SoGheMoi IS NULL OR EXISTS (SELECT 1 FROM Phong WHERE PhongID = @PhongID AND SoGhe = @SoGheMoi))
            BEGIN
                SET @Result = 0;
                SET @Message = N'Không có thay đổi nào được thực hiện vì thông tin giống với hiện tại.';
                COMMIT TRANSACTION;
                RETURN;
            END

            -- Cập nhật phòng
            UPDATE Phong
            SET
                TenPhong = ISNULL(@TenPhongMoi, TenPhong),
                SoGhe = ISNULL(@SoGheMoi, SoGhe)
            WHERE PhongID = @PhongID;

            -- Cập nhật SoGheConLai trong SuatChieu nếu sửa số ghế
            IF @SoGheMoi IS NOT NULL
            BEGIN
                UPDATE SuatChieu
                SET SoGheConLai = @SoGheMoi
                WHERE PhongID = @PhongID;
            END

            SET @Result = 0;
            SET @Message = N'Sửa phòng thành công (có suất chiếu nhưng chưa có vé).';
        END
        -- Trường hợp 3: Phòng chưa có suất chiếu
        ELSE
        BEGIN
            -- Kiểm tra nếu sửa tên: Đảm bảo UNIQUE
            IF @TenPhongMoi IS NOT NULL
            BEGIN
                IF EXISTS (SELECT 1 FROM Phong WHERE TenPhong = @TenPhongMoi AND PhongID <> @PhongID)
                BEGIN
                    SET @Result = 2;
                    SET @Message = N'Tên phòng mới đã tồn tại.';
                    RAISERROR(@Message, 16, 1);
                    ROLLBACK TRANSACTION;
                    RETURN;
                END
            END

            -- Kiểm tra nếu sửa số ghế: Đảm bảo CHECK (1-500) và tối thiểu 10
            IF @SoGheMoi IS NOT NULL
            BEGIN
                IF @SoGheMoi <= 0 OR @SoGheMoi > 500
                BEGIN
                    SET @Result = 3;
                    SET @Message = N'Số ghế phải lớn hơn 0 và nhỏ hơn hoặc bằng 500.';
                    RAISERROR(@Message, 16, 1);
                    ROLLBACK TRANSACTION;
                    RETURN;
                END
                IF @SoGheMoi < 10
                BEGIN
                    SET @Result = 9;
                    SET @Message = N'Số ghế mới phải lớn hơn hoặc bằng 10 để đảm bảo sức chứa tối thiểu của phòng.';
                    RAISERROR(@Message, 16, 1);
                    ROLLBACK TRANSACTION;
                    RETURN;
                END
            END

            -- Kiểm tra xem có thay đổi thực sự không
            IF (@TenPhongMoi IS NULL OR EXISTS (SELECT 1 FROM Phong WHERE PhongID = @PhongID AND TenPhong = @TenPhongMoi))
               AND (@SoGheMoi IS NULL OR EXISTS (SELECT 1 FROM Phong WHERE PhongID = @PhongID AND SoGhe = @SoGheMoi))
            BEGIN
                SET @Result = 0;
                SET @Message = N'Không có thay đổi nào được thực hiện vì thông tin giống với hiện tại.';
                COMMIT TRANSACTION;
                RETURN;
            END

            -- Cập nhật phòng
            UPDATE Phong
            SET
                TenPhong = ISNULL(@TenPhongMoi, TenPhong),
                SoGhe = ISNULL(@SoGheMoi, SoGhe)
            WHERE PhongID = @PhongID;

            SET @Result = 0;
            SET @Message = N'Sửa phòng thành công (phòng chưa có suất chiếu).';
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

--- thêm phim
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
        
        -- Kiểm tra các ràng buộc
        IF @TenPhim IS NULL OR LTRIM(RTRIM(@TenPhim)) = ''
        BEGIN
            SET @Result = 1;
            SET @Message = 'Tên phim không được để trống.';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END
        
        IF @TheLoai IS NULL OR LTRIM(RTRIM(@TheLoai)) = ''
        BEGIN
            SET @Result = 2;
            SET @Message = 'Thể loại không được để trống.';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END
        
        IF @DaoDien IS NULL OR LTRIM(RTRIM(@DaoDien)) = ''
        BEGIN
            SET @Result = 3;
            SET @Message = 'Đạo diễn không được để trống.';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END
        
        IF @ThoiLuong < 30
        BEGIN
            SET @Result = 4;
            SET @Message = 'Thời lượng phải lớn hơn hoặc bằng 30.';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END
        
        -- Kiểm tra trùng tên phim
        IF EXISTS (SELECT 1 FROM Phim WHERE TenPhim = @TenPhim)
        BEGIN
            SET @Result = 5;
				SET @Message = 'Tên phim đã tồn tại.';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END
        
        -- Thêm phim vào bảng
        INSERT INTO Phim (TenPhim, TheLoai, DaoDien, ThoiLuong, MoTa, AnhPhim)
        VALUES (@TenPhim, @TheLoai, @DaoDien, @ThoiLuong, @MoTa, @AnhPhim);
        
        SET @Result = 0;
        SET @Message = 'Thêm phim thành công.';
        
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

-- xóa phim
CREATE PROCEDURE XoaPhim
    @PhimID INT,
    @Result INT OUTPUT, -- Trả về mã kết quả (0: thành công, khác: lỗi)
    @Message NVARCHAR(255) OUTPUT -- Trả về thông báo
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
        END
        -- Kiểm tra trường hợp dựa trên suất chiếu và vé
        ELSE
        BEGIN
            DECLARE @CoSuatChieu BIT = 0, @CoVe BIT = 0;
            -- Kiểm tra có suất chiếu không
            IF EXISTS (SELECT 1 FROM SuatChieu WHERE PhimID = @PhimID)
            BEGIN
                SET @CoSuatChieu = 1;
                -- Kiểm tra có vé không
                IF EXISTS (
                    SELECT 1
                    FROM SuatChieu sc
                    INNER JOIN Ve v ON sc.SuatChieuID = v.SuatChieuID
                    WHERE sc.PhimID = @PhimID
                )
                BEGIN
                    SET @CoVe = 1;
                END
            END
            -- Trường hợp 1: Có suất chiếu và đã có vé
            IF @CoSuatChieu = 1 AND @CoVe = 1
            BEGIN
                SET @Result = 2;
                SET @Message = N'Không thể xóa phim vì đã có suất chiếu và vé được tạo.';
                RAISERROR(@Message, 16, 1);
            END
            -- Trường hợp 2: Có suất chiếu nhưng chưa có vé
            ELSE IF @CoSuatChieu = 1 AND @CoVe = 0
            BEGIN
                -- Xóa phim (tự động xóa suất chiếu nhờ ON DELETE CASCADE)
                DELETE FROM Phim WHERE PhimID = @PhimID;
                SET @Result = 0;
                SET @Message = N'Xóa phim và các suất chiếu liên quan thành công.';
            END
            -- Trường hợp 3: Phim chưa có suất chiếu
            ELSE
            BEGIN
                -- Xóa phim
                DELETE FROM Phim WHERE PhimID = @PhimID;
                SET @Result = 0;
                SET @Message = N'Xóa phim thành công (phim chưa có suất chiếu).';
            END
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

-- sửa phim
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
        
        -- Kiểm tra các ràng buộc đầu vào
        IF @TenPhimMoi IS NOT NULL AND (LTRIM(RTRIM(@TenPhimMoi)) = '')
        BEGIN
            SET @Result = 2;
            SET @Message = N'Tên phim mới không được để trống.';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END
        
        IF @TenPhimMoi IS NOT NULL AND EXISTS (SELECT 1 FROM Phim WHERE TenPhim = @TenPhimMoi AND PhimID <> @PhimID)
        BEGIN
            SET @Result = 3;
            SET @Message = N'Tên phim mới đã tồn tại.';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END
        
        IF @TheLoaiMoi IS NOT NULL AND (LTRIM(RTRIM(@TheLoaiMoi)) = '')
        BEGIN
            SET @Result = 4;
            SET @Message = N'Thể loại mới không được để trống.';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END
        
        IF @DaoDienMoi IS NOT NULL AND (LTRIM(RTRIM(@DaoDienMoi)) = '')
        BEGIN
            SET @Result = 5;
            SET @Message = N'Đạo diễn mới không được để trống.';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END
        
        IF @ThoiLuongMoi IS NOT NULL AND @ThoiLuongMoi < 30
        BEGIN
            SET @Result = 6;
            SET @Message = N'Thời lượng mới phải lớn hơn hoặc bằng 30.';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END
        
        -- Kiểm tra trường hợp dựa trên suất chiếu và vé
        DECLARE @CoSuatChieu BIT = 0, @CoVe BIT = 0;
        IF EXISTS (SELECT 1 FROM SuatChieu WHERE PhimID = @PhimID)
        BEGIN
            SET @CoSuatChieu = 1;
            IF EXISTS (
                SELECT 1
                FROM SuatChieu sc
                INNER JOIN Ve v ON sc.SuatChieuID = v.SuatChieuID
                WHERE sc.PhimID = @PhimID
            )
            BEGIN
                SET @CoVe = 1;
            END
        END
        
        -- Trường hợp 1: Có suất chiếu và đã có vé
        IF @CoSuatChieu = 1 AND @CoVe = 1
        BEGIN
            SET @Result = 7;
            SET @Message = N'Không thể sửa phim vì đã có suất chiếu và vé được tạo.';
            RAISERROR(@Message, 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END
        -- Trường hợp 2: Có suất chiếu nhưng chưa có vé
        ELSE IF @CoSuatChieu = 1 AND @CoVe = 0
        BEGIN
            -- Kiểm tra xung đột lịch chiếu nếu sửa ThoiLuong
            IF @ThoiLuongMoi IS NOT NULL
            BEGIN
                DECLARE @SuatChieuID INT, @PhongID INT, @ThoiGianBatDau DATETIME;
                DECLARE suat_chieu_cursor CURSOR FOR
                    SELECT SuatChieuID, PhongID, ThoiGianBatDau
                    FROM SuatChieu
                    WHERE PhimID = @PhimID;
                
                OPEN suat_chieu_cursor;
                FETCH NEXT FROM suat_chieu_cursor INTO @SuatChieuID, @PhongID, @ThoiGianBatDau;
                
                WHILE @@FETCH_STATUS = 0
                BEGIN
                    DECLARE @ThoiGianKetThucMoi DATETIME;
                    SET @ThoiGianKetThucMoi = DATEADD(MINUTE, @ThoiLuongMoi, @ThoiGianBatDau);
                    
                    IF EXISTS (
                        SELECT 1
                        FROM SuatChieu
                        WHERE PhongID = @PhongID
                        AND SuatChieuID != @SuatChieuID
                        AND (
                            (@ThoiGianBatDau <= ThoiGianKetThuc AND @ThoiGianKetThucMoi >= ThoiGianBatDau)
                        )
                    )
                    BEGIN
                        SET @Result = 8;
                        SET @Message = N'Thời lượng mới gây xung đột lịch chiếu.';
                        CLOSE suat_chieu_cursor;
                        DEALLOCATE suat_chieu_cursor;
                        RAISERROR(@Message, 16, 1);
                        ROLLBACK TRANSACTION;
                        RETURN;
                    END
                    
                    FETCH NEXT FROM suat_chieu_cursor INTO @SuatChieuID, @PhongID, @ThoiGianBatDau;
                END
                
                CLOSE suat_chieu_cursor;
                DEALLOCATE suat_chieu_cursor;
                
                -- Cập nhật ThoiGianKetThuc trong SuatChieu
                UPDATE SuatChieu
                SET ThoiGianKetThuc = DATEADD(MINUTE, @ThoiLuongMoi, ThoiGianBatDau)
                WHERE PhimID = @PhimID;
            END
            
            -- Thực hiện sửa phim
            UPDATE Phim
            SET
                TenPhim = ISNULL(@TenPhimMoi, TenPhim),
                TheLoai = ISNULL(@TheLoaiMoi, TheLoai),
                DaoDien = ISNULL(@DaoDienMoi, DaoDien),
                ThoiLuong = ISNULL(@ThoiLuongMoi, ThoiLuong),
                MoTa = ISNULL(@MoTaMoi, MoTa),
                AnhPhim = ISNULL(@AnhPhimMoi, AnhPhim)
            WHERE PhimID = @PhimID;
            
            SET @Result = 0;
            SET @Message = N'Sửa phim thành công (có suất chiếu nhưng chưa có vé).';
        END
        -- Trường hợp 3: Phim chưa có suất chiếu
        ELSE
        BEGIN
            UPDATE Phim
            SET
                TenPhim = ISNULL(@TenPhimMoi, TenPhim),
                TheLoai = ISNULL(@TheLoaiMoi, TheLoai),
                DaoDien = ISNULL(@DaoDienMoi, DaoDien),
                ThoiLuong = ISNULL(@ThoiLuongMoi, ThoiLuong),
                MoTa = ISNULL(@MoTaMoi, MoTa),
                AnhPhim = ISNULL(@AnhPhimMoi, AnhPhim)
            WHERE PhimID = @PhimID;
            
            SET @Result = 0;
            SET @Message = N'Sửa phim thành công (phim chưa có suất chiếu).';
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

-- thêm suất chiếu
CREATE PROCEDURE ThemSuatChieu
    @PhimID INT,
    @PhongID INT,
    @ThoiGianBatDau DATETIME,
    @GiaVe DECIMAL(18,2),
    @Result INT OUTPUT, -- Trả về mã kết quả (0: thành công, khác: lỗi)
    @Message NVARCHAR(255) OUTPUT -- Trả về thông báo
AS
BEGIN
    SET NOCOUNT ON;
    SET @Result = 0;
    SET @Message = '';

    BEGIN TRY
        BEGIN TRANSACTION;

        -- Kiểm tra PhimID tồn tại
        IF NOT EXISTS (SELECT 1 FROM Phim WHERE PhimID = @PhimID)
        BEGIN
            SET @Result = 1;
            SET @Message = N'Phim không tồn tại.';
            RAISERROR(@Message, 16, 1);
        END
        -- Kiểm tra PhongID tồn tại
        ELSE IF NOT EXISTS (SELECT 1 FROM Phong WHERE PhongID = @PhongID)
        BEGIN
            SET @Result = 2;
            SET @Message = N'Phòng không tồn tại.';
            RAISERROR(@Message, 16, 1);
        END
        -- Kiểm tra ThoiGianBatDau hợp lệ
        ELSE IF @ThoiGianBatDau IS NULL OR @ThoiGianBatDau <= GETDATE()
        BEGIN
            SET @Result = 3;
            SET @Message = N'Thời gian bắt đầu không hợp lệ (phải lớn hơn thời gian hiện tại).';
            RAISERROR(@Message, 16, 1);
        END
        -- Kiểm tra GiaVe hợp lệ
        ELSE IF @GiaVe IS NULL OR @GiaVe <= 0
        BEGIN
            SET @Result = 4;
            SET @Message = N'Giá vé phải lớn hơn 0.';
            RAISERROR(@Message, 16, 1);
        END
        -- Kiểm tra xung đột lịch chiếu
        ELSE
        BEGIN
            -- Lấy ThoiLuong từ bảng Phim
            DECLARE @ThoiLuong INT;
            SELECT @ThoiLuong = ThoiLuong
            FROM Phim
            WHERE PhimID = @PhimID;

            -- Tính ThoiGianKetThuc
            DECLARE @ThoiGianKetThuc DATETIME;
            SET @ThoiGianKetThuc = DATEADD(MINUTE, @ThoiLuong, @ThoiGianBatDau);

            -- Kiểm tra xung đột lịch chiếu
            IF EXISTS (
                SELECT 1
                FROM SuatChieu
                WHERE PhongID = @PhongID
                AND (
                    (@ThoiGianBatDau <= ThoiGianKetThuc AND @ThoiGianKetThuc >= ThoiGianBatDau)
                )
            )
            BEGIN
                SET @Result = 5;
                SET @Message = N'Phòng đã có suất chiếu khác trong khoảng thời gian này.';
                RAISERROR(@Message, 16, 1);
            END
            -- Nếu không có lỗi, thêm suất chiếu
            ELSE
            BEGIN
                -- Lấy SoGhe từ bảng Phong
                DECLARE @SoGheConLai INT;
                SELECT @SoGheConLai = SoGhe
                FROM Phong
                WHERE PhongID = @PhongID;

                -- Thêm suất chiếu mới
                INSERT INTO SuatChieu (PhimID, PhongID, ThoiGianBatDau, ThoiGianKetThuc, GiaVe, SoGheConLai)
                VALUES (@PhimID, @PhongID, @ThoiGianBatDau, @ThoiGianKetThuc, @GiaVe, @SoGheConLai);

                SET @Result = 0;
                SET @Message = N'Thêm suất chiếu thành công.';
            END
        END

        -- Kiểm tra nếu có lỗi (Result != 0), rollback
        IF @Result != 0
        BEGIN
            IF @@TRANCOUNT > 0
                ROLLBACK TRANSACTION;
        END
        ELSE
        BEGIN
            COMMIT TRANSACTION;
        END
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

-- Xóa suất chiếu
CREATE PROCEDURE XoaSuatChieu
    @SuatChieuID INT,
    @Result INT OUTPUT, -- Trả về mã kết quả (0: thành công, khác: lỗi)
    @Message NVARCHAR(255) OUTPUT -- Trả về thông báo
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
        END
        -- Kiểm tra có vé liên quan không
        ELSE IF EXISTS (SELECT 1 FROM Ve WHERE SuatChieuID = @SuatChieuID)
        BEGIN
            SET @Result = 2;
            SET @Message = N'Không thể xóa suất chiếu vì đã có vé được tạo.';
            RAISERROR(@Message, 16, 1);
        END
        -- Nếu không có lỗi, xóa suất chiếu
        ELSE
        BEGIN
            DELETE FROM SuatChieu WHERE SuatChieuID = @SuatChieuID;
            SET @Result = 0;
            SET @Message = N'Xóa suất chiếu thành công.';
        END

        -- Kiểm tra nếu có lỗi (Result != 0), rollback
        IF @Result != 0
        BEGIN
            IF @@TRANCOUNT > 0
                ROLLBACK TRANSACTION;
        END
        ELSE
        BEGIN
            COMMIT TRANSACTION;
        END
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

-- Sửa suất chiếu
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
        
        -- Trường hợp 1: Có vé được tạo
        IF @CoVe = 1
        BEGIN
            -- Chỉ cho phép sửa SoGheConLai
            IF @PhimID IS NOT NULL OR @PhongID IS NOT NULL OR @ThoiGianBatDau IS NOT NULL OR @GiaVe IS NOT NULL
            BEGIN
                SET @Result = 2;
                SET @Message = N'Không thể sửa các trường khác ngoài số ghế còn lại khi đã có vé.';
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
            
            IF @SoGheConLai IS NULL
            BEGIN
                SET @Result = 4;
                SET @Message = N'Phải cung cấp số ghế còn lại để sửa khi đã có vé.';
                RAISERROR(@Message, 16, 1);
                ROLLBACK TRANSACTION;
                RETURN;
            END
            
            -- Cập nhật chỉ SoGheConLai
            UPDATE SuatChieu
            SET SoGheConLai = @SoGheConLai
            WHERE SuatChieuID = @SuatChieuID;
            
            SET @Result = 0;
            SET @Message = N'Sửa số ghế còn lại thành công.';
        END
        -- Trường hợp 2: Chưa có vé
        ELSE
        BEGIN
            -- Kiểm tra các ràng buộc đầu vào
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
            
            IF @ThoiGianBatDau IS NOT NULL AND @ThoiGianBatDau <= GETDATE()
            BEGIN
                SET @Result = 7;
                SET @Message = N'Thời gian bắt đầu mới không hợp lệ (phải lớn hơn thời gian hiện tại).';
                RAISERROR(@Message, 16, 1);
                ROLLBACK TRANSACTION;
                RETURN;
            END
            
            IF @GiaVe IS NOT NULL AND @GiaVe <= 0
            BEGIN
                SET @Result = 8;
                SET @Message = N'Giá vé mới phải lớn hơn 0.';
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
            
            -- Tính SoGheConLai (nếu không cung cấp, lấy từ Phong)
            IF @SoGheConLai IS NOT NULL
                SET @FinalSoGheConLai = @SoGheConLai;
            ELSE
                SELECT @FinalSoGheConLai = SoGhe
                FROM Phong
                WHERE PhongID = @FinalPhongID;
            
            -- Lấy ThoiLuong từ bảng Phim
            DECLARE @ThoiLuong INT;
            SELECT @ThoiLuong = ThoiLuong
            FROM Phim
            WHERE PhimID = @FinalPhimID;
            
            -- Tính ThoiGianKetThuc mới
            DECLARE @ThoiGianKetThuc DATETIME;
            SET @ThoiGianKetThuc = DATEADD(MINUTE, @ThoiLuong, @FinalThoiGianBatDau);
            
            -- Kiểm tra xung đột lịch chiếu nếu sửa PhongID hoặc ThoiGianBatDau
            IF @PhongID IS NOT NULL OR @ThoiGianBatDau IS NOT NULL
            BEGIN
                IF EXISTS (
                    SELECT 1
                    FROM SuatChieu
                    WHERE PhongID = @FinalPhongID
                    AND SuatChieuID != @SuatChieuID
                    AND (
                        (@FinalThoiGianBatDau <= ThoiGianKetThuc AND @ThoiGianKetThuc >= ThoiGianBatDau)
                    )
                )
                BEGIN
                    SET @Result = 10;
                    SET @Message = N'Phòng đã có suất chiếu khác trong khoảng thời gian này.';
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
-- thêm vé
CREATE PROCEDURE ThemVe
    @SuatChieuID INT,
    @TenKhachHang NVARCHAR(100),
    @SoDienThoai NVARCHAR(20),
    @Result INT OUTPUT,
    @Message NVARCHAR(255) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    -- Kiểm tra Suất chiếu có tồn tại
    IF NOT EXISTS (SELECT 1 FROM SuatChieu WHERE SuatChieuID = @SuatChieuID)
    BEGIN
        SET @Result = 1;
        SET @Message = N'Suất chiếu không tồn tại.';
        RAISERROR(@Message, 16, 1);
        RETURN;
    END
    -- Kiểm tra số ghế còn lại
    ELSE IF (SELECT SoGheConLai FROM SuatChieu WHERE SuatChieuID = @SuatChieuID) <= 0
    BEGIN
        SET @Result = 1;
        SET @Message = N'Đã hết ghế cho suất chiếu này.';
        RAISERROR(@Message, 16, 1);
        RETURN;
    END
    -- Kiểm tra thời gian bắt đầu của suất chiếu
    ELSE IF (SELECT ThoiGianBatDau FROM SuatChieu WHERE SuatChieuID = @SuatChieuID) <= GETDATE()
    BEGIN
        SET @Result = 1;
        SET @Message = N'Suất chiếu đã bắt đầu, không thể đặt vé.';
        RAISERROR(@Message, 16, 1);
        RETURN;
    END
    -- Kiểm tra tên khách hàng
    ELSE IF @TenKhachHang IS NULL OR LTRIM(RTRIM(@TenKhachHang)) = ''
    BEGIN
        SET @Result = 1;
        SET @Message = N'Tên khách hàng không được để trống.';
        RAISERROR(@Message, 16, 1);
        RETURN;
    END
    -- Kiểm tra số điện thoại
    ELSE IF @SoDienThoai IS NULL OR LEN(@SoDienThoai) < 10 OR @SoDienThoai LIKE '%[^0-9]%'
    BEGIN
        SET @Result = 1;
        SET @Message = N'Số điện thoại không hợp lệ. Phải có ít nhất 10 chữ số và chỉ chứa số.';
        RAISERROR(@Message, 16, 1);
        RETURN;
    END
    ELSE
    BEGIN
        BEGIN TRY
            BEGIN TRANSACTION;

            -- Lấy giá vé từ SuatChieu
            DECLARE @GiaVe DECIMAL(18,2);
            SELECT @GiaVe = GiaVe
            FROM SuatChieu
            WHERE SuatChieuID = @SuatChieuID;

            -- Kiểm tra GiaVe có NULL hay không
            IF @GiaVe IS NULL OR @GiaVe <= 0
            BEGIN
                SET @Result = 1;
                SET @Message = N'Giá vé không hợp lệ hoặc không được tìm thấy.';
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
            SET @Result = 1;
            SET @Message = ERROR_MESSAGE();
            RAISERROR(@Message, 16, 1);
            RETURN;
        END CATCH
    END
END
GO

-- xóa vé
CREATE PROCEDURE XoaVeQuaHan
    @Result INT OUTPUT,
    @Message NVARCHAR(255) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Result = 0;
    SET @Message = '';

    BEGIN TRY
        BEGIN TRANSACTION;

        -- Kiểm tra và xóa các vé liên quan đến suất chiếu đã kết thúc
        IF EXISTS (
            SELECT 1
            FROM Ve v
            INNER JOIN SuatChieu sc ON v.SuatChieuID = sc.SuatChieuID
            WHERE sc.ThoiGianKetThuc < GETDATE()
        )
        BEGIN
            -- Xóa các vé có suất chiếu đã kết thúc
            DELETE v
            FROM Ve v
            INNER JOIN SuatChieu sc ON v.SuatChieuID = sc.SuatChieuID
            WHERE sc.ThoiGianKetThuc < GETDATE();

            SET @Result = 0;
            SET @Message = N'Xóa các vé của suất chiếu đã kết thúc thành công.';
        END
        ELSE
        BEGIN
            SET @Result = 1;
            SET @Message = N'Không có vé nào cần xóa (không có suất chiếu đã kết thúc).';
        END

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        SET @Result = ERROR_NUMBER();
        SET @Message = ERROR_MESSAGE();
    END CATCH
END;
GO

--HÀM TRẢ VỀ BẢNG
-- lấy danh sách các phòng trống theo thời gian
CREATE FUNCTION fn_LayPhongTrong
(
    @ThoiGianBatDau DATETIME,
    @ThoiGianKetThuc DATETIME
)
RETURNS TABLE
AS
RETURN
(
    SELECT 
        p.PhongID,
        p.TenPhong,
        p.SoGhe
    FROM Phong p
    WHERE NOT EXISTS (
        SELECT 1
        FROM SuatChieu sc
        WHERE sc.PhongID = p.PhongID
            AND (
                (@ThoiGianBatDau <= sc.ThoiGianKetThuc AND @ThoiGianKetThuc >= sc.ThoiGianBatDau)
            )
    )
);
GO

CREATE FUNCTION fn_LayLichChieuTheoPhim
(
    @PhimID INT = NULL -- NULL để lấy tất cả phim
)
RETURNS TABLE
AS
RETURN
(
    SELECT 
        sc.SuatChieuID,
        p.TenPhim,
        ph.TenPhong,
        sc.ThoiGianBatDau,
        sc.ThoiGianKetThuc,
        sc.GiaVe,
        sc.SoGheConLai
    FROM SuatChieu sc
    INNER JOIN Phim p ON sc.PhimID = p.PhimID
    INNER JOIN Phong ph ON sc.PhongID = ph.PhongID
    WHERE @PhimID IS NULL OR sc.PhimID = @PhimID
);
GO

CREATE FUNCTION fn_LayLichChieuTheoPhong
(
    @PhongID INT = NULL -- NULL để lấy tất cả phòng
)
RETURNS TABLE
AS
RETURN
(
    SELECT 
        sc.SuatChieuID,
        p.TenPhim,
        ph.TenPhong,
        sc.ThoiGianBatDau,
        sc.ThoiGianKetThuc,
        sc.GiaVe,
        sc.SoGheConLai
    FROM SuatChieu sc
    INNER JOIN Phim p ON sc.PhimID = p.PhimID
    INNER JOIN Phong ph ON sc.PhongID = ph.PhongID
    WHERE @PhongID IS NULL OR sc.PhongID = @PhongID
);
GO

CREATE FUNCTION fn_LayLichChieuTheoKhoangThoiGian
(
    @NgayBatDau DATETIME,
    @NgayKetThuc DATETIME
)
RETURNS TABLE
AS
RETURN
(
    SELECT 
        sc.SuatChieuID,
        p.TenPhim,
        ph.TenPhong,
        sc.ThoiGianBatDau,
        sc.ThoiGianKetThuc,
        sc.GiaVe,
        sc.SoGheConLai
    FROM SuatChieu sc
    INNER JOIN Phim p ON sc.PhimID = p.PhimID
    INNER JOIN Phong ph ON sc.PhongID = ph.PhongID
    WHERE sc.ThoiGianBatDau BETWEEN @NgayBatDau AND @NgayKetThuc
);
GO

--HÀM TRẢ VỀ GIÁ TRỊ
-- đếm số lượng suất chiếu theo thời gian
CREATE FUNCTION fn_DemSoSuatChieuTheoKhoangThoiGian
(
    @NgayBatDau DATETIME,
    @NgayKetThuc DATETIME
)
RETURNS INT
AS
BEGIN
    DECLARE @SoSuatChieu INT;

    -- Kiểm tra nếu khoảng thời gian không hợp lệ
    IF @NgayBatDau > @NgayKetThuc
        RETURN -1; -- Trả về -1 nếu thời gian bắt đầu lớn hơn thời gian kết thúc

    -- Đếm số suất chiếu trong khoảng thời gian
    SELECT @SoSuatChieu = COUNT(*)
    FROM SuatChieu
    WHERE ThoiGianBatDau BETWEEN @NgayBatDau AND @NgayKetThuc;

    RETURN @SoSuatChieu;
END;
GO

-- đếm số lượng suất chiếu theo phòng
CREATE FUNCTION fn_DemSoSuatChieuPhong (@PhongID INT)
RETURNS INT
AS
BEGIN
    DECLARE @SoSuatChieu INT;
    
    -- Kiểm tra phòng có tồn tại không
    IF NOT EXISTS (SELECT 1 FROM Phong WHERE PhongID = @PhongID)
        RETURN -1; -- Trả về -1 nếu phòng không tồn tại
    
    SELECT @SoSuatChieu = COUNT(*)
    FROM SuatChieu
    WHERE PhongID = @PhongID;
    
    RETURN @SoSuatChieu;
END
GO

-- đếm số lượng suất chiếu theo phim
CREATE FUNCTION fn_DemSoSuatChieuPhim (@PhimID INT)
RETURNS INT
AS
BEGIN
    DECLARE @SoSuatChieu INT;
    
    -- Kiểm tra phim có tồn tại không
    IF NOT EXISTS (SELECT 1 FROM Phim WHERE PhimID = @PhimID)
        RETURN -1; -- Trả về -1 nếu phim không tồn tại
    
    SELECT @SoSuatChieu = COUNT(*)
    FROM SuatChieu
    WHERE PhimID = @PhimID;
    
    RETURN @SoSuatChieu;
END
GO

-- TRIGGER
-- theo dõi lịch sử .. Phòng
CREATE TRIGGER TRG_Phong_LichSu
ON Phong
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    -- Ghi lịch sử cho INSERT
    IF EXISTS (SELECT * FROM inserted) AND NOT EXISTS (SELECT * FROM deleted)
    BEGIN
        INSERT INTO LichSuPhong (PhongID, TenPhong, SoGhe, ThaoTac, NguoiThaoTac)
        SELECT 
            i.PhongID, 
            i.TenPhong, 
            i.SoGhe, 
            'INSERT', 
            SUSER_NAME() -- Lấy tên người dùng hệ thống
        FROM inserted i;
    END

    -- Ghi lịch sử cho UPDATE
    IF EXISTS (SELECT * FROM inserted) AND EXISTS (SELECT * FROM deleted)
    BEGIN
        INSERT INTO LichSuPhong (PhongID, TenPhong, SoGhe, ThaoTac, NguoiThaoTac)
        SELECT 
            i.PhongID, 
            i.TenPhong, 
            i.SoGhe, 
            'UPDATE', 
            SUSER_NAME()
        FROM inserted i;
    END

    -- Ghi lịch sử cho DELETE
    IF EXISTS (SELECT * FROM deleted) AND NOT EXISTS (SELECT * FROM inserted)
    BEGIN
        INSERT INTO LichSuPhong (PhongID, TenPhong, SoGhe, ThaoTac, NguoiThaoTac)
        SELECT 
            d.PhongID, 
            d.TenPhong, 
            d.SoGhe, 
            'DELETE', 
            SUSER_NAME()
        FROM deleted d;
    END
END;
GO

-- theo dõi lịch sử của quản lý phim
CREATE TRIGGER TRG_Phim_LichSu
ON Phim
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    -- Ghi lịch sử cho INSERT
    IF EXISTS (SELECT * FROM inserted) AND NOT EXISTS (SELECT * FROM deleted)
    BEGIN
        INSERT INTO LichSuPhim (PhimID, TenPhim, TheLoai, DaoDien, ThoiLuong, MoTa, ThaoTac, NguoiThaoTac)
        SELECT
            i.PhimID,
            i.TenPhim,
            i.TheLoai,
            i.DaoDien,
            i.ThoiLuong,
            i.MoTa,
            'INSERT',
            SUSER_NAME() -- Lấy tên người dùng hệ thống
        FROM inserted i;
    END
    -- Ghi lịch sử cho UPDATE
    IF EXISTS (SELECT * FROM inserted) AND EXISTS (SELECT * FROM deleted)
    BEGIN
        INSERT INTO LichSuPhim (PhimID, TenPhim, TheLoai, DaoDien, ThoiLuong, MoTa, ThaoTac, NguoiThaoTac)
        SELECT
            i.PhimID,
            i.TenPhim,
            i.TheLoai,
            i.DaoDien,
            i.ThoiLuong,
            i.MoTa,
            'UPDATE',
            SUSER_NAME()
        FROM inserted i;
    END
    -- Ghi lịch sử cho DELETE
    IF EXISTS (SELECT * FROM deleted) AND NOT EXISTS (SELECT * FROM inserted)
    BEGIN
        INSERT INTO LichSuPhim (PhimID, TenPhim, TheLoai, DaoDien, ThoiLuong, MoTa, ThaoTac, NguoiThaoTac)
        SELECT
            d.PhimID,
            d.TenPhim,
            d.TheLoai,
            d.DaoDien,
            d.ThoiLuong,
            d.MoTa,
            'DELETE',
            SUSER_NAME()
        FROM deleted d;
    END
END;
GO

-- lịch sử SuatChieu
CREATE TRIGGER TRG_SuatChieu_LichSu
ON SuatChieu
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    -- Ghi lịch sử cho INSERT
    IF EXISTS (SELECT * FROM inserted) AND NOT EXISTS (SELECT * FROM deleted)
    BEGIN
        INSERT INTO LichSuSuatChieu (SuatChieuID, PhimID, PhongID, ThoiGianBatDau, ThoiGianKetThuc, GiaVe, SoGheConLai, ThaoTac, NguoiThaoTac)
        SELECT
            i.SuatChieuID,
            i.PhimID,
            i.PhongID,
            i.ThoiGianBatDau,
            i.ThoiGianKetThuc,
            i.GiaVe,
            i.SoGheConLai,
            'INSERT',
            SUSER_NAME() -- Lấy tên người dùng hệ thống
        FROM inserted i;
    END
    -- Ghi lịch sử cho UPDATE
    IF EXISTS (SELECT * FROM inserted) AND EXISTS (SELECT * FROM deleted)
    BEGIN
        INSERT INTO LichSuSuatChieu (SuatChieuID, PhimID, PhongID, ThoiGianBatDau, ThoiGianKetThuc, GiaVe, SoGheConLai, ThaoTac, NguoiThaoTac)
        SELECT
            i.SuatChieuID,
            i.PhimID,
            i.PhongID,
            i.ThoiGianBatDau,
            i.ThoiGianKetThuc,
            i.GiaVe,
            i.SoGheConLai,
            'UPDATE',
            SUSER_NAME()
        FROM inserted i;
    END
    -- Ghi lịch sử cho DELETE
    IF EXISTS (SELECT * FROM deleted) AND NOT EXISTS (SELECT * FROM inserted)
    BEGIN
        INSERT INTO LichSuSuatChieu (SuatChieuID, PhimID, PhongID, ThoiGianBatDau, ThoiGianKetThuc, GiaVe, SoGheConLai, ThaoTac, NguoiThaoTac)
        SELECT
            d.SuatChieuID,
            d.PhimID,
            d.PhongID,
            d.ThoiGianBatDau,
            d.ThoiGianKetThuc,
            d.GiaVe,
            d.SoGheConLai,
            'DELETE',
            SUSER_NAME()
        FROM deleted d;
    END
END;
GO

-- theo dõi lịch sử .. vé
CREATE TRIGGER TRG_Ve_LichSu
ON Ve
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
   
    -- Ghi lịch sử cho INSERT
    IF EXISTS (SELECT * FROM inserted) AND NOT EXISTS (SELECT * FROM deleted)
    BEGIN
        INSERT INTO LichSuVe (VeID, SuatChieuID, GiaVe02, NgayMua, TenKhachHang, SoDienThoai, ThaoTac, NguoiThaoTac)
        SELECT
            i.VeID,
            i.SuatChieuID,
            i.GiaVe02,
            i.NgayMua,
            i.TenKhachHang,
            i.SoDienThoai,
            'INSERT',
            SUSER_NAME()
        FROM inserted i;
    END
   
    -- Ghi lịch sử cho UPDATE
    IF EXISTS (SELECT * FROM inserted) AND EXISTS (SELECT * FROM deleted)
    BEGIN
        INSERT INTO LichSuVe (VeID, SuatChieuID, GiaVe02, NgayMua, TenKhachHang, SoDienThoai, ThaoTac, NguoiThaoTac)
        SELECT
            i.VeID,
            i.SuatChieuID,
            i.GiaVe02,
            i.NgayMua,
            i.TenKhachHang,
            i.SoDienThoai,
            'UPDATE',
            SUSER_NAME()
        FROM inserted i;
    END
   
    -- Ghi lịch sử cho DELETE
    IF EXISTS (SELECT * FROM deleted) AND NOT EXISTS (SELECT * FROM inserted)
    BEGIN
        INSERT INTO LichSuVe (VeID, SuatChieuID, GiaVe02, NgayMua, TenKhachHang, SoDienThoai, ThaoTac, NguoiThaoTac)
        SELECT
            d.VeID,
            d.SuatChieuID,
            d.GiaVe02,
            d.NgayMua,
            d.TenKhachHang,
            d.SoDienThoai,
            'DELETE',
            CASE
                WHEN EXISTS (
                    SELECT 1
                    FROM SuatChieu sc
                    WHERE sc.SuatChieuID = d.SuatChieuID
                    AND sc.ThoiGianKetThuc < GETDATE()
                ) THEN 'SYSTEM'
                ELSE SUSER_NAME()
            END
        FROM deleted d;
    END
END;
GO

-- VIEW
-- view phòng
CREATE VIEW vw_ThongTinPhong 
AS
SELECT 
    PhongID,
    TenPhong,
    SoGhe
FROM Phong;
GO

CREATE VIEW vw_ThongTinPhim 
AS
SELECT 
    PhimID,
    TenPhim,
    TheLoai,
    DaoDien,
    ThoiLuong,
    MoTa
FROM Phim;
GO

CREATE VIEW vw_ThongTinSuatChieu
AS
SELECT 
    sc.SuatChieuID,
    p.TenPhim,
    ph.TenPhong,
    sc.ThoiGianBatDau,
    sc.ThoiGianKetThuc,
    sc.GiaVe,
    sc.SoGheConLai,
    p.AnhPhim
FROM SuatChieu sc
INNER JOIN Phim p ON sc.PhimID = p.PhimID
INNER JOIN Phong ph ON sc.PhongID = ph.PhongID;
GO

CREATE VIEW vw_ThongTinVe
AS
SELECT 
    v.VeID,
    p.TenPhim,
    ph.TenPhong,
    sc.ThoiGianBatDau,
    v.GiaVe02 AS GiaVe,
    v.NgayMua,
    v.TenKhachHang,
    v.SoDienThoai	
FROM Ve v
INNER JOIN SuatChieu sc ON v.SuatChieuID = sc.SuatChieuID
INNER JOIN Phim p ON sc.PhimID = p.PhimID
INNER JOIN Phong ph ON sc.PhongID = ph.PhongID;
GO

-- Stored Procedure: Tự động xóa suất chiếu đã qua thời gian
CREATE PROCEDURE sp_XoaSuatChieuQuaHan
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Lưu thông tin suất chiếu sẽ bị xóa vào lịch sử trước khi xóa
        INSERT INTO LichSuSuatChieu (SuatChieuID, PhimID, PhongID, ThoiGianBatDau, ThoiGianKetThuc, GiaVe, SoGheConLai, ThaoTac, NguoiThaoTac)
        SELECT sc.SuatChieuID, sc.PhimID, sc.PhongID, sc.ThoiGianBatDau, sc.ThoiGianKetThuc, sc.GiaVe, sc.SoGheConLai, 'DELETE', 'SYSTEM'
        FROM SuatChieu sc
        WHERE sc.ThoiGianBatDau < GETDATE();
        
        -- Xóa các suất chiếu đã qua thời gian bắt đầu
        DELETE FROM SuatChieu 
        WHERE ThoiGianBatDau < GETDATE();
        
        COMMIT TRANSACTION;
        
        -- Trả về số lượng suất chiếu đã xóa
        SELECT @@ROWCOUNT AS SoSuatChieuDaXoa;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        
        -- Log lỗi
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrorSeverity INT = ERROR_SEVERITY();
        DECLARE @ErrorState INT = ERROR_STATE();
        
        RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState);
    END CATCH
END
GO

-- Trigger: Tự động xóa suất chiếu đã qua thời gian khi có thao tác INSERT/UPDATE
CREATE TRIGGER TRG_AutoDeleteExpiredSuatChieu
ON SuatChieu
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Chỉ thực hiện khi có INSERT hoặc UPDATE
    IF EXISTS (SELECT * FROM inserted) OR EXISTS (SELECT * FROM updated)
    BEGIN
        BEGIN TRY
            -- Gọi stored procedure để xóa suất chiếu đã qua thời gian
            EXEC sp_XoaSuatChieuQuaHan;
        END TRY
        BEGIN CATCH
            -- Log lỗi nhưng không rollback transaction chính
            DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
            PRINT 'Lỗi trong TRG_AutoDeleteExpiredSuatChieu: ' + @ErrorMessage;
        END CATCH
    END
END
GO
