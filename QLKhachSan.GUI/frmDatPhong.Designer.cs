namespace QLKhachSan.GUI
{
    partial class frmDatPhong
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
            grpDatMoi = new GroupBox();
            lblKhach = new Label();
            cboKhachHang = new ComboBox();
            btnKhachMoi = new Button();
            lblNhan = new Label();
            dtpNhan = new DateTimePicker();
            lblTra = new Label();
            dtpTra = new DateTimePicker();
            lblLoai = new Label();
            cboLoaiPhong = new ComboBox();
            btnTimPhong = new Button();
            lblHuongDan = new Label();
            dgvPhongTrong = new DataGridView();
            lblTamTinh = new Label();
            lblCoc = new Label();
            nudTienCoc = new NumericUpDown();
            btnDatPhong = new Button();
            grpDanhSach = new GroupBox();
            lblLocTT = new Label();
            cboLocTrangThai = new ComboBox();
            lblTim = new Label();
            txtTimKiem = new TextBox();
            btnTim = new Button();
            btnHuy = new Button();
            dgvPhieu = new DataGridView();
            grpDatMoi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPhongTrong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudTienCoc).BeginInit();
            grpDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPhieu).BeginInit();
            SuspendLayout();
            // grpDatMoi
            grpDatMoi.Name = "grpDatMoi";
            grpDatMoi.Location = new Point(12, 12);
            grpDatMoi.Size = new Size(1060, 330);
            grpDatMoi.Text = "Đặt phòng mới";
            grpDatMoi.TabIndex = 0;
            // lblKhach
            lblKhach.Name = "lblKhach";
            lblKhach.Location = new Point(16, 32);
            lblKhach.AutoSize = true;
            lblKhach.Text = "Khách hàng:";
            grpDatMoi.Controls.Add(lblKhach);
            // cboKhachHang
            cboKhachHang.Name = "cboKhachHang";
            cboKhachHang.Location = new Point(110, 28);
            cboKhachHang.Size = new Size(300, 28);
            cboKhachHang.TabIndex = 1;
            cboKhachHang.DropDownStyle = ComboBoxStyle.DropDownList;
            grpDatMoi.Controls.Add(cboKhachHang);
            // btnKhachMoi
            btnKhachMoi.Name = "btnKhachMoi";
            btnKhachMoi.Location = new Point(420, 27);
            btnKhachMoi.Size = new Size(110, 30);
            btnKhachMoi.Text = "Khách mới...";
            btnKhachMoi.TabIndex = 2;
            btnKhachMoi.UseVisualStyleBackColor = true;
            btnKhachMoi.Click += btnKhachMoi_Click;
            grpDatMoi.Controls.Add(btnKhachMoi);
            // lblNhan
            lblNhan.Name = "lblNhan";
            lblNhan.Location = new Point(550, 32);
            lblNhan.AutoSize = true;
            lblNhan.Text = "Ngày nhận:";
            grpDatMoi.Controls.Add(lblNhan);
            // dtpNhan
            dtpNhan.Name = "dtpNhan";
            dtpNhan.Location = new Point(640, 28);
            dtpNhan.Size = new Size(140, 27);
            dtpNhan.TabIndex = 3;
            dtpNhan.Format = DateTimePickerFormat.Custom;
            dtpNhan.CustomFormat = "dd/MM/yyyy";
            dtpNhan.ValueChanged += dtpNgay_ValueChanged;
            grpDatMoi.Controls.Add(dtpNhan);
            // lblTra
            lblTra.Name = "lblTra";
            lblTra.Location = new Point(800, 32);
            lblTra.AutoSize = true;
            lblTra.Text = "Ngày trả:";
            grpDatMoi.Controls.Add(lblTra);
            // dtpTra
            dtpTra.Name = "dtpTra";
            dtpTra.Location = new Point(880, 28);
            dtpTra.Size = new Size(140, 27);
            dtpTra.TabIndex = 4;
            dtpTra.Format = DateTimePickerFormat.Custom;
            dtpTra.CustomFormat = "dd/MM/yyyy";
            dtpTra.ValueChanged += dtpNgay_ValueChanged;
            grpDatMoi.Controls.Add(dtpTra);
            // lblLoai
            lblLoai.Name = "lblLoai";
            lblLoai.Location = new Point(16, 72);
            lblLoai.AutoSize = true;
            lblLoai.Text = "Loại phòng:";
            grpDatMoi.Controls.Add(lblLoai);
            // cboLoaiPhong
            cboLoaiPhong.Name = "cboLoaiPhong";
            cboLoaiPhong.Location = new Point(110, 68);
            cboLoaiPhong.Size = new Size(200, 28);
            cboLoaiPhong.TabIndex = 5;
            cboLoaiPhong.DropDownStyle = ComboBoxStyle.DropDownList;
            grpDatMoi.Controls.Add(cboLoaiPhong);
            // btnTimPhong
            btnTimPhong.Name = "btnTimPhong";
            btnTimPhong.Location = new Point(320, 66);
            btnTimPhong.Size = new Size(150, 30);
            btnTimPhong.Text = "Tìm phòng trống";
            btnTimPhong.TabIndex = 6;
            btnTimPhong.UseVisualStyleBackColor = true;
            btnTimPhong.Click += btnTimPhong_Click;
            grpDatMoi.Controls.Add(btnTimPhong);
            // lblHuongDan
            lblHuongDan.Name = "lblHuongDan";
            lblHuongDan.Location = new Point(490, 72);
            lblHuongDan.AutoSize = true;
            lblHuongDan.Text = "(Giữ Ctrl để chọn nhiều phòng)";
            lblHuongDan.ForeColor = Color.DimGray;
            grpDatMoi.Controls.Add(lblHuongDan);
            // dgvPhongTrong
            dgvPhongTrong.Name = "dgvPhongTrong";
            dgvPhongTrong.Location = new Point(16, 104);
            dgvPhongTrong.Size = new Size(1028, 170);
            dgvPhongTrong.TabIndex = 7;
            dgvPhongTrong.AllowUserToAddRows = false;
            dgvPhongTrong.AllowUserToDeleteRows = false;
            dgvPhongTrong.ReadOnly = true;
            dgvPhongTrong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPhongTrong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPhongTrong.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPhongTrong.RowHeadersVisible = false;
            dgvPhongTrong.BackgroundColor = SystemColors.Window;
            dgvPhongTrong.MultiSelect = true;
            dgvPhongTrong.SelectionChanged += dgvPhongTrong_SelectionChanged;
            grpDatMoi.Controls.Add(dgvPhongTrong);
            // lblTamTinh
            lblTamTinh.Name = "lblTamTinh";
            lblTamTinh.Location = new Point(16, 290);
            lblTamTinh.AutoSize = true;
            lblTamTinh.Text = "Tạm tính: 0 ₫";
            lblTamTinh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpDatMoi.Controls.Add(lblTamTinh);
            // lblCoc
            lblCoc.Name = "lblCoc";
            lblCoc.Location = new Point(550, 290);
            lblCoc.AutoSize = true;
            lblCoc.Text = "Tiền cọc:";
            grpDatMoi.Controls.Add(lblCoc);
            // nudTienCoc
            nudTienCoc.Name = "nudTienCoc";
            nudTienCoc.Location = new Point(640, 286);
            nudTienCoc.Size = new Size(160, 27);
            nudTienCoc.TabIndex = 8;
            nudTienCoc.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            nudTienCoc.Increment = new decimal(new int[] { 100000, 0, 0, 0 });
            nudTienCoc.ThousandsSeparator = true;
            grpDatMoi.Controls.Add(nudTienCoc);
            // btnDatPhong
            btnDatPhong.Name = "btnDatPhong";
            btnDatPhong.Location = new Point(880, 282);
            btnDatPhong.Size = new Size(164, 36);
            btnDatPhong.Text = "Đặt phòng";
            btnDatPhong.TabIndex = 9;
            btnDatPhong.UseVisualStyleBackColor = true;
            btnDatPhong.Click += btnDatPhong_Click;
            grpDatMoi.Controls.Add(btnDatPhong);
            // grpDanhSach
            grpDanhSach.Name = "grpDanhSach";
            grpDanhSach.Location = new Point(12, 352);
            grpDanhSach.Size = new Size(1060, 356);
            grpDanhSach.Text = "Danh sách phiếu đặt";
            grpDanhSach.TabIndex = 10;
            // lblLocTT
            lblLocTT.Name = "lblLocTT";
            lblLocTT.Location = new Point(16, 32);
            lblLocTT.AutoSize = true;
            lblLocTT.Text = "Trạng thái:";
            grpDanhSach.Controls.Add(lblLocTT);
            // cboLocTrangThai
            cboLocTrangThai.Name = "cboLocTrangThai";
            cboLocTrangThai.Location = new Point(100, 28);
            cboLocTrangThai.Size = new Size(140, 28);
            cboLocTrangThai.TabIndex = 11;
            cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocTrangThai.SelectedIndexChanged += btnTim_Click;
            grpDanhSach.Controls.Add(cboLocTrangThai);
            // lblTim
            lblTim.Name = "lblTim";
            lblTim.Location = new Point(260, 32);
            lblTim.AutoSize = true;
            lblTim.Text = "Tìm khách:";
            grpDanhSach.Controls.Add(lblTim);
            // txtTimKiem
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Location = new Point(350, 28);
            txtTimKiem.Size = new Size(250, 27);
            txtTimKiem.TabIndex = 12;
            txtTimKiem.PlaceholderText = "Tên / CCCD / SĐT";
            grpDanhSach.Controls.Add(txtTimKiem);
            // btnTim
            btnTim.Name = "btnTim";
            btnTim.Location = new Point(610, 27);
            btnTim.Size = new Size(80, 30);
            btnTim.Text = "Tìm";
            btnTim.TabIndex = 13;
            btnTim.UseVisualStyleBackColor = true;
            btnTim.Click += btnTim_Click;
            grpDanhSach.Controls.Add(btnTim);
            // btnHuy
            btnHuy.Name = "btnHuy";
            btnHuy.Location = new Point(924, 27);
            btnHuy.Size = new Size(120, 30);
            btnHuy.Text = "Hủy phiếu";
            btnHuy.TabIndex = 14;
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            grpDanhSach.Controls.Add(btnHuy);
            // dgvPhieu
            dgvPhieu.Name = "dgvPhieu";
            dgvPhieu.Location = new Point(16, 66);
            dgvPhieu.Size = new Size(1028, 274);
            dgvPhieu.TabIndex = 15;
            dgvPhieu.AllowUserToAddRows = false;
            dgvPhieu.AllowUserToDeleteRows = false;
            dgvPhieu.ReadOnly = true;
            dgvPhieu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPhieu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPhieu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPhieu.RowHeadersVisible = false;
            dgvPhieu.BackgroundColor = SystemColors.Window;
            grpDanhSach.Controls.Add(dgvPhieu);
            // frmDatPhong
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1084, 720);
            Controls.Add(grpDanhSach);
            Controls.Add(grpDatMoi);
            Name = "frmDatPhong";
            Text = "Đặt phòng";
            Load += frmDatPhong_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPhieu).EndInit();
            grpDanhSach.ResumeLayout(false);
            grpDanhSach.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudTienCoc).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPhongTrong).EndInit();
            grpDatMoi.ResumeLayout(false);
            grpDatMoi.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpDatMoi;
        private Label lblKhach;
        private ComboBox cboKhachHang;
        private Button btnKhachMoi;
        private Label lblNhan;
        private DateTimePicker dtpNhan;
        private Label lblTra;
        private DateTimePicker dtpTra;
        private Label lblLoai;
        private ComboBox cboLoaiPhong;
        private Button btnTimPhong;
        private Label lblHuongDan;
        private DataGridView dgvPhongTrong;
        private Label lblTamTinh;
        private Label lblCoc;
        private NumericUpDown nudTienCoc;
        private Button btnDatPhong;
        private GroupBox grpDanhSach;
        private Label lblLocTT;
        private ComboBox cboLocTrangThai;
        private Label lblTim;
        private TextBox txtTimKiem;
        private Button btnTim;
        private Button btnHuy;
        private DataGridView dgvPhieu;
    }
}