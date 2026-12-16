namespace QLKhachSan.GUI
{
    partial class frmHoaDon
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
            lblTu = new Label();
            dtpTu = new DateTimePicker();
            lblDen = new Label();
            dtpDen = new DateTimePicker();
            txtTimKiem = new TextBox();
            btnTim = new Button();
            btnIn = new Button();
            btnXuatExcel = new Button();
            btnBaoCao = new Button();
            dgvHoaDon = new DataGridView();
            lblTong = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDon).BeginInit();
            SuspendLayout();
            // lblTu
            lblTu.Name = "lblTu";
            lblTu.Location = new Point(12, 16);
            lblTu.AutoSize = true;
            lblTu.Text = "Từ ngày:";
            // dtpTu
            dtpTu.Name = "dtpTu";
            dtpTu.Location = new Point(80, 12);
            dtpTu.Size = new Size(150, 27);
            dtpTu.TabIndex = 0;
            dtpTu.Format = DateTimePickerFormat.Custom;
            dtpTu.CustomFormat = "dd/MM/yyyy";
            dtpTu.ShowCheckBox = true;
            dtpTu.Checked = false;
            // lblDen
            lblDen.Name = "lblDen";
            lblDen.Location = new Point(245, 16);
            lblDen.AutoSize = true;
            lblDen.Text = "Đến ngày:";
            // dtpDen
            dtpDen.Name = "dtpDen";
            dtpDen.Location = new Point(320, 12);
            dtpDen.Size = new Size(150, 27);
            dtpDen.TabIndex = 1;
            dtpDen.Format = DateTimePickerFormat.Custom;
            dtpDen.CustomFormat = "dd/MM/yyyy";
            dtpDen.ShowCheckBox = true;
            dtpDen.Checked = false;
            // txtTimKiem
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Location = new Point(485, 12);
            txtTimKiem.Size = new Size(250, 27);
            txtTimKiem.TabIndex = 2;
            txtTimKiem.PlaceholderText = "Mã HĐ / tên / CCCD / SĐT";
            // btnTim
            btnTim.Name = "btnTim";
            btnTim.Location = new Point(745, 11);
            btnTim.Size = new Size(80, 30);
            btnTim.Text = "Tìm";
            btnTim.TabIndex = 3;
            btnTim.UseVisualStyleBackColor = true;
            btnTim.Click += btnTim_Click;
            // btnIn
            btnIn.Name = "btnIn";
            btnIn.Location = new Point(835, 11);
            btnIn.Size = new Size(95, 30);
            btnIn.Text = "In hóa đơn";
            btnIn.TabIndex = 4;
            btnIn.UseVisualStyleBackColor = true;
            btnIn.Click += btnIn_Click;
            // btnXuatExcel
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Location = new Point(940, 11);
            btnXuatExcel.Size = new Size(95, 30);
            btnXuatExcel.Text = "Xuất Excel";
            btnXuatExcel.TabIndex = 5;
            btnXuatExcel.UseVisualStyleBackColor = true;
            btnXuatExcel.Click += btnXuatExcel_Click;
            // btnBaoCao
            btnBaoCao.Name = "btnBaoCao";
            btnBaoCao.Location = new Point(1045, 11);
            btnBaoCao.Size = new Size(95, 30);
            btnBaoCao.Text = "Báo cáo";
            btnBaoCao.TabIndex = 7;
            btnBaoCao.UseVisualStyleBackColor = true;
            btnBaoCao.Click += btnBaoCao_Click;
            // dgvHoaDon
            dgvHoaDon.Name = "dgvHoaDon";
            dgvHoaDon.Location = new Point(12, 52);
            dgvHoaDon.Size = new Size(1128, 500);
            dgvHoaDon.TabIndex = 6;
            dgvHoaDon.AllowUserToAddRows = false;
            dgvHoaDon.AllowUserToDeleteRows = false;
            dgvHoaDon.ReadOnly = true;
            dgvHoaDon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHoaDon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHoaDon.RowHeadersVisible = false;
            dgvHoaDon.BackgroundColor = SystemColors.Window;
            dgvHoaDon.CellDoubleClick += dgvHoaDon_CellDoubleClick;
            // lblTong
            lblTong.Name = "lblTong";
            lblTong.Location = new Point(12, 564);
            lblTong.AutoSize = true;
            lblTong.Text = "0 hóa đơn";
            lblTong.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            // frmHoaDon
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1152, 600);
            Controls.Add(lblTong);
            Controls.Add(dgvHoaDon);
            Controls.Add(btnBaoCao);
            Controls.Add(btnXuatExcel);
            Controls.Add(btnIn);
            Controls.Add(btnTim);
            Controls.Add(txtTimKiem);
            Controls.Add(dtpDen);
            Controls.Add(lblDen);
            Controls.Add(dtpTu);
            Controls.Add(lblTu);
            Name = "frmHoaDon";
            Text = "Hóa đơn";
            Load += frmHoaDon_Load;
            ((System.ComponentModel.ISupportInitialize)dgvHoaDon).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTu;
        private DateTimePicker dtpTu;
        private Label lblDen;
        private DateTimePicker dtpDen;
        private TextBox txtTimKiem;
        private Button btnTim;
        private Button btnIn;
        private Button btnXuatExcel;
        private Button btnBaoCao;
        private DataGridView dgvHoaDon;
        private Label lblTong;
    }
}