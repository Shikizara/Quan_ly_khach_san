using QLKhachSan.BUS;

namespace QLKhachSan.GUI
{
    public partial class frmDangNhap : Form
    {
        private readonly TaiKhoanBUS _bus = new();

        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            try
            {
                var tk = _bus.DangNhap(txtTenDangNhap.Text, txtMatKhau.Text);
                MessageBox.Show($"Xin chào {tk.HoTen} ({tk.VaiTro})", "Đăng nhập thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;   // đóng form, báo cho Program là đã đăng nhập
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không đăng nhập được",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatKhau.Clear();
                txtMatKhau.Focus();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void chkHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = !chkHienMatKhau.Checked;
        }
    }
}