namespace QLKhachSan.GUI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Lặp lại để sau khi Đăng xuất thì quay về màn hình đăng nhập
            while (true)
            {
                using (var dangNhap = new frmDangNhap())
                {
                    if (dangNhap.ShowDialog() != DialogResult.OK)
                        return;   // bấm Thoát ở màn hình đăng nhập
                }

                using var main = new frmMain();
                Application.Run(main);

                if (!main.DangXuat)
                    return;       // đóng form chính (không phải đăng xuất) thì thoát hẳn
            }
        }
    }
}