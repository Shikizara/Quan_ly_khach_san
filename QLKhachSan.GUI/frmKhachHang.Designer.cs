namespace QLKhachSan.GUI
{
    partial class frmKhachHang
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
            lblMaKH = new Label();
            txtMaKH = new TextBox();
            lblHoTen = new Label();
            txtHoTen = new TextBox();
            lblGioiTinh = new Label();
            cboGioiTinh = new ComboBox();
            lblCCCD = new Label();
            txtCCCD = new TextBox();
            lblSDT = new Label();
            txtSDT = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblDiaChi = new Label();
            txtDiaChi = new TextBox();
            lblQuocTich = new Label();
            txtQuocTich = new TextBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            btnLichSu = new Button();
            lblTimKiem = new Label();
            txtTimKiem = new TextBox();
            btnTimKiem = new Button();
            dgvKhachHang = new DataGridView();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKhachHang).BeginInit();
            SuspendLayout();
            // grpThongTin
            grpThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpThongTin.Controls.Add(lblMaKH);
            grpThongTin.Controls.Add(txtMaKH);
            grpThongTin.Controls.Add(lblHoTen);
            grpThongTin.Controls.Add(txtHoTen);
            grpThongTin.Controls.Add(lblGioiTinh);
            grpThongTin.Controls.Add(cboGioiTinh);
            grpThongTin.Controls.Add(lblCCCD);
            grpThongTin.Controls.Add(txtCCCD);
            grpThongTin.Controls.Add(lblSDT);
            grpThongTin.Controls.Add(txtSDT);
            grpThongTin.Controls.Add(lblEmail);
            grpThongTin.Controls.Add(txtEmail);
            grpThongTin.Controls.Add(lblDiaChi);
            grpThongTin.Controls.Add(txtDiaChi);
            grpThongTin.Controls.Add(lblQuocTich);
            grpThongTin.Controls.Add(txtQuocTich);
            grpThongTin.Controls.Add(btnThem);
            grpThongTin.Controls.Add(btnSua);
            grpThongTin.Controls.Add(btnXoa);
            grpThongTin.Controls.Add(btnLamMoi);
            grpThongTin.Controls.Add(btnLichSu);
            grpThongTin.Location = new Point(12, 12);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(960, 180);
            grpThongTin.TabIndex = 0;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin khách hàng";
            // lblMaKH
            lblMaKH.AutoSize = true;
            lblMaKH.Location = new Point(20, 33);
            lblMaKH.Name = "lblMaKH";
            lblMaKH.Text = "Mã KH:";
            // txtMaKH
            txtMaKH.Location = new Point(120, 30);
            txtMaKH.Name = "txtMaKH";
            txtMaKH.Size = new Size(100, 27);
            txtMaKH.TabIndex = 1;
            txtMaKH.ReadOnly = true;
            txtMaKH.TabStop = false;
            // lblHoTen
            lblHoTen.AutoSize = true;
            lblHoTen.Location = new Point(20, 68);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Text = "Họ tên:";
            // txtHoTen
            txtHoTen.Location = new Point(120, 65);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(200, 27);
            txtHoTen.TabIndex = 2;
            txtHoTen.MaxLength = 100;
            // lblGioiTinh
            lblGioiTinh.AutoSize = true;
            lblGioiTinh.Location = new Point(20, 103);
            lblGioiTinh.Name = "lblGioiTinh";
            lblGioiTinh.Text = "Giới tính:";
            // cboGioiTinh
            cboGioiTinh.Location = new Point(120, 100);
            cboGioiTinh.Name = "cboGioiTinh";
            cboGioiTinh.Size = new Size(100, 28);
            cboGioiTinh.TabIndex = 3;
            cboGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            // lblCCCD
            lblCCCD.AutoSize = true;
            lblCCCD.Location = new Point(20, 138);
            lblCCCD.Name = "lblCCCD";
            lblCCCD.Text = "CCCD/Hộ chiếu:";
            // txtCCCD
            txtCCCD.Location = new Point(120, 135);
            txtCCCD.Name = "txtCCCD";
            txtCCCD.Size = new Size(200, 27);
            txtCCCD.TabIndex = 4;
            txtCCCD.MaxLength = 20;
            // lblSDT
            lblSDT.AutoSize = true;
            lblSDT.Location = new Point(350, 33);
            lblSDT.Name = "lblSDT";
            lblSDT.Text = "SĐT:";
            // txtSDT
            txtSDT.Location = new Point(450, 30);
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(200, 27);
            txtSDT.TabIndex = 5;
            txtSDT.MaxLength = 15;
            // lblEmail
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(350, 68);
            lblEmail.Name = "lblEmail";
            lblEmail.Text = "Email:";
            // txtEmail
            txtEmail.Location = new Point(450, 65);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(200, 27);
            txtEmail.TabIndex = 6;
            txtEmail.MaxLength = 100;
            // lblDiaChi
            lblDiaChi.AutoSize = true;
            lblDiaChi.Location = new Point(350, 103);
            lblDiaChi.Name = "lblDiaChi";
            lblDiaChi.Text = "Địa chỉ:";
            // txtDiaChi
            txtDiaChi.Location = new Point(450, 100);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(250, 27);
            txtDiaChi.TabIndex = 7;
            txtDiaChi.MaxLength = 255;
            // lblQuocTich
            lblQuocTich.AutoSize = true;
            lblQuocTich.Location = new Point(350, 138);
            lblQuocTich.Name = "lblQuocTich";
            lblQuocTich.Text = "Quốc tịch:";
            // txtQuocTich
            txtQuocTich.Location = new Point(450, 135);
            txtQuocTich.Name = "txtQuocTich";
            txtQuocTich.Size = new Size(200, 27);
            txtQuocTich.TabIndex = 8;
            txtQuocTich.MaxLength = 50;
            // btnThem
            btnThem.Location = new Point(740, 30);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(90, 32);
            btnThem.TabIndex = 9;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // btnSua
            btnSua.Location = new Point(840, 30);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(90, 32);
            btnSua.TabIndex = 10;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // btnXoa
            btnXoa.Location = new Point(740, 72);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(90, 32);
            btnXoa.TabIndex = 11;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // btnLamMoi
            btnLamMoi.Location = new Point(840, 72);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(90, 32);
            btnLamMoi.TabIndex = 12;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // btnLichSu
            btnLichSu.Location = new Point(740, 114);
            btnLichSu.Name = "btnLichSu";
            btnLichSu.Size = new Size(90, 32);
            btnLichSu.TabIndex = 13;
            btnLichSu.Text = "Lịch sử";
            btnLichSu.UseVisualStyleBackColor = true;
            btnLichSu.Click += btnLichSu_Click;
            // lblTimKiem
            lblTimKiem.AutoSize = true;
            lblTimKiem.Location = new Point(12, 207);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Text = "Tìm kiếm:";
            // txtTimKiem
            txtTimKiem.Location = new Point(95, 204);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.PlaceholderText = "Tên, CCCD hoặc SĐT...";
            txtTimKiem.Size = new Size(300, 27);
            txtTimKiem.TabIndex = 14;
            txtTimKiem.KeyDown += txtTimKiem_KeyDown;
            // btnTimKiem
            btnTimKiem.Location = new Point(405, 202);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(90, 32);
            btnTimKiem.TabIndex = 15;
            btnTimKiem.Text = "Tìm";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += btnTimKiem_Click;
            // dgvKhachHang
            dgvKhachHang.AllowUserToAddRows = false;
            dgvKhachHang.AllowUserToDeleteRows = false;
            dgvKhachHang.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvKhachHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKhachHang.BackgroundColor = SystemColors.Window;
            dgvKhachHang.Location = new Point(12, 245);
            dgvKhachHang.MultiSelect = false;
            dgvKhachHang.Name = "dgvKhachHang";
            dgvKhachHang.ReadOnly = true;
            dgvKhachHang.RowHeadersVisible = false;
            dgvKhachHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKhachHang.Size = new Size(960, 390);
            dgvKhachHang.TabIndex = 16;
            dgvKhachHang.CellClick += dgvKhachHang_CellClick;
            // frmKhachHang
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 650);
            Controls.Add(dgvKhachHang);
            Controls.Add(btnTimKiem);
            Controls.Add(txtTimKiem);
            Controls.Add(lblTimKiem);
            Controls.Add(grpThongTin);
            Name = "frmKhachHang";
            Text = "Quản lý khách hàng";
            Load += frmKhachHang_Load;
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKhachHang).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpThongTin;
        private Label lblMaKH;
        private TextBox txtMaKH;
        private Label lblHoTen;
        private TextBox txtHoTen;
        private Label lblGioiTinh;
        private ComboBox cboGioiTinh;
        private Label lblCCCD;
        private TextBox txtCCCD;
        private Label lblSDT;
        private TextBox txtSDT;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblDiaChi;
        private TextBox txtDiaChi;
        private Label lblQuocTich;
        private TextBox txtQuocTich;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private Button btnLichSu;
        private Label lblTimKiem;
        private TextBox txtTimKiem;
        private Button btnTimKiem;
        private DataGridView dgvKhachHang;
    }
}