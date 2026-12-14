namespace QLKhachSan.GUI
{
    partial class frmNhanVien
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
            lblMaNV = new Label();
            txtMaNV = new TextBox();
            lblHoTen = new Label();
            txtHoTen = new TextBox();
            lblGioiTinh = new Label();
            cboGioiTinh = new ComboBox();
            lblNgaySinh = new Label();
            dtpNgaySinh = new DateTimePicker();
            lblCCCD = new Label();
            txtCCCD = new TextBox();
            lblSDT = new Label();
            txtSDT = new TextBox();
            lblChucVu = new Label();
            cboChucVu = new ComboBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            lblTimKiem = new Label();
            txtTimKiem = new TextBox();
            btnTimKiem = new Button();
            dgvNhanVien = new DataGridView();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).BeginInit();
            SuspendLayout();
            // grpThongTin
            grpThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpThongTin.Controls.Add(lblMaNV);
            grpThongTin.Controls.Add(txtMaNV);
            grpThongTin.Controls.Add(lblHoTen);
            grpThongTin.Controls.Add(txtHoTen);
            grpThongTin.Controls.Add(lblGioiTinh);
            grpThongTin.Controls.Add(cboGioiTinh);
            grpThongTin.Controls.Add(lblNgaySinh);
            grpThongTin.Controls.Add(dtpNgaySinh);
            grpThongTin.Controls.Add(lblCCCD);
            grpThongTin.Controls.Add(txtCCCD);
            grpThongTin.Controls.Add(lblSDT);
            grpThongTin.Controls.Add(txtSDT);
            grpThongTin.Controls.Add(lblChucVu);
            grpThongTin.Controls.Add(cboChucVu);
            grpThongTin.Controls.Add(btnThem);
            grpThongTin.Controls.Add(btnSua);
            grpThongTin.Controls.Add(btnXoa);
            grpThongTin.Controls.Add(btnLamMoi);
            grpThongTin.Location = new Point(12, 12);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(960, 180);
            grpThongTin.TabIndex = 0;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin nhân viên";
            // lblMaNV
            lblMaNV.AutoSize = true;
            lblMaNV.Location = new Point(20, 33);
            lblMaNV.Name = "lblMaNV";
            lblMaNV.Text = "Mã NV:";
            // txtMaNV
            txtMaNV.Location = new Point(120, 30);
            txtMaNV.Name = "txtMaNV";
            txtMaNV.Size = new Size(100, 27);
            txtMaNV.TabIndex = 1;
            txtMaNV.ReadOnly = true;
            txtMaNV.TabStop = false;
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
            // lblNgaySinh
            lblNgaySinh.AutoSize = true;
            lblNgaySinh.Location = new Point(20, 138);
            lblNgaySinh.Name = "lblNgaySinh";
            lblNgaySinh.Text = "Ngày sinh:";
            // dtpNgaySinh
            dtpNgaySinh.Location = new Point(120, 135);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(200, 27);
            dtpNgaySinh.TabIndex = 4;
            dtpNgaySinh.Format = DateTimePickerFormat.Short;
            dtpNgaySinh.ShowCheckBox = true;
            // lblCCCD
            lblCCCD.AutoSize = true;
            lblCCCD.Location = new Point(350, 33);
            lblCCCD.Name = "lblCCCD";
            lblCCCD.Text = "CCCD:";
            // txtCCCD
            txtCCCD.Location = new Point(450, 30);
            txtCCCD.Name = "txtCCCD";
            txtCCCD.Size = new Size(200, 27);
            txtCCCD.TabIndex = 5;
            txtCCCD.MaxLength = 12;
            // lblSDT
            lblSDT.AutoSize = true;
            lblSDT.Location = new Point(350, 68);
            lblSDT.Name = "lblSDT";
            lblSDT.Text = "SĐT:";
            // txtSDT
            txtSDT.Location = new Point(450, 65);
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(200, 27);
            txtSDT.TabIndex = 6;
            txtSDT.MaxLength = 15;
            // lblChucVu
            lblChucVu.AutoSize = true;
            lblChucVu.Location = new Point(350, 103);
            lblChucVu.Name = "lblChucVu";
            lblChucVu.Text = "Chức vụ:";
            // cboChucVu
            cboChucVu.Location = new Point(450, 100);
            cboChucVu.Name = "cboChucVu";
            cboChucVu.Size = new Size(200, 28);
            cboChucVu.TabIndex = 7;
            // btnThem
            btnThem.Location = new Point(740, 30);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(90, 32);
            btnThem.TabIndex = 8;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // btnSua
            btnSua.Location = new Point(840, 30);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(90, 32);
            btnSua.TabIndex = 9;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // btnXoa
            btnXoa.Location = new Point(740, 72);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(90, 32);
            btnXoa.TabIndex = 10;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // btnLamMoi
            btnLamMoi.Location = new Point(840, 72);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(90, 32);
            btnLamMoi.TabIndex = 11;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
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
            // dgvNhanVien
            dgvNhanVien.AllowUserToAddRows = false;
            dgvNhanVien.AllowUserToDeleteRows = false;
            dgvNhanVien.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNhanVien.BackgroundColor = SystemColors.Window;
            dgvNhanVien.Location = new Point(12, 245);
            dgvNhanVien.MultiSelect = false;
            dgvNhanVien.Name = "dgvNhanVien";
            dgvNhanVien.ReadOnly = true;
            dgvNhanVien.RowHeadersVisible = false;
            dgvNhanVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNhanVien.Size = new Size(960, 390);
            dgvNhanVien.TabIndex = 14;
            dgvNhanVien.CellClick += dgvNhanVien_CellClick;
            // frmNhanVien
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 650);
            Controls.Add(dgvNhanVien);
            Controls.Add(btnTimKiem);
            Controls.Add(txtTimKiem);
            Controls.Add(lblTimKiem);
            Controls.Add(grpThongTin);
            Name = "frmNhanVien";
            Text = "Quản lý nhân viên";
            Load += frmNhanVien_Load;
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpThongTin;
        private Label lblMaNV;
        private TextBox txtMaNV;
        private Label lblHoTen;
        private TextBox txtHoTen;
        private Label lblGioiTinh;
        private ComboBox cboGioiTinh;
        private Label lblNgaySinh;
        private DateTimePicker dtpNgaySinh;
        private Label lblCCCD;
        private TextBox txtCCCD;
        private Label lblSDT;
        private TextBox txtSDT;
        private Label lblChucVu;
        private ComboBox cboChucVu;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private Label lblTimKiem;
        private TextBox txtTimKiem;
        private Button btnTimKiem;
        private DataGridView dgvNhanVien;
    }
}