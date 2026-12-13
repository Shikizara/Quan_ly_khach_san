namespace QLKhachSan.GUI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            using (var dangNhap = new frmDangNhap())
            {
                // Đăng nhập thất bại hoặc bấm Thoát thì kết thúc chương trình
                if (dangNhap.ShowDialog() != DialogResult.OK)
                    return;
            }

            Application.Run(new Form1());   // tạm thời; bước sau đổi thành frmMain
        }
    }
}