/*
  RBAC setup for PROJECT_HQTCSDL following the sample style (roles + GRANTs + triggers + login func)
  Run this script in the PROJECT_HQTCSDL database after core objects are created.
*/

USE PROJECT_HQTCSDL;
GO

/* 1) Create roles if not exist */
IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE type = 'R' AND name = N'QuanLy')
    CREATE ROLE [QuanLy];
IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE type = 'R' AND name = N'NhanVien')
    CREATE ROLE [NhanVien];
GO

/* 2) NhanVien: chỉ bán vé + tra cứu (REVOKE trước, rồi GRANT tối thiểu) */
-- REVOKE các proc quản trị
IF OBJECT_ID('dbo.ThemPhim', 'P') IS NOT NULL REVOKE EXECUTE ON [dbo].[ThemPhim] FROM [NhanVien];
IF OBJECT_ID('dbo.XoaPhim', 'P') IS NOT NULL REVOKE EXECUTE ON [dbo].[XoaPhim] FROM [NhanVien];
IF OBJECT_ID('dbo.SuaPhim', 'P') IS NOT NULL REVOKE EXECUTE ON [dbo].[SuaPhim] FROM [NhanVien];

IF OBJECT_ID('dbo.ThemPhong', 'P') IS NOT NULL REVOKE EXECUTE ON [dbo].[ThemPhong] FROM [NhanVien];
IF OBJECT_ID('dbo.XoaPhong', 'P') IS NOT NULL REVOKE EXECUTE ON [dbo].[XoaPhong] FROM [NhanVien];
IF OBJECT_ID('dbo.SuaPhong', 'P') IS NOT NULL REVOKE EXECUTE ON [dbo].[SuaPhong] FROM [NhanVien];

IF OBJECT_ID('dbo.ThemSuatChieu', 'P') IS NOT NULL REVOKE EXECUTE ON [dbo].[ThemSuatChieu] FROM [NhanVien];
IF OBJECT_ID('dbo.XoaSuatChieu', 'P') IS NOT NULL REVOKE EXECUTE ON [dbo].[XoaSuatChieu] FROM [NhanVien];
IF OBJECT_ID('dbo.SuaSuatChieu', 'P') IS NOT NULL REVOKE EXECUTE ON [dbo].[SuaSuatChieu] FROM [NhanVien];

IF OBJECT_ID('dbo.XoaVeQuaHan', 'P') IS NOT NULL REVOKE EXECUTE ON [dbo].[XoaVeQuaHan] FROM [NhanVien];

-- GRANT duy nhất proc bán vé
IF OBJECT_ID('dbo.ThemVe', 'P') IS NOT NULL GRANT EXECUTE ON [dbo].[ThemVe] TO [NhanVien];

-- GRANT tra cứu: TVF và scalar function
IF OBJECT_ID('dbo.fn_LayPhongTrong', 'IF') IS NOT NULL GRANT SELECT ON [dbo].[fn_LayPhongTrong] TO [NhanVien];
IF OBJECT_ID('dbo.fn_LayLichChieuTheoPhim', 'IF') IS NOT NULL GRANT SELECT ON [dbo].[fn_LayLichChieuTheoPhim] TO [NhanVien];
IF OBJECT_ID('dbo.fn_LayLichChieuTheoPhong', 'IF') IS NOT NULL GRANT SELECT ON [dbo].[fn_LayLichChieuTheoPhong] TO [NhanVien];
IF OBJECT_ID('dbo.fn_LayLichChieuTheoKhoangThoiGian', 'IF') IS NOT NULL GRANT SELECT ON [dbo].[fn_LayLichChieuTheoKhoangThoiGian] TO [NhanVien];
IF OBJECT_ID('dbo.fn_DemSoSuatChieuTheoKhoangThoiGian', 'FN') IS NOT NULL GRANT EXECUTE ON [dbo].[fn_DemSoSuatChieuTheoKhoangThoiGian] TO [NhanVien];
IF OBJECT_ID('dbo.fn_DemSoSuatChieuPhong', 'FN') IS NOT NULL GRANT EXECUTE ON [dbo].[fn_DemSoSuatChieuPhong] TO [NhanVien];
IF OBJECT_ID('dbo.fn_DemSoSuatChieuPhim', 'FN') IS NOT NULL GRANT EXECUTE ON [dbo].[fn_DemSoSuatChieuPhim] TO [NhanVien];

