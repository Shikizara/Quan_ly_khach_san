using QLKhachSan.BUS;

namespace QLKhachSan.GUI
{
    public partial class frmDoiMatKhau : Form
    {
        private readonly TaiKhoanBUS _bus = new();

        public frmDoiMatKhau()
        {
            InitializeComponent();
        }

        private void btnDoi_Click(object sender, EventArgs e)
        {
            try
            {
                _bus.DoiMatKhau(txtMatKhauCu.Text, txtMatKhauMoi.Text, txtNhapLai.Text);
                MessageBox.Show("Đổi mật khẩu thành công.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không đổi được mật khẩu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void chkHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            bool an = !chkHienMatKhau.Checked;
            txtMatKhauCu.UseSystemPasswordChar = an;
            txtMatKhauMoi.UseSystemPasswordChar = an;
            txtNhapLai.UseSystemPasswordChar = an;
        }
    }
}