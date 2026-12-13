namespace QLKhachSan.GUI
{
    partial class frmDoiMatKhau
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
            lblTieuDe = new Label();
            lblMatKhauCu = new Label();
            txtMatKhauCu = new TextBox();
            lblMatKhauMoi = new Label();
            txtMatKhauMoi = new TextBox();
            lblNhapLai = new Label();
            txtNhapLai = new TextBox();
            chkHienMatKhau = new CheckBox();
            btnDoi = new Button();
            btnHuy = new Button();
            SuspendLayout();
            // lblTieuDe
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTieuDe.Location = new Point(110, 20);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(200, 32);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "ĐỔI MẬT KHẨU";
            // lblMatKhauCu
            lblMatKhauCu.AutoSize = true;
            lblMatKhauCu.Location = new Point(30, 80);
            lblMatKhauCu.Name = "lblMatKhauCu";
            lblMatKhauCu.Size = new Size(95, 20);
            lblMatKhauCu.TabIndex = 1;
            lblMatKhauCu.Text = "Mật khẩu cũ:";
            // txtMatKhauCu
            txtMatKhauCu.Location = new Point(170, 77);
            txtMatKhauCu.Name = "txtMatKhauCu";
            txtMatKhauCu.Size = new Size(210, 27);
            txtMatKhauCu.TabIndex = 2;
            txtMatKhauCu.UseSystemPasswordChar = true;
            // lblMatKhauMoi
            lblMatKhauMoi.AutoSize = true;
            lblMatKhauMoi.Location = new Point(30, 120);
            lblMatKhauMoi.Name = "lblMatKhauMoi";
            lblMatKhauMoi.Size = new Size(104, 20);
            lblMatKhauMoi.TabIndex = 3;
            lblMatKhauMoi.Text = "Mật khẩu mới:";
            // txtMatKhauMoi
            txtMatKhauMoi.Location = new Point(170, 117);
            txtMatKhauMoi.Name = "txtMatKhauMoi";
            txtMatKhauMoi.Size = new Size(210, 27);
            txtMatKhauMoi.TabIndex = 4;
            txtMatKhauMoi.UseSystemPasswordChar = true;
            // lblNhapLai
            lblNhapLai.AutoSize = true;
            lblNhapLai.Location = new Point(30, 160);
            lblNhapLai.Name = "lblNhapLai";
            lblNhapLai.Size = new Size(134, 20);
            lblNhapLai.TabIndex = 5;
            lblNhapLai.Text = "Nhập lại mật khẩu:";
            // txtNhapLai
            txtNhapLai.Location = new Point(170, 157);
            txtNhapLai.Name = "txtNhapLai";
            txtNhapLai.Size = new Size(210, 27);
            txtNhapLai.TabIndex = 6;
            txtNhapLai.UseSystemPasswordChar = true;
            // chkHienMatKhau
            chkHienMatKhau.AutoSize = true;
            chkHienMatKhau.Location = new Point(170, 195);
            chkHienMatKhau.Name = "chkHienMatKhau";
            chkHienMatKhau.Size = new Size(130, 24);
            chkHienMatKhau.TabIndex = 7;
            chkHienMatKhau.Text = "Hiện mật khẩu";
            chkHienMatKhau.UseVisualStyleBackColor = true;
            chkHienMatKhau.CheckedChanged += chkHienMatKhau_CheckedChanged;
            // btnDoi
            btnDoi.Location = new Point(170, 235);
            btnDoi.Name = "btnDoi";
            btnDoi.Size = new Size(100, 32);
            btnDoi.TabIndex = 8;
            btnDoi.Text = "Đổi mật khẩu";
            btnDoi.UseVisualStyleBackColor = true;
            btnDoi.Click += btnDoi_Click;
            // btnHuy
            btnHuy.Location = new Point(280, 235);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(100, 32);
            btnHuy.TabIndex = 9;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // frmDoiMatKhau
            AcceptButton = btnDoi;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnHuy;
            ClientSize = new Size(420, 295);
            Controls.Add(btnHuy);
            Controls.Add(btnDoi);
            Controls.Add(chkHienMatKhau);
            Controls.Add(txtNhapLai);
            Controls.Add(lblNhapLai);
            Controls.Add(txtMatKhauMoi);
            Controls.Add(lblMatKhauMoi);
            Controls.Add(txtMatKhauCu);
            Controls.Add(lblMatKhauCu);
            Controls.Add(lblTieuDe);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmDoiMatKhau";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Đổi mật khẩu";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private Label lblMatKhauCu;
        private TextBox txtMatKhauCu;
        private Label lblMatKhauMoi;
        private TextBox txtMatKhauMoi;
        private Label lblNhapLai;
        private TextBox txtNhapLai;
        private CheckBox chkHienMatKhau;
        private Button btnDoi;
        private Button btnHuy;
    }
}