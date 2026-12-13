namespace QLKhachSan.GUI
{
    partial class frmDichVu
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
            lblMaDV = new Label();
            txtMaDV = new TextBox();
            lblTenDV = new Label();
            txtTenDV = new TextBox();
            lblDonViTinh = new Label();
            txtDonViTinh = new TextBox();
            lblDonGia = new Label();
            nudDonGia = new NumericUpDown();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            lblTimKiem = new Label();
            txtTimKiem = new TextBox();
            btnTimKiem = new Button();
            dgvDichVu = new DataGridView();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudDonGia).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDichVu).BeginInit();
            SuspendLayout();
            // grpThongTin
            grpThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpThongTin.Controls.Add(lblMaDV);
            grpThongTin.Controls.Add(txtMaDV);
            grpThongTin.Controls.Add(lblTenDV);
            grpThongTin.Controls.Add(txtTenDV);
            grpThongTin.Controls.Add(lblDonViTinh);
            grpThongTin.Controls.Add(txtDonViTinh);
            grpThongTin.Controls.Add(lblDonGia);
            grpThongTin.Controls.Add(nudDonGia);
            grpThongTin.Controls.Add(btnThem);
            grpThongTin.Controls.Add(btnSua);
            grpThongTin.Controls.Add(btnXoa);
            grpThongTin.Controls.Add(btnLamMoi);
            grpThongTin.Location = new Point(12, 12);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(960, 170);
            grpThongTin.TabIndex = 0;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin dịch vụ";
            // lblMaDV
            lblMaDV.AutoSize = true;
            lblMaDV.Location = new Point(20, 35);
            lblMaDV.Name = "lblMaDV";
            lblMaDV.Text = "Mã dịch vụ:";
            // txtMaDV
            txtMaDV.Location = new Point(140, 32);
            txtMaDV.Name = "txtMaDV";
            txtMaDV.ReadOnly = true;
            txtMaDV.Size = new Size(100, 27);
            txtMaDV.TabStop = false;
            // lblTenDV
            lblTenDV.AutoSize = true;
            lblTenDV.Location = new Point(20, 75);
            lblTenDV.Name = "lblTenDV";
            lblTenDV.Text = "Tên dịch vụ:";
            // txtTenDV
            txtTenDV.Location = new Point(140, 72);
            txtTenDV.MaxLength = 100;
            txtTenDV.Name = "txtTenDV";
            txtTenDV.Size = new Size(220, 27);
            txtTenDV.TabIndex = 1;
            // lblDonViTinh
            lblDonViTinh.AutoSize = true;
            lblDonViTinh.Location = new Point(20, 115);
            lblDonViTinh.Name = "lblDonViTinh";
            lblDonViTinh.Text = "Đơn vị tính:";
            // txtDonViTinh
            txtDonViTinh.Location = new Point(140, 112);
            txtDonViTinh.MaxLength = 20;
            txtDonViTinh.Name = "txtDonViTinh";
            txtDonViTinh.Size = new Size(150, 27);
            txtDonViTinh.TabIndex = 2;
            // lblDonGia
            lblDonGia.AutoSize = true;
            lblDonGia.Location = new Point(400, 35);
            lblDonGia.Name = "lblDonGia";
            lblDonGia.Text = "Đơn giá:";
            // nudDonGia
            nudDonGia.Increment = new decimal(new int[] { 5000, 0, 0, 0 });
            nudDonGia.Location = new Point(510, 32);
            nudDonGia.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            nudDonGia.Name = "nudDonGia";
            nudDonGia.Size = new Size(180, 27);
            nudDonGia.TabIndex = 3;
            nudDonGia.ThousandsSeparator = true;
            // btnThem
            btnThem.Location = new Point(740, 30);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(90, 32);
            btnThem.TabIndex = 5;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // btnSua
            btnSua.Location = new Point(840, 30);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(90, 32);
            btnSua.TabIndex = 6;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // btnXoa
            btnXoa.Location = new Point(740, 72);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(90, 32);
            btnXoa.TabIndex = 7;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // btnLamMoi
            btnLamMoi.Location = new Point(840, 72);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(90, 32);
            btnLamMoi.TabIndex = 8;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // lblTimKiem
            lblTimKiem.AutoSize = true;
            lblTimKiem.Location = new Point(12, 197);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Text = "Tìm kiếm:";
            // txtTimKiem
            txtTimKiem.Location = new Point(95, 194);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.PlaceholderText = "Nhập tên dịch vụ...";
            txtTimKiem.Size = new Size(300, 27);
            txtTimKiem.TabIndex = 9;
            txtTimKiem.KeyDown += txtTimKiem_KeyDown;
            // btnTimKiem
            btnTimKiem.Location = new Point(405, 192);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(90, 32);
            btnTimKiem.TabIndex = 10;
            btnTimKiem.Text = "Tìm";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += btnTimKiem_Click;
            // dgvDichVu
            dgvDichVu.AllowUserToAddRows = false;
            dgvDichVu.AllowUserToDeleteRows = false;
            dgvDichVu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDichVu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDichVu.BackgroundColor = SystemColors.Window;
            dgvDichVu.Location = new Point(12, 235);
            dgvDichVu.MultiSelect = false;
            dgvDichVu.Name = "dgvDichVu";
            dgvDichVu.ReadOnly = true;
            dgvDichVu.RowHeadersVisible = false;
            dgvDichVu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDichVu.Size = new Size(960, 400);
            dgvDichVu.TabIndex = 11;
            dgvDichVu.CellClick += dgvDichVu_CellClick;
            // frmDichVu
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 650);
            Controls.Add(dgvDichVu);
            Controls.Add(btnTimKiem);
            Controls.Add(txtTimKiem);
            Controls.Add(lblTimKiem);
            Controls.Add(grpThongTin);
            Name = "frmDichVu";
            Text = "Quản lý dịch vụ";
            Load += frmDichVu_Load;
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudDonGia).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDichVu).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpThongTin;
        private Label lblMaDV;
        private TextBox txtMaDV;
        private Label lblTenDV;
        private TextBox txtTenDV;
        private Label lblDonViTinh;
        private TextBox txtDonViTinh;
        private Label lblDonGia;
        private NumericUpDown nudDonGia;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private Label lblTimKiem;
        private TextBox txtTimKiem;
        private Button btnTimKiem;
        private DataGridView dgvDichVu;
    }
}