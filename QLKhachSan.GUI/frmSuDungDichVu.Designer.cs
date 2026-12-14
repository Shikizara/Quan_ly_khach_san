namespace QLKhachSan.GUI
{
    partial class frmSuDungDichVu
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
            lblPhong = new Label();
            dgvPhongDangO = new DataGridView();
            lblPhongChon = new Label();
            lblDV = new Label();
            cboDichVu = new ComboBox();
            lblSL = new Label();
            nudSoLuong = new NumericUpDown();
            btnThem = new Button();
            btnXoa = new Button();
            dgvDaDung = new DataGridView();
            lblTongDV = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvPhongDangO).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDaDung).BeginInit();
            SuspendLayout();
            // lblPhong
            lblPhong.Name = "lblPhong";
            lblPhong.Location = new Point(12, 12);
            lblPhong.AutoSize = true;
            lblPhong.Text = "Phòng đang có khách:";
            lblPhong.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            // dgvPhongDangO
            dgvPhongDangO.Name = "dgvPhongDangO";
            dgvPhongDangO.Location = new Point(12, 36);
            dgvPhongDangO.Size = new Size(480, 540);
            dgvPhongDangO.TabIndex = 0;
            dgvPhongDangO.AllowUserToAddRows = false;
            dgvPhongDangO.AllowUserToDeleteRows = false;
            dgvPhongDangO.ReadOnly = true;
            dgvPhongDangO.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPhongDangO.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPhongDangO.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPhongDangO.RowHeadersVisible = false;
            dgvPhongDangO.BackgroundColor = SystemColors.Window;
            dgvPhongDangO.SelectionChanged += dgvPhongDangO_SelectionChanged;
            // lblPhongChon
            lblPhongChon.Name = "lblPhongChon";
            lblPhongChon.Location = new Point(510, 12);
            lblPhongChon.AutoSize = true;
            lblPhongChon.Text = "Chưa chọn phòng";
            lblPhongChon.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            // lblDV
            lblDV.Name = "lblDV";
            lblDV.Location = new Point(510, 52);
            lblDV.AutoSize = true;
            lblDV.Text = "Dịch vụ:";
            // cboDichVu
            cboDichVu.Name = "cboDichVu";
            cboDichVu.Location = new Point(590, 48);
            cboDichVu.Size = new Size(240, 28);
            cboDichVu.TabIndex = 1;
            cboDichVu.DropDownStyle = ComboBoxStyle.DropDownList;
            // lblSL
            lblSL.Name = "lblSL";
            lblSL.Location = new Point(510, 90);
            lblSL.AutoSize = true;
            lblSL.Text = "Số lượng:";
            // nudSoLuong
            nudSoLuong.Name = "nudSoLuong";
            nudSoLuong.Location = new Point(590, 86);
            nudSoLuong.Size = new Size(80, 27);
            nudSoLuong.TabIndex = 2;
            nudSoLuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // btnThem
            btnThem.Name = "btnThem";
            btnThem.Location = new Point(690, 84);
            btnThem.Size = new Size(100, 30);
            btnThem.Text = "Thêm";
            btnThem.TabIndex = 3;
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // btnXoa
            btnXoa.Name = "btnXoa";
            btnXoa.Location = new Point(800, 84);
            btnXoa.Size = new Size(170, 30);
            btnXoa.Text = "Xóa dòng đang chọn";
            btnXoa.TabIndex = 4;
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // dgvDaDung
            dgvDaDung.Name = "dgvDaDung";
            dgvDaDung.Location = new Point(510, 124);
            dgvDaDung.Size = new Size(460, 420);
            dgvDaDung.TabIndex = 5;
            dgvDaDung.AllowUserToAddRows = false;
            dgvDaDung.AllowUserToDeleteRows = false;
            dgvDaDung.ReadOnly = true;
            dgvDaDung.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDaDung.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDaDung.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDaDung.RowHeadersVisible = false;
            dgvDaDung.BackgroundColor = SystemColors.Window;
            // lblTongDV
            lblTongDV.Name = "lblTongDV";
            lblTongDV.Location = new Point(510, 556);
            lblTongDV.AutoSize = true;
            lblTongDV.Text = "Tổng tiền dịch vụ: 0 ₫";
            lblTongDV.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            // frmSuDungDichVu
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 600);
            Controls.Add(lblTongDV);
            Controls.Add(dgvDaDung);
            Controls.Add(btnXoa);
            Controls.Add(btnThem);
            Controls.Add(nudSoLuong);
            Controls.Add(lblSL);
            Controls.Add(cboDichVu);
            Controls.Add(lblDV);
            Controls.Add(lblPhongChon);
            Controls.Add(dgvPhongDangO);
            Controls.Add(lblPhong);
            Name = "frmSuDungDichVu";
            Text = "Sử dụng dịch vụ";
            Load += frmSuDungDichVu_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDaDung).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPhongDangO).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPhong;
        private DataGridView dgvPhongDangO;
        private Label lblPhongChon;
        private Label lblDV;
        private ComboBox cboDichVu;
        private Label lblSL;
        private NumericUpDown nudSoLuong;
        private Button btnThem;
        private Button btnXoa;
        private DataGridView dgvDaDung;
        private Label lblTongDV;
    }
}