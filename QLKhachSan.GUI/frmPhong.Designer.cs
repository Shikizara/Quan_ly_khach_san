namespace QLKhachSan.GUI
{
    partial class frmPhong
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
            lblMaPhong = new Label();
            txtMaPhong = new TextBox();
            lblSoPhong = new Label();
            txtSoPhong = new TextBox();
            lblTang = new Label();
            nudTang = new NumericUpDown();
            lblLoaiPhong = new Label();
            cboLoaiPhong = new ComboBox();
            lblTrangThai = new Label();
            cboTrangThai = new ComboBox();
            lblGhiChu = new Label();
            txtGhiChu = new TextBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            lblTimKiem = new Label();
            txtTimKiem = new TextBox();
            cboLocLoai = new ComboBox();
            cboLocTrangThai = new ComboBox();
            btnTimKiem = new Button();
            dgvPhong = new DataGridView();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudTang).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPhong).BeginInit();
            SuspendLayout();
            // grpThongTin
            grpThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpThongTin.Controls.Add(lblMaPhong);
            grpThongTin.Controls.Add(txtMaPhong);
            grpThongTin.Controls.Add(lblSoPhong);
            grpThongTin.Controls.Add(txtSoPhong);
            grpThongTin.Controls.Add(lblTang);
            grpThongTin.Controls.Add(nudTang);
            grpThongTin.Controls.Add(lblLoaiPhong);
            grpThongTin.Controls.Add(cboLoaiPhong);
            grpThongTin.Controls.Add(lblTrangThai);
            grpThongTin.Controls.Add(cboTrangThai);
            grpThongTin.Controls.Add(lblGhiChu);
            grpThongTin.Controls.Add(txtGhiChu);
            grpThongTin.Controls.Add(btnThem);
            grpThongTin.Controls.Add(btnSua);
            grpThongTin.Controls.Add(btnXoa);
            grpThongTin.Controls.Add(btnLamMoi);
            grpThongTin.Location = new Point(12, 12);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(960, 170);
            grpThongTin.TabIndex = 0;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin phòng";
            // lblMaPhong
            lblMaPhong.AutoSize = true;
            lblMaPhong.Location = new Point(20, 35);
            lblMaPhong.Name = "lblMaPhong";
            lblMaPhong.Text = "Mã phòng:";
            // txtMaPhong
            txtMaPhong.Location = new Point(120, 32);
            txtMaPhong.Name = "txtMaPhong";
            txtMaPhong.ReadOnly = true;
            txtMaPhong.Size = new Size(100, 27);
            txtMaPhong.TabStop = false;
            // lblSoPhong
            lblSoPhong.AutoSize = true;
            lblSoPhong.Location = new Point(20, 75);
            lblSoPhong.Name = "lblSoPhong";
            lblSoPhong.Text = "Số phòng:";
            // txtSoPhong
            txtSoPhong.Location = new Point(120, 72);
            txtSoPhong.MaxLength = 10;
            txtSoPhong.Name = "txtSoPhong";
            txtSoPhong.Size = new Size(100, 27);
            txtSoPhong.TabIndex = 1;
            // lblTang
            lblTang.AutoSize = true;
            lblTang.Location = new Point(20, 115);
            lblTang.Name = "lblTang";
            lblTang.Text = "Tầng:";
            // nudTang
            nudTang.Location = new Point(120, 112);
            nudTang.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            nudTang.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudTang.Name = "nudTang";
            nudTang.Size = new Size(100, 27);
            nudTang.TabIndex = 2;
            nudTang.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // lblLoaiPhong
            lblLoaiPhong.AutoSize = true;
            lblLoaiPhong.Location = new Point(250, 35);
            lblLoaiPhong.Name = "lblLoaiPhong";
            lblLoaiPhong.Text = "Loại phòng:";
            // cboLoaiPhong
            cboLoaiPhong.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiPhong.Location = new Point(350, 32);
            cboLoaiPhong.Name = "cboLoaiPhong";
            cboLoaiPhong.Size = new Size(170, 28);
            cboLoaiPhong.TabIndex = 3;
            // lblTrangThai
            lblTrangThai.AutoSize = true;
            lblTrangThai.Location = new Point(250, 75);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Text = "Trạng thái:";
            // cboTrangThai
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.Location = new Point(350, 72);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(170, 28);
            cboTrangThai.TabIndex = 4;
            // lblGhiChu
            lblGhiChu.AutoSize = true;
            lblGhiChu.Location = new Point(250, 115);
            lblGhiChu.Name = "lblGhiChu";
            lblGhiChu.Text = "Ghi chú:";
            // txtGhiChu
            txtGhiChu.Location = new Point(350, 112);
            txtGhiChu.MaxLength = 255;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(360, 27);
            txtGhiChu.TabIndex = 5;
            // btnThem
            btnThem.Location = new Point(740, 30);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(90, 32);
            btnThem.TabIndex = 6;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // btnSua
            btnSua.Location = new Point(840, 30);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(90, 32);
            btnSua.TabIndex = 7;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // btnXoa
            btnXoa.Location = new Point(740, 72);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(90, 32);
            btnXoa.TabIndex = 8;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // btnLamMoi
            btnLamMoi.Location = new Point(840, 72);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(90, 32);
            btnLamMoi.TabIndex = 9;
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
            txtTimKiem.PlaceholderText = "Số phòng...";
            txtTimKiem.Size = new Size(150, 27);
            txtTimKiem.TabIndex = 10;
            txtTimKiem.KeyDown += txtTimKiem_KeyDown;
            // cboLocLoai
            cboLocLoai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocLoai.Location = new Point(255, 194);
            cboLocLoai.Name = "cboLocLoai";
            cboLocLoai.Size = new Size(160, 28);
            cboLocLoai.TabIndex = 11;
            // cboLocTrangThai
            cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocTrangThai.Location = new Point(425, 194);
            cboLocTrangThai.Name = "cboLocTrangThai";
            cboLocTrangThai.Size = new Size(160, 28);
            cboLocTrangThai.TabIndex = 12;
            // btnTimKiem
            btnTimKiem.Location = new Point(595, 192);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(90, 32);
            btnTimKiem.TabIndex = 13;
            btnTimKiem.Text = "Tìm";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += btnTimKiem_Click;
            // dgvPhong
            dgvPhong.AllowUserToAddRows = false;
            dgvPhong.AllowUserToDeleteRows = false;
            dgvPhong.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvPhong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPhong.BackgroundColor = SystemColors.Window;
            dgvPhong.Location = new Point(12, 235);
            dgvPhong.MultiSelect = false;
            dgvPhong.Name = "dgvPhong";
            dgvPhong.ReadOnly = true;
            dgvPhong.RowHeadersVisible = false;
            dgvPhong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPhong.Size = new Size(960, 400);
            dgvPhong.TabIndex = 14;
            dgvPhong.CellClick += dgvPhong_CellClick;
            // frmPhong
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 650);
            Controls.Add(dgvPhong);
            Controls.Add(btnTimKiem);
            Controls.Add(cboLocTrangThai);
            Controls.Add(cboLocLoai);
            Controls.Add(txtTimKiem);
            Controls.Add(lblTimKiem);
            Controls.Add(grpThongTin);
            Name = "frmPhong";
            Text = "Quản lý phòng";
            Load += frmPhong_Load;
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudTang).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPhong).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpThongTin;
        private Label lblMaPhong;
        private TextBox txtMaPhong;
        private Label lblSoPhong;
        private TextBox txtSoPhong;
        private Label lblTang;
        private NumericUpDown nudTang;
        private Label lblLoaiPhong;
        private ComboBox cboLoaiPhong;
        private Label lblTrangThai;
        private ComboBox cboTrangThai;
        private Label lblGhiChu;
        private TextBox txtGhiChu;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private Label lblTimKiem;
        private TextBox txtTimKiem;
        private ComboBox cboLocLoai;
        private ComboBox cboLocTrangThai;
        private Button btnTimKiem;
        private DataGridView dgvPhong;
    }
}