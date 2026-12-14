namespace QLKhachSan.GUI
{
    partial class frmTaiKhoan
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            grpThongTin = new GroupBox();
            lblTenDangNhap = new Label();
            txtTenDangNhap = new TextBox();
            lblNhanVien = new Label();
            cboNhanVien = new ComboBox();
            lblVaiTro = new Label();
            cboVaiTro = new ComboBox();
            chkHoatDong = new CheckBox();
            lblMatKhau = new Label();
            txtMatKhau = new TextBox();
            lblNhapLai = new Label();
            txtNhapLai = new TextBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            btnDatLaiMatKhau = new Button();
            lblTimKiem = new Label();
            txtTimKiem = new TextBox();
            btnTimKiem = new Button();
            dgvTaiKhoan = new DataGridView();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTaiKhoan).BeginInit();
            SuspendLayout();
            // grpThongTin
            grpThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpThongTin.Controls.Add(lblTenDangNhap);
            grpThongTin.Controls.Add(txtTenDangNhap);
            grpThongTin.Controls.Add(lblNhanVien);
            grpThongTin.Controls.Add(cboNhanVien);
            grpThongTin.Controls.Add(lblVaiTro);
            grpThongTin.Controls.Add(cboVaiTro);
            grpThongTin.Controls.Add(chkHoatDong);
            grpThongTin.Controls.Add(lblMatKhau);
            grpThongTin.Controls.Add(txtMatKhau);
            grpThongTin.Controls.Add(lblNhapLai);
            grpThongTin.Controls.Add(txtNhapLai);
            grpThongTin.Controls.Add(btnThem);
            grpThongTin.Controls.Add(btnSua);
            grpThongTin.Controls.Add(btnXoa);
            grpThongTin.Controls.Add(btnLamMoi);
            grpThongTin.Controls.Add(btnDatLaiMatKhau);
            grpThongTin.Location = new Point(12, 12);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(960, 180);
            grpThongTin.TabIndex = 0;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin tài khoản";
            // lblTenDangNhap
            lblTenDangNhap.AutoSize = true;
            lblTenDangNhap.Location = new Point(20, 33);
            lblTenDangNhap.Name = "lblTenDangNhap";
            lblTenDangNhap.Text = "Tên đăng nhập:";
            // txtTenDangNhap
            txtTenDangNhap.Location = new Point(140, 30);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new Size(200, 27);
            txtTenDangNhap.TabIndex = 1;
            txtTenDangNhap.MaxLength = 50;
            // lblNhanVien
            lblNhanVien.AutoSize = true;
            lblNhanVien.Location = new Point(20, 68);
            lblNhanVien.Name = "lblNhanVien";
            lblNhanVien.Text = "Nhân viên:";
            // cboNhanVien
            cboNhanVien.Location = new Point(140, 65);
            cboNhanVien.Name = "cboNhanVien";
            cboNhanVien.Size = new Size(200, 28);
            cboNhanVien.TabIndex = 2;
            cboNhanVien.DropDownStyle = ComboBoxStyle.DropDownList;
            // lblVaiTro
            lblVaiTro.AutoSize = true;
            lblVaiTro.Location = new Point(20, 103);
            lblVaiTro.Name = "lblVaiTro";
            lblVaiTro.Text = "Vai trò:";
            // cboVaiTro
            cboVaiTro.Location = new Point(140, 100);
            cboVaiTro.Name = "cboVaiTro";
            cboVaiTro.Size = new Size(200, 28);
            cboVaiTro.TabIndex = 3;
            cboVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
            // chkHoatDong
            chkHoatDong.Location = new Point(140, 135);
            chkHoatDong.Name = "chkHoatDong";
            chkHoatDong.Size = new Size(200, 27);
            chkHoatDong.TabIndex = 4;
            chkHoatDong.Text = "Đang hoạt động";
            chkHoatDong.UseVisualStyleBackColor = true;
            // lblMatKhau
            lblMatKhau.AutoSize = true;
            lblMatKhau.Location = new Point(380, 33);
            lblMatKhau.Name = "lblMatKhau";
            lblMatKhau.Text = "Mật khẩu:";
            // txtMatKhau
            txtMatKhau.Location = new Point(480, 30);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new Size(200, 27);
            txtMatKhau.TabIndex = 5;
            txtMatKhau.UseSystemPasswordChar = true;
            // lblNhapLai
            lblNhapLai.AutoSize = true;
            lblNhapLai.Location = new Point(380, 68);
            lblNhapLai.Name = "lblNhapLai";
            lblNhapLai.Text = "Nhập lại:";
            // txtNhapLai
            txtNhapLai.Location = new Point(480, 65);
            txtNhapLai.Name = "txtNhapLai";
            txtNhapLai.Size = new Size(200, 27);
            txtNhapLai.TabIndex = 6;
            txtNhapLai.UseSystemPasswordChar = true;
            // btnThem
            btnThem.Location = new Point(740, 30);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(90, 32);
            btnThem.TabIndex = 7;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // btnSua
            btnSua.Location = new Point(840, 30);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(90, 32);
            btnSua.TabIndex = 8;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // btnXoa
            btnXoa.Location = new Point(740, 72);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(90, 32);
            btnXoa.TabIndex = 9;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // btnLamMoi
            btnLamMoi.Location = new Point(840, 72);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(90, 32);
            btnLamMoi.TabIndex = 10;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // btnDatLaiMatKhau
            btnDatLaiMatKhau.Location = new Point(740, 114);
            btnDatLaiMatKhau.Name = "btnDatLaiMatKhau";
            btnDatLaiMatKhau.Size = new Size(90, 32);
            btnDatLaiMatKhau.TabIndex = 11;
            btnDatLaiMatKhau.Text = "Đặt lại MK";
            btnDatLaiMatKhau.UseVisualStyleBackColor = true;
            btnDatLaiMatKhau.Click += btnDatLaiMatKhau_Click;
            // lblTimKiem
            lblTimKiem.AutoSize = true;
            lblTimKiem.Location = new Point(12, 207);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Text = "Tìm kiếm:";
            // txtTimKiem
            txtTimKiem.Location = new Point(95, 204);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.PlaceholderText = "Tên đăng nhập hoặc họ tên...";
            txtTimKiem.Size = new Size(300, 27);
            txtTimKiem.TabIndex = 12;
            txtTimKiem.KeyDown += txtTimKiem_KeyDown;
            // btnTimKiem
            btnTimKiem.Location = new Point(405, 202);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(90, 32);
            btnTimKiem.TabIndex = 13;
            btnTimKiem.Text = "Tìm";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += btnTimKiem_Click;
            // dgvTaiKhoan
            dgvTaiKhoan.AllowUserToAddRows = false;
            dgvTaiKhoan.AllowUserToDeleteRows = false;
            dgvTaiKhoan.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTaiKhoan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTaiKhoan.BackgroundColor = SystemColors.Window;
            dgvTaiKhoan.Location = new Point(12, 245);
            dgvTaiKhoan.MultiSelect = false;
            dgvTaiKhoan.Name = "dgvTaiKhoan";
            dgvTaiKhoan.ReadOnly = true;
            dgvTaiKhoan.RowHeadersVisible = false;
            dgvTaiKhoan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTaiKhoan.Size = new Size(960, 390);
            dgvTaiKhoan.TabIndex = 14;
            dgvTaiKhoan.CellClick += dgvTaiKhoan_CellClick;
            // frmTaiKhoan
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 650);
            Controls.Add(dgvTaiKhoan);
            Controls.Add(btnTimKiem);
            Controls.Add(txtTimKiem);
            Controls.Add(lblTimKiem);
            Controls.Add(grpThongTin);
            Name = "frmTaiKhoan";
            Text = "Quản lý tài khoản";
            Load += frmTaiKhoan_Load;
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTaiKhoan).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpThongTin;
        private Label lblTenDangNhap;
        private TextBox txtTenDangNhap;
        private Label lblNhanVien;
        private ComboBox cboNhanVien;
        private Label lblVaiTro;
        private ComboBox cboVaiTro;
        private CheckBox chkHoatDong;
        private Label lblMatKhau;
        private TextBox txtMatKhau;
        private Label lblNhapLai;
        private TextBox txtNhapLai;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private Button btnDatLaiMatKhau;
        private Label lblTimKiem;
        private TextBox txtTimKiem;
        private Button btnTimKiem;
        private DataGridView dgvTaiKhoan;
    }
}