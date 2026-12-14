namespace QLKhachSan.GUI
{
    partial class frmTraPhong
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
            lblPhieu = new Label();
            dgvPhieu = new DataGridView();
            lblTienPhongDS = new Label();
            dgvTienPhong = new DataGridView();
            lblDichVuDS = new Label();
            dgvDichVu = new DataGridView();
            grpThanhToan = new GroupBox();
            lblTP = new Label();
            lblTienPhong = new Label();
            lblTDV = new Label();
            lblTienDichVu = new Label();
            lblCocT = new Label();
            lblTienCoc = new Label();
            lblGG = new Label();
            nudGiamGia = new NumericUpDown();
            lblPT = new Label();
            cboPhuongThuc = new ComboBox();
            lblTongNhan = new Label();
            lblTong = new Label();
            lblConLaiNhan = new Label();
            lblConLai = new Label();
            btnTraPhong = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPhieu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTienPhong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDichVu).BeginInit();
            grpThanhToan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudGiamGia).BeginInit();
            SuspendLayout();
            // lblPhieu
            lblPhieu.Name = "lblPhieu";
            lblPhieu.Location = new Point(12, 12);
            lblPhieu.AutoSize = true;
            lblPhieu.Text = "Phiếu đang có khách ở (chọn 1 phiếu):";
            lblPhieu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            // dgvPhieu
            dgvPhieu.Name = "dgvPhieu";
            dgvPhieu.Location = new Point(12, 36);
            dgvPhieu.Size = new Size(960, 170);
            dgvPhieu.TabIndex = 0;
            dgvPhieu.AllowUserToAddRows = false;
            dgvPhieu.AllowUserToDeleteRows = false;
            dgvPhieu.ReadOnly = true;
            dgvPhieu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPhieu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPhieu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPhieu.RowHeadersVisible = false;
            dgvPhieu.BackgroundColor = SystemColors.Window;
            dgvPhieu.SelectionChanged += dgvPhieu_SelectionChanged;
            // lblTienPhongDS
            lblTienPhongDS.Name = "lblTienPhongDS";
            lblTienPhongDS.Location = new Point(12, 216);
            lblTienPhongDS.AutoSize = true;
            lblTienPhongDS.Text = "Tiền phòng:";
            lblTienPhongDS.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            // dgvTienPhong
            dgvTienPhong.Name = "dgvTienPhong";
            dgvTienPhong.Location = new Point(12, 240);
            dgvTienPhong.Size = new Size(470, 180);
            dgvTienPhong.TabIndex = 1;
            dgvTienPhong.AllowUserToAddRows = false;
            dgvTienPhong.AllowUserToDeleteRows = false;
            dgvTienPhong.ReadOnly = true;
            dgvTienPhong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTienPhong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTienPhong.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTienPhong.RowHeadersVisible = false;
            dgvTienPhong.BackgroundColor = SystemColors.Window;
            // lblDichVuDS
            lblDichVuDS.Name = "lblDichVuDS";
            lblDichVuDS.Location = new Point(502, 216);
            lblDichVuDS.AutoSize = true;
            lblDichVuDS.Text = "Dịch vụ đã dùng:";
            lblDichVuDS.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            // dgvDichVu
            dgvDichVu.Name = "dgvDichVu";
            dgvDichVu.Location = new Point(502, 240);
            dgvDichVu.Size = new Size(470, 180);
            dgvDichVu.TabIndex = 2;
            dgvDichVu.AllowUserToAddRows = false;
            dgvDichVu.AllowUserToDeleteRows = false;
            dgvDichVu.ReadOnly = true;
            dgvDichVu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDichVu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDichVu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDichVu.RowHeadersVisible = false;
            dgvDichVu.BackgroundColor = SystemColors.Window;
            // grpThanhToan
            grpThanhToan.Name = "grpThanhToan";
            grpThanhToan.Location = new Point(12, 430);
            grpThanhToan.Size = new Size(960, 190);
            grpThanhToan.Text = "Thanh toán";
            grpThanhToan.TabIndex = 3;
            // lblTP
            lblTP.Name = "lblTP";
            lblTP.Location = new Point(20, 32);
            lblTP.AutoSize = true;
            lblTP.Text = "Tiền phòng:";
            grpThanhToan.Controls.Add(lblTP);
            // lblTienPhong
            lblTienPhong.Name = "lblTienPhong";
            lblTienPhong.Location = new Point(160, 32);
            lblTienPhong.AutoSize = true;
            lblTienPhong.Text = "0 ₫";
            grpThanhToan.Controls.Add(lblTienPhong);
            // lblTDV
            lblTDV.Name = "lblTDV";
            lblTDV.Location = new Point(20, 64);
            lblTDV.AutoSize = true;
            lblTDV.Text = "Tiền dịch vụ:";
            grpThanhToan.Controls.Add(lblTDV);
            // lblTienDichVu
            lblTienDichVu.Name = "lblTienDichVu";
            lblTienDichVu.Location = new Point(160, 64);
            lblTienDichVu.AutoSize = true;
            lblTienDichVu.Text = "0 ₫";
            grpThanhToan.Controls.Add(lblTienDichVu);
            // lblCocT
            lblCocT.Name = "lblCocT";
            lblCocT.Location = new Point(20, 96);
            lblCocT.AutoSize = true;
            lblCocT.Text = "Đã cọc:";
            grpThanhToan.Controls.Add(lblCocT);
            // lblTienCoc
            lblTienCoc.Name = "lblTienCoc";
            lblTienCoc.Location = new Point(160, 96);
            lblTienCoc.AutoSize = true;
            lblTienCoc.Text = "0 ₫";
            grpThanhToan.Controls.Add(lblTienCoc);
            // lblGG
            lblGG.Name = "lblGG";
            lblGG.Location = new Point(400, 32);
            lblGG.AutoSize = true;
            lblGG.Text = "Giảm giá:";
            grpThanhToan.Controls.Add(lblGG);
            // nudGiamGia
            nudGiamGia.Name = "nudGiamGia";
            nudGiamGia.Location = new Point(520, 28);
            nudGiamGia.Size = new Size(160, 27);
            nudGiamGia.TabIndex = 4;
            nudGiamGia.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            nudGiamGia.Increment = new decimal(new int[] { 10000, 0, 0, 0 });
            nudGiamGia.ThousandsSeparator = true;
            nudGiamGia.ValueChanged += nudGiamGia_ValueChanged;
            grpThanhToan.Controls.Add(nudGiamGia);
            // lblPT
            lblPT.Name = "lblPT";
            lblPT.Location = new Point(400, 66);
            lblPT.AutoSize = true;
            lblPT.Text = "Thanh toán:";
            grpThanhToan.Controls.Add(lblPT);
            // cboPhuongThuc
            cboPhuongThuc.Name = "cboPhuongThuc";
            cboPhuongThuc.Location = new Point(520, 62);
            cboPhuongThuc.Size = new Size(160, 28);
            cboPhuongThuc.TabIndex = 5;
            cboPhuongThuc.DropDownStyle = ComboBoxStyle.DropDownList;
            grpThanhToan.Controls.Add(cboPhuongThuc);
            // lblTongNhan
            lblTongNhan.Name = "lblTongNhan";
            lblTongNhan.Location = new Point(400, 104);
            lblTongNhan.AutoSize = true;
            lblTongNhan.Text = "Tổng cộng:";
            lblTongNhan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpThanhToan.Controls.Add(lblTongNhan);
            // lblTong
            lblTong.Name = "lblTong";
            lblTong.Location = new Point(520, 104);
            lblTong.AutoSize = true;
            lblTong.Text = "0 ₫";
            lblTong.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpThanhToan.Controls.Add(lblTong);
            // lblConLaiNhan
            lblConLaiNhan.Name = "lblConLaiNhan";
            lblConLaiNhan.Location = new Point(400, 136);
            lblConLaiNhan.AutoSize = true;
            lblConLaiNhan.Text = "Còn phải trả:";
            lblConLaiNhan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpThanhToan.Controls.Add(lblConLaiNhan);
            // lblConLai
            lblConLai.Name = "lblConLai";
            lblConLai.Location = new Point(520, 136);
            lblConLai.AutoSize = true;
            lblConLai.Text = "0 ₫";
            lblConLai.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblConLai.ForeColor = Color.Firebrick;
            grpThanhToan.Controls.Add(lblConLai);
            // btnTraPhong
            btnTraPhong.Name = "btnTraPhong";
            btnTraPhong.Location = new Point(730, 100);
            btnTraPhong.Size = new Size(210, 50);
            btnTraPhong.Text = "Trả phòng và lập hóa đơn";
            btnTraPhong.TabIndex = 6;
            btnTraPhong.UseVisualStyleBackColor = true;
            btnTraPhong.Click += btnTraPhong_Click;
            grpThanhToan.Controls.Add(btnTraPhong);
            // frmTraPhong
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 640);
            Controls.Add(grpThanhToan);
            Controls.Add(dgvDichVu);
            Controls.Add(lblDichVuDS);
            Controls.Add(dgvTienPhong);
            Controls.Add(lblTienPhongDS);
            Controls.Add(dgvPhieu);
            Controls.Add(lblPhieu);
            Name = "frmTraPhong";
            Text = "Trả phòng";
            Load += frmTraPhong_Load;
            ((System.ComponentModel.ISupportInitialize)nudGiamGia).EndInit();
            grpThanhToan.ResumeLayout(false);
            grpThanhToan.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDichVu).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTienPhong).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPhieu).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPhieu;
        private DataGridView dgvPhieu;
        private Label lblTienPhongDS;
        private DataGridView dgvTienPhong;
        private Label lblDichVuDS;
        private DataGridView dgvDichVu;
        private GroupBox grpThanhToan;
        private Label lblTP;
        private Label lblTienPhong;
        private Label lblTDV;
        private Label lblTienDichVu;
        private Label lblCocT;
        private Label lblTienCoc;
        private Label lblGG;
        private NumericUpDown nudGiamGia;
        private Label lblPT;
        private ComboBox cboPhuongThuc;
        private Label lblTongNhan;
        private Label lblTong;
        private Label lblConLaiNhan;
        private Label lblConLai;
        private Button btnTraPhong;
    }
}