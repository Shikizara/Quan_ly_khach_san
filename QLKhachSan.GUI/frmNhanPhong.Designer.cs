namespace QLKhachSan.GUI
{
    partial class frmNhanPhong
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
            tabNhanPhong = new TabControl();
            tabTheoPhieu = new TabPage();
            lblTim = new Label();
            txtTimKiem = new TextBox();
            btnTim = new Button();
            btnNhanPhong = new Button();
            dgvPhieu = new DataGridView();
            lblChiTiet = new Label();
            dgvChiTiet = new DataGridView();
            tabVangLai = new TabPage();
            lblKhach = new Label();
            cboKhachHang = new ComboBox();
            btnKhachMoi = new Button();
            lblTra = new Label();
            dtpTra = new DateTimePicker();
            btnTimPhong = new Button();
            dgvPhongTrong = new DataGridView();
            lblCoc = new Label();
            nudTienCoc = new NumericUpDown();
            lblTamTinh = new Label();
            btnNhanVangLai = new Button();
            tabNhanPhong.SuspendLayout();
            tabTheoPhieu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPhieu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
            tabVangLai.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPhongTrong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudTienCoc).BeginInit();
            SuspendLayout();
            // tabNhanPhong
            tabNhanPhong.Name = "tabNhanPhong";
            tabNhanPhong.Location = new Point(0, 0);
            tabNhanPhong.TabIndex = 0;
            tabNhanPhong.Dock = DockStyle.Fill;
            // tabTheoPhieu
            tabTheoPhieu.Name = "tabTheoPhieu";
            tabTheoPhieu.Text = "Khách đã đặt trước";
            tabTheoPhieu.TabIndex = 1;
            tabTheoPhieu.Padding = new Padding(3);
            tabNhanPhong.Controls.Add(tabTheoPhieu);
            // lblTim
            lblTim.Name = "lblTim";
            lblTim.Location = new Point(16, 20);
            lblTim.AutoSize = true;
            lblTim.Text = "Tìm khách:";
            tabTheoPhieu.Controls.Add(lblTim);
            // txtTimKiem
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Location = new Point(100, 16);
            txtTimKiem.Size = new Size(250, 27);
            txtTimKiem.TabIndex = 2;
            txtTimKiem.PlaceholderText = "Tên / CCCD / SĐT";
            tabTheoPhieu.Controls.Add(txtTimKiem);
            // btnTim
            btnTim.Name = "btnTim";
            btnTim.Location = new Point(360, 15);
            btnTim.Size = new Size(80, 30);
            btnTim.Text = "Tìm";
            btnTim.TabIndex = 3;
            btnTim.UseVisualStyleBackColor = true;
            btnTim.Click += btnTim_Click;
            tabTheoPhieu.Controls.Add(btnTim);
            // btnNhanPhong
            btnNhanPhong.Name = "btnNhanPhong";
            btnNhanPhong.Location = new Point(800, 15);
            btnNhanPhong.Size = new Size(170, 30);
            btnNhanPhong.Text = "Nhận phòng";
            btnNhanPhong.TabIndex = 4;
            btnNhanPhong.UseVisualStyleBackColor = true;
            btnNhanPhong.Click += btnNhanPhong_Click;
            tabTheoPhieu.Controls.Add(btnNhanPhong);
            // dgvPhieu
            dgvPhieu.Name = "dgvPhieu";
            dgvPhieu.Location = new Point(16, 56);
            dgvPhieu.Size = new Size(954, 300);
            dgvPhieu.TabIndex = 5;
            dgvPhieu.AllowUserToAddRows = false;
            dgvPhieu.AllowUserToDeleteRows = false;
            dgvPhieu.ReadOnly = true;
            dgvPhieu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPhieu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPhieu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPhieu.RowHeadersVisible = false;
            dgvPhieu.BackgroundColor = SystemColors.Window;
            dgvPhieu.SelectionChanged += dgvPhieu_SelectionChanged;
            tabTheoPhieu.Controls.Add(dgvPhieu);
            // lblChiTiet
            lblChiTiet.Name = "lblChiTiet";
            lblChiTiet.Location = new Point(16, 366);
            lblChiTiet.AutoSize = true;
            lblChiTiet.Text = "Các phòng trong phiếu:";
            lblChiTiet.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            tabTheoPhieu.Controls.Add(lblChiTiet);
            // dgvChiTiet
            dgvChiTiet.Name = "dgvChiTiet";
            dgvChiTiet.Location = new Point(16, 390);
            dgvChiTiet.Size = new Size(954, 170);
            dgvChiTiet.TabIndex = 6;
            dgvChiTiet.AllowUserToAddRows = false;
            dgvChiTiet.AllowUserToDeleteRows = false;
            dgvChiTiet.ReadOnly = true;
            dgvChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTiet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvChiTiet.RowHeadersVisible = false;
            dgvChiTiet.BackgroundColor = SystemColors.Window;
            tabTheoPhieu.Controls.Add(dgvChiTiet);
            // tabVangLai
            tabVangLai.Name = "tabVangLai";
            tabVangLai.Text = "Khách vãng lai";
            tabVangLai.TabIndex = 7;
            tabVangLai.Padding = new Padding(3);
            tabNhanPhong.Controls.Add(tabVangLai);
            // lblKhach
            lblKhach.Name = "lblKhach";
            lblKhach.Location = new Point(16, 20);
            lblKhach.AutoSize = true;
            lblKhach.Text = "Khách hàng:";
            tabVangLai.Controls.Add(lblKhach);
            // cboKhachHang
            cboKhachHang.Name = "cboKhachHang";
            cboKhachHang.Location = new Point(110, 16);
            cboKhachHang.Size = new Size(300, 28);
            cboKhachHang.TabIndex = 8;
            cboKhachHang.DropDownStyle = ComboBoxStyle.DropDownList;
            tabVangLai.Controls.Add(cboKhachHang);
            // btnKhachMoi
            btnKhachMoi.Name = "btnKhachMoi";
            btnKhachMoi.Location = new Point(420, 15);
            btnKhachMoi.Size = new Size(110, 30);
            btnKhachMoi.Text = "Khách mới...";
            btnKhachMoi.TabIndex = 9;
            btnKhachMoi.UseVisualStyleBackColor = true;
            btnKhachMoi.Click += btnKhachMoi_Click;
            tabVangLai.Controls.Add(btnKhachMoi);
            // lblTra
            lblTra.Name = "lblTra";
            lblTra.Location = new Point(550, 20);
            lblTra.AutoSize = true;
            lblTra.Text = "Ngày trả:";
            tabVangLai.Controls.Add(lblTra);
            // dtpTra
            dtpTra.Name = "dtpTra";
            dtpTra.Location = new Point(630, 16);
            dtpTra.Size = new Size(140, 27);
            dtpTra.TabIndex = 10;
            dtpTra.Format = DateTimePickerFormat.Custom;
            dtpTra.CustomFormat = "dd/MM/yyyy";
            dtpTra.ValueChanged += dtpTra_ValueChanged;
            tabVangLai.Controls.Add(dtpTra);
            // btnTimPhong
            btnTimPhong.Name = "btnTimPhong";
            btnTimPhong.Location = new Point(790, 15);
            btnTimPhong.Size = new Size(180, 30);
            btnTimPhong.Text = "Tìm phòng trống";
            btnTimPhong.TabIndex = 11;
            btnTimPhong.UseVisualStyleBackColor = true;
            btnTimPhong.Click += btnTimPhong_Click;
            tabVangLai.Controls.Add(btnTimPhong);
            // dgvPhongTrong
            dgvPhongTrong.Name = "dgvPhongTrong";
            dgvPhongTrong.Location = new Point(16, 56);
            dgvPhongTrong.Size = new Size(954, 380);
            dgvPhongTrong.TabIndex = 12;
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
            tabVangLai.Controls.Add(dgvPhongTrong);
            // lblCoc
            lblCoc.Name = "lblCoc";
            lblCoc.Location = new Point(16, 452);
            lblCoc.AutoSize = true;
            lblCoc.Text = "Tiền cọc:";
            tabVangLai.Controls.Add(lblCoc);
            // nudTienCoc
            nudTienCoc.Name = "nudTienCoc";
            nudTienCoc.Location = new Point(100, 448);
            nudTienCoc.Size = new Size(160, 27);
            nudTienCoc.TabIndex = 13;
            nudTienCoc.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            nudTienCoc.Increment = new decimal(new int[] { 100000, 0, 0, 0 });
            nudTienCoc.ThousandsSeparator = true;
            tabVangLai.Controls.Add(nudTienCoc);
            // lblTamTinh
            lblTamTinh.Name = "lblTamTinh";
            lblTamTinh.Location = new Point(290, 452);
            lblTamTinh.AutoSize = true;
            lblTamTinh.Text = "Tạm tính: 0 ₫";
            lblTamTinh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            tabVangLai.Controls.Add(lblTamTinh);
            // btnNhanVangLai
            btnNhanVangLai.Name = "btnNhanVangLai";
            btnNhanVangLai.Location = new Point(800, 444);
            btnNhanVangLai.Size = new Size(170, 36);
            btnNhanVangLai.Text = "Nhận phòng ngay";
            btnNhanVangLai.TabIndex = 14;
            btnNhanVangLai.UseVisualStyleBackColor = true;
            btnNhanVangLai.Click += btnNhanVangLai_Click;
            tabVangLai.Controls.Add(btnNhanVangLai);
            // frmNhanPhong
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 620);
            Controls.Add(tabNhanPhong);
            Name = "frmNhanPhong";
            Text = "Nhận phòng";
            Load += frmNhanPhong_Load;
            ((System.ComponentModel.ISupportInitialize)nudTienCoc).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPhongTrong).EndInit();
            tabVangLai.ResumeLayout(false);
            tabVangLai.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPhieu).EndInit();
            tabTheoPhieu.ResumeLayout(false);
            tabTheoPhieu.PerformLayout();
            tabNhanPhong.ResumeLayout(false);
            tabNhanPhong.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TabControl tabNhanPhong;
        private TabPage tabTheoPhieu;
        private Label lblTim;
        private TextBox txtTimKiem;
        private Button btnTim;
        private Button btnNhanPhong;
        private DataGridView dgvPhieu;
        private Label lblChiTiet;
        private DataGridView dgvChiTiet;
        private TabPage tabVangLai;
        private Label lblKhach;
        private ComboBox cboKhachHang;
        private Button btnKhachMoi;
        private Label lblTra;
        private DateTimePicker dtpTra;
        private Button btnTimPhong;
        private DataGridView dgvPhongTrong;
        private Label lblCoc;
        private NumericUpDown nudTienCoc;
        private Label lblTamTinh;
        private Button btnNhanVangLai;
    }
}