-- GRANT tất cả các VIEW để xem danh mục/lịch/ve
IF OBJECT_ID('dbo.vw_ThongTinPhong', 'V') IS NOT NULL GRANT SELECT ON [dbo].[vw_ThongTinPhong] TO [NhanVien];
IF OBJECT_ID('dbo.vw_ThongTinPhim', 'V') IS NOT NULL GRANT SELECT ON [dbo].[vw_ThongTinPhim] TO [NhanVien];
IF OBJECT_ID('dbo.vw_ThongTinSuatChieu', 'V') IS NOT NULL GRANT SELECT ON [dbo].[vw_ThongTinSuatChieu] TO [NhanVien];
IF OBJECT_ID('dbo.vw_ThongTinVe', 'V') IS NOT NULL GRANT SELECT ON [dbo].[vw_ThongTinVe] TO [NhanVien];
GO

/* 3) Grant permissions to role QuanLy (superset of NhanVien) */
IF OBJECT_ID('dbo.ThemPhim', 'P') IS NOT NULL GRANT EXECUTE ON [dbo].[ThemPhim] TO [QuanLy];
IF OBJECT_ID('dbo.XoaPhim', 'P') IS NOT NULL GRANT EXECUTE ON [dbo].[XoaPhim] TO [QuanLy];
IF OBJECT_ID('dbo.SuaPhim', 'P') IS NOT NULL GRANT EXECUTE ON [dbo].[SuaPhim] TO [QuanLy];

IF OBJECT_ID('dbo.ThemPhong', 'P') IS NOT NULL GRANT EXECUTE ON [dbo].[ThemPhong] TO [QuanLy];
IF OBJECT_ID('dbo.XoaPhong', 'P') IS NOT NULL GRANT EXECUTE ON [dbo].[XoaPhong] TO [QuanLy];
IF OBJECT_ID('dbo.SuaPhong', 'P') IS NOT NULL GRANT EXECUTE ON [dbo].[SuaPhong] TO [QuanLy];

IF OBJECT_ID('dbo.ThemSuatChieu', 'P') IS NOT NULL GRANT EXECUTE ON [dbo].[ThemSuatChieu] TO [QuanLy];
IF OBJECT_ID('dbo.XoaSuatChieu', 'P') IS NOT NULL GRANT EXECUTE ON [dbo].[XoaSuatChieu] TO [QuanLy];
IF OBJECT_ID('dbo.SuaSuatChieu', 'P') IS NOT NULL GRANT EXECUTE ON [dbo].[SuaSuatChieu] TO [QuanLy];

IF OBJECT_ID('dbo.ThemVe', 'P') IS NOT NULL GRANT EXECUTE ON [dbo].[ThemVe] TO [QuanLy];
IF OBJECT_ID('dbo.XoaVeQuaHan', 'P') IS NOT NULL GRANT EXECUTE ON [dbo].[XoaVeQuaHan] TO [QuanLy];

IF OBJECT_ID('dbo.fn_LayPhongTrong', 'IF') IS NOT NULL GRANT SELECT ON [dbo].[fn_LayPhongTrong] TO [QuanLy];
IF OBJECT_ID('dbo.fn_LayLichChieuTheoPhim', 'IF') IS NOT NULL GRANT SELECT ON [dbo].[fn_LayLichChieuTheoPhim] TO [QuanLy];
IF OBJECT_ID('dbo.fn_LayLichChieuTheoPhong', 'IF') IS NOT NULL GRANT SELECT ON [dbo].[fn_LayLichChieuTheoPhong] TO [QuanLy];
IF OBJECT_ID('dbo.fn_LayLichChieuTheoKhoangThoiGian', 'IF') IS NOT NULL GRANT SELECT ON [dbo].[fn_LayLichChieuTheoKhoangThoiGian] TO [QuanLy];
IF OBJECT_ID('dbo.fn_DemSoSuatChieuTheoKhoangThoiGian', 'FN') IS NOT NULL GRANT EXECUTE ON [dbo].[fn_DemSoSuatChieuTheoKhoangThoiGian] TO [QuanLy];
IF OBJECT_ID('dbo.fn_DemSoSuatChieuPhong', 'FN') IS NOT NULL GRANT EXECUTE ON [dbo].[fn_DemSoSuatChieuPhong] TO [QuanLy];
IF OBJECT_ID('dbo.fn_DemSoSuatChieuPhim', 'FN') IS NOT NULL GRANT EXECUTE ON [dbo].[fn_DemSoSuatChieuPhim] TO [QuanLy];

IF OBJECT_ID('dbo.vw_ThongTinPhong', 'V') IS NOT NULL GRANT SELECT ON [dbo].[vw_ThongTinPhong] TO [QuanLy];
IF OBJECT_ID('dbo.vw_ThongTinPhim', 'V') IS NOT NULL GRANT SELECT ON [dbo].[vw_ThongTinPhim] TO [QuanLy];
IF OBJECT_ID('dbo.vw_ThongTinSuatChieu', 'V') IS NOT NULL GRANT SELECT ON [dbo].[vw_ThongTinSuatChieu] TO [QuanLy];
IF OBJECT_ID('dbo.vw_ThongTinVe', 'V') IS NOT NULL GRANT SELECT ON [dbo].[vw_ThongTinVe] TO [QuanLy];
GO

/* 4) Optional direct table grants (keep minimal; business writes via procs) */
IF OBJECT_ID('dbo.TaiKhoan', 'U') IS NOT NULL GRANT SELECT ON dbo.TaiKhoan TO [NhanVien];
IF OBJECT_ID('dbo.Ve', 'U') IS NOT NULL GRANT SELECT, INSERT, UPDATE ON dbo.Ve TO [NhanVien];
IF OBJECT_ID('dbo.SuatChieu', 'U') IS NOT NULL GRANT SELECT ON dbo.SuatChieu TO [NhanVien];
IF OBJECT_ID('dbo.Phim', 'U') IS NOT NULL GRANT SELECT ON dbo.Phim TO [NhanVien];
IF OBJECT_ID('dbo.Phong', 'U') IS NOT NULL GRANT SELECT ON dbo.Phong TO [NhanVien];

-- Direct table grants for QuanLy (broader access)
IF OBJECT_ID('dbo.TaiKhoan', 'U') IS NOT NULL GRANT SELECT, INSERT, UPDATE, DELETE ON dbo.TaiKhoan TO [QuanLy];
IF OBJECT_ID('dbo.Phim', 'U') IS NOT NULL GRANT SELECT, INSERT, UPDATE, DELETE ON dbo.Phim TO [QuanLy];
IF OBJECT_ID('dbo.Phong', 'U') IS NOT NULL GRANT SELECT, INSERT, UPDATE, DELETE ON dbo.Phong TO [QuanLy];
IF OBJECT_ID('dbo.SuatChieu', 'U') IS NOT NULL GRANT SELECT, INSERT, UPDATE, DELETE ON dbo.SuatChieu TO [QuanLy];
IF OBJECT_ID('dbo.Ve', 'U') IS NOT NULL GRANT SELECT, INSERT, UPDATE, DELETE ON dbo.Ve TO [QuanLy];
GO

/* 5) Trigger to create SQL Login/User and add to role upon TaiKhoan insert */
IF OBJECT_ID('dbo.trg_CreateSQLAccount', 'TR') IS NOT NULL DROP TRIGGER dbo.trg_CreateSQLAccount;
GO
CREATE TRIGGER [dbo].[trg_CreateSQLAccount]
ON [dbo].[TaiKhoan]
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @username NVARCHAR(50), @password NVARCHAR(50), @loainguoidung NVARCHAR(50);
    SELECT TOP 1 @username = i.Username, @password = i.Password, @loainguoidung = i.LoaiNguoiDung FROM inserted i;

    DECLARE @sql NVARCHAR(MAX);
    -- Create LOGIN
    SET @sql = N'CREATE LOGIN [' + REPLACE(@username, ']',']]') + N'] WITH PASSWORD = ''' + REPLACE(@password, '''', '''''') + N''', DEFAULT_DATABASE = [PROJECT_HQTCSDL], CHECK_EXPIRATION = OFF, CHECK_POLICY = OFF';
    EXEC(@sql);
    -- Create USER in current DB
    SET @sql = N'CREATE USER [' + REPLACE(@username, ']',']]') + N'] FOR LOGIN [' + REPLACE(@username, ']',']]') + N']';
    EXEC(@sql);
    -- Map application role to DB role (only 2 roles: QuanLy, NhanVien)
    DECLARE @roleName NVARCHAR(50) = CASE WHEN @loainguoidung = N'QuanLy' THEN N'QuanLy' ELSE N'NhanVien' END;
    SET @sql = N'ALTER ROLE [' + @roleName + N'] ADD MEMBER [' + REPLACE(@username, ']',']]') + N']';
    EXEC(@sql);
END;
GO

/* 6) Trigger to drop SQL User/Login upon TaiKhoan delete */
IF OBJECT_ID('dbo.trg_DeleteSQLAccount', 'TR') IS NOT NULL DROP TRIGGER dbo.trg_DeleteSQLAccount;
GO
CREATE TRIGGER [dbo].[trg_DeleteSQLAccount]
ON [dbo].[TaiKhoan]
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @username NVARCHAR(50);
    SELECT TOP 1 @username = d.Username FROM deleted d;

    DECLARE @SessionID INT, @sql NVARCHAR(MAX);
    SELECT @SessionID = session_id FROM sys.dm_exec_sessions WHERE login_name = @username;
    IF @SessionID IS NOT NULL
    BEGIN
        SET @sql = N'KILL ' + CONVERT(NVARCHAR(20), @SessionID);
        EXEC(@sql);
    END

    BEGIN TRY
        SET @sql = N'DROP USER [' + REPLACE(@username, ']',']]') + N']';
        EXEC(@sql);
        SET @sql = N'DROP LOGIN [' + REPLACE(@username, ']',']]') + N']';
        EXEC(@sql);
    END TRY
    BEGIN CATCH
        DECLARE @err NVARCHAR(MAX) = N'Lỗi khi xóa tài khoản: ' + ERROR_MESSAGE();
        RAISERROR(@err, 16, 1);
    END CATCH
END;
GO

/* 7) Login function returning DB role name of the user */
IF OBJECT_ID('dbo.fn_LoginAndGetRole', 'FN') IS NOT NULL DROP FUNCTION dbo.fn_LoginAndGetRole;
GO
CREATE FUNCTION [dbo].[fn_LoginAndGetRole]
(
    @username NVARCHAR(50),
    @password NVARCHAR(50)
)
RETURNS NVARCHAR(50)
AS
BEGIN
    DECLARE @role NVARCHAR(50);
    DECLARE @isValid BIT = 0;

    IF EXISTS (
        SELECT 1
        FROM dbo.TaiKhoan
        WHERE Username = @username AND Password = @password
    )
        SET @isValid = 1;

    IF @isValid = 1
    BEGIN
        SELECT TOP 1 @role = dp.name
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


