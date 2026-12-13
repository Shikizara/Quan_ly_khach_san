namespace QLKhachSan.GUI
{
    partial class frmLoaiPhong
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
            lblMaLoai = new Label();
            txtMaLoai = new TextBox();
            lblTenLoai = new Label();
            txtTenLoai = new TextBox();
            lblSoNguoi = new Label();
            nudSoNguoi = new NumericUpDown();
            lblGia = new Label();
            nudGia = new NumericUpDown();
            lblMoTa = new Label();
            txtMoTa = new TextBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            lblTimKiem = new Label();
            txtTimKiem = new TextBox();
            btnTimKiem = new Button();
            dgvLoaiPhong = new DataGridView();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudSoNguoi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudGia).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvLoaiPhong).BeginInit();
            SuspendLayout();
            // grpThongTin
            grpThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpThongTin.Controls.Add(lblMaLoai);
            grpThongTin.Controls.Add(txtMaLoai);
            grpThongTin.Controls.Add(lblTenLoai);
            grpThongTin.Controls.Add(txtTenLoai);
            grpThongTin.Controls.Add(lblSoNguoi);
            grpThongTin.Controls.Add(nudSoNguoi);
            grpThongTin.Controls.Add(lblGia);
            grpThongTin.Controls.Add(nudGia);
            grpThongTin.Controls.Add(lblMoTa);
            grpThongTin.Controls.Add(txtMoTa);
            grpThongTin.Controls.Add(btnThem);
            grpThongTin.Controls.Add(btnSua);
            grpThongTin.Controls.Add(btnXoa);
            grpThongTin.Controls.Add(btnLamMoi);
            grpThongTin.Location = new Point(12, 12);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(960, 170);
            grpThongTin.TabIndex = 0;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin loại phòng";
            // lblMaLoai
            lblMaLoai.AutoSize = true;
            lblMaLoai.Location = new Point(20, 35);
            lblMaLoai.Name = "lblMaLoai";
            lblMaLoai.Text = "Mã loại:";
            // txtMaLoai
            txtMaLoai.Location = new Point(140, 32);
            txtMaLoai.Name = "txtMaLoai";
            txtMaLoai.ReadOnly = true;
            txtMaLoai.Size = new Size(100, 27);
            txtMaLoai.TabStop = false;
            // lblTenLoai
            lblTenLoai.AutoSize = true;
            lblTenLoai.Location = new Point(20, 75);
            lblTenLoai.Name = "lblTenLoai";
            lblTenLoai.Text = "Tên loại phòng:";
            // txtTenLoai
            txtTenLoai.Location = new Point(140, 72);
            txtTenLoai.MaxLength = 50;
            txtTenLoai.Name = "txtTenLoai";
            txtTenLoai.Size = new Size(220, 27);
            txtTenLoai.TabIndex = 1;
            // lblSoNguoi
            lblSoNguoi.AutoSize = true;
            lblSoNguoi.Location = new Point(20, 115);
            lblSoNguoi.Name = "lblSoNguoi";
            lblSoNguoi.Text = "Số người tối đa:";
            // nudSoNguoi
            nudSoNguoi.Location = new Point(140, 112);
            nudSoNguoi.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            nudSoNguoi.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSoNguoi.Name = "nudSoNguoi";
            nudSoNguoi.Size = new Size(100, 27);
            nudSoNguoi.TabIndex = 2;
            nudSoNguoi.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // lblGia
            lblGia.AutoSize = true;
            lblGia.Location = new Point(400, 35);
            lblGia.Name = "lblGia";
            lblGia.Text = "Giá theo đêm:";
            // nudGia
            nudGia.Increment = new decimal(new int[] { 50000, 0, 0, 0 });
            nudGia.Location = new Point(510, 32);
            nudGia.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            nudGia.Name = "nudGia";
            nudGia.Size = new Size(180, 27);
            nudGia.TabIndex = 3;
            nudGia.ThousandsSeparator = true;
            // lblMoTa
            lblMoTa.AutoSize = true;
            lblMoTa.Location = new Point(400, 75);
            lblMoTa.Name = "lblMoTa";
            lblMoTa.Text = "Mô tả:";
            // txtMoTa
            txtMoTa.Location = new Point(510, 72);
            txtMoTa.MaxLength = 255;
            txtMoTa.Multiline = true;
            txtMoTa.Name = "txtMoTa";
            txtMoTa.Size = new Size(200, 67);
            txtMoTa.TabIndex = 4;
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
            txtTimKiem.PlaceholderText = "Nhập tên hoặc mô tả...";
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
            // dgvLoaiPhong
            dgvLoaiPhong.AllowUserToAddRows = false;
            dgvLoaiPhong.AllowUserToDeleteRows = false;
            dgvLoaiPhong.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvLoaiPhong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLoaiPhong.BackgroundColor = SystemColors.Window;
            dgvLoaiPhong.Location = new Point(12, 235);
            dgvLoaiPhong.MultiSelect = false;
            dgvLoaiPhong.Name = "dgvLoaiPhong";
            dgvLoaiPhong.ReadOnly = true;
            dgvLoaiPhong.RowHeadersVisible = false;
            dgvLoaiPhong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLoaiPhong.Size = new Size(960, 400);
            dgvLoaiPhong.TabIndex = 11;
            dgvLoaiPhong.CellClick += dgvLoaiPhong_CellClick;
            // frmLoaiPhong
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 650);
            Controls.Add(dgvLoaiPhong);
            Controls.Add(btnTimKiem);
            Controls.Add(txtTimKiem);
            Controls.Add(lblTimKiem);
            Controls.Add(grpThongTin);
            Name = "frmLoaiPhong";
            Text = "Quản lý loại phòng";
            Load += frmLoaiPhong_Load;
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudSoNguoi).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudGia).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvLoaiPhong).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpThongTin;
        private Label lblMaLoai;
        private TextBox txtMaLoai;
        private Label lblTenLoai;
        private TextBox txtTenLoai;
        private Label lblSoNguoi;
        private NumericUpDown nudSoNguoi;
        private Label lblGia;
        private NumericUpDown nudGia;
        private Label lblMoTa;
        private TextBox txtMoTa;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private Label lblTimKiem;
        private TextBox txtTimKiem;
        private Button btnTimKiem;
        private DataGridView dgvLoaiPhong;
    }
}