namespace CinemaManagementSystem
{
    public static class SessionContext
    {
        public static string CurrentUsername { get; set; }
        public static string CurrentRole { get; set; }

        public static bool IsQuanLy => string.Equals(CurrentRole, "QuanLy");
        public static bool IsNhanVien => string.Equals(CurrentRole, "NhanVien");
    }
}












