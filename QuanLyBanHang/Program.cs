namespace QuanLyBanHang
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            // Application.Run(new frmLoaiSanPham());
            //Application.Run(new frmSanPham());
            //Application.Run(new frmHangSanXuat());
            //Application.Run(new frmNhanVien());
             Application.Run(new frmKhachHang());
           // Application.Run(new frmHoaDon());
            //Application.Run(new frmHoaDon_ChiTiet());
        }
    }
}