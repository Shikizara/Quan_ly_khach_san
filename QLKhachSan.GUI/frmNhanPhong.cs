using System.Data;
using QLKhachSan.BUS;
using QLKhachSan.BUS.Utilities;
using QLKhachSan.DAL.Entities;

namespace QLKhachSan.GUI
{
    public partial class frmNhanPhong : Form
    {
        private readonly DatPhongBUS _bus = new();
        private readonly PhongBUS _phongBus = new();
        private readonly KhachHangBUS _khachBus = new();

        public frmNhanPhong()
        {
            InitializeComponent();
        }

        private void frmNhanPhong_Load(object sender, EventArgs e)
        {
            try
            {
                TaiPhieu();
                NapKhachHang();
                dtpTra.MinDate = DateTime.Today.AddDays(1);
                dtpTra.Value = DateTime.Today.AddDays(1);
            }
            catch (Exception ex) { BaoLoi(ex); }
        }

        // ===== Tab 1: khách đã đặt trước =====
        private void TaiPhieu()
        {
            dgvPhieu.DataSource = _bus.LayDanhSach("Đã đặt", txtTimKiem.Text);
            dgvPhieu.Columns["MaDP"]!.HeaderText = "Mã phiếu";
            dgvPhieu.Columns["NgayDat"]!.Visible = false;
            dgvPhieu.Columns["NgayNhanDuKien"]!.HeaderText = "Ngày nhận";
            dgvPhieu.Columns["NgayTraDuKien"]!.HeaderText = "Ngày trả";
            dgvPhieu.Columns["TienCoc"]!.HeaderText = "Tiền cọc";
            dgvPhieu.Columns["TienCoc"]!.DefaultCellStyle.Format = "N0";
            dgvPhieu.Columns["TrangThai"]!.Visible = false;
            dgvPhieu.Columns["MaKH"]!.Visible = false;
            dgvPhieu.Columns["TenKhach"]!.HeaderText = "Khách hàng";
            dgvPhieu.Columns["SDT"]!.HeaderText = "SĐT";
            dgvPhieu.Columns["NhanVienLap"]!.HeaderText = "Nhân viên";
            dgvPhieu.Columns["DanhSachPhong"]!.HeaderText = "Phòng";
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            try { TaiPhieu(); }
            catch (Exception ex) { BaoLoi(ex); }
        }

        private void dgvPhieu_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPhieu.CurrentRow == null) { dgvChiTiet.DataSource = null; return; }
            try
            {
                int maDP = Convert.ToInt32(dgvPhieu.CurrentRow.Cells["MaDP"].Value);
                dgvChiTiet.DataSource = _bus.LayChiTiet(maDP);
                dgvChiTiet.Columns["MaDP"]!.Visible = false;
                dgvChiTiet.Columns["MaPhong"]!.Visible = false;
                dgvChiTiet.Columns["SoPhong"]!.HeaderText = "Số phòng";
                dgvChiTiet.Columns["TenLoai"]!.HeaderText = "Loại phòng";
                dgvChiTiet.Columns["DonGia"]!.HeaderText = "Đơn giá";
                dgvChiTiet.Columns["DonGia"]!.DefaultCellStyle.Format = "N0";
                dgvChiTiet.Columns["NgayNhanThucTe"]!.HeaderText = "Nhận thực tế";
                dgvChiTiet.Columns["NgayTraThucTe"]!.HeaderText = "Trả thực tế";
            }
            catch (Exception ex) { BaoLoi(ex); }
        }

        private void btnNhanPhong_Click(object sender, EventArgs e)
        {
            if (dgvPhieu.CurrentRow == null)
            {
                MessageBox.Show("Hãy chọn phiếu đặt.", "Thông báo");
                return;
            }
            int maDP = Convert.ToInt32(dgvPhieu.CurrentRow.Cells["MaDP"].Value);
            if (MessageBox.Show($"Nhận phòng cho phiếu số {maDP}?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try
            {
                _bus.NhanPhong(maDP);
                MessageBox.Show("Nhận phòng thành công.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiPhieu();
            }
            catch (Exception ex) { BaoLoi(ex); }
        }

        // ===== Tab 2: khách vãng lai =====
        private void NapKhachHang()
        {
            DataTable kh = _khachBus.LayTatCa();
            kh.Columns.Add("HienThi", typeof(string), "HoTen + ' - ' + CCCD");
            cboKhachHang.DataSource = kh;
            cboKhachHang.DisplayMember = "HienThi";
            cboKhachHang.ValueMember = "MaKH";
        }

        private void btnKhachMoi_Click(object sender, EventArgs e)
        {
            using var f = new frmKhachHang();
            f.ShowDialog(this);
            NapKhachHang();
        }

        private void dtpTra_ValueChanged(object sender, EventArgs e)
        {
            dgvPhongTrong.DataSource = null;
            CapNhatTamTinh();
        }

        private void btnTimPhong_Click(object sender, EventArgs e)
        {
            try
            {
                dgvPhongTrong.DataSource = _phongBus.TimPhongTrong(DateTime.Today, dtpTra.Value.Date, null);
                dgvPhongTrong.Columns["MaPhong"]!.Visible = false;
                dgvPhongTrong.Columns["MaLoai"]!.Visible = false;
                dgvPhongTrong.Columns["SoPhong"]!.HeaderText = "Số phòng";
                dgvPhongTrong.Columns["Tang"]!.HeaderText = "Tầng";
                dgvPhongTrong.Columns["TenLoai"]!.HeaderText = "Loại phòng";
                dgvPhongTrong.Columns["SoNguoiToiDa"]!.HeaderText = "Số người";
                dgvPhongTrong.Columns["GiaTheoDem"]!.HeaderText = "Giá/đêm";
                dgvPhongTrong.Columns["GiaTheoDem"]!.DefaultCellStyle.Format = "N0";
                dgvPhongTrong.ClearSelection();
            }
            catch (Exception ex) { BaoLoi(ex); }
        }

        private void dgvPhongTrong_SelectionChanged(object sender, EventArgs e) => CapNhatTamTinh();

        private void CapNhatTamTinh()
        {
            int soDem = NgayHelper.TinhSoDem(DateTime.Today, dtpTra.Value);
            decimal tong = 0;
            foreach (DataGridViewRow r in dgvPhongTrong.SelectedRows)
                tong += Convert.ToDecimal(r.Cells["GiaTheoDem"].Value) * soDem;
            lblTamTinh.Text = $"{dgvPhongTrong.SelectedRows.Count} phòng, {soDem} đêm. " +
                              $"Tạm tính: {TienHelper.DinhDangVND(tong)}";
        }

        private void btnNhanVangLai_Click(object sender, EventArgs e)
        {
            try
            {
                var dp = new DatPhong
                {
                    MaKH = cboKhachHang.SelectedValue is int maKH ? maKH : 0,
                    NgayTraDuKien = dtpTra.Value.Date,
                    TienCoc = nudTienCoc.Value
                };
                foreach (DataGridViewRow r in dgvPhongTrong.SelectedRows)
                    dp.DanhSachMaPhong.Add(Convert.ToInt32(r.Cells["MaPhong"].Value));

                int maDP = _bus.NhanPhongVangLai(dp);
                MessageBox.Show($"Nhận phòng thành công. Mã phiếu: {maDP}", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                dgvPhongTrong.DataSource = null;
                nudTienCoc.Value = 0;
                CapNhatTamTinh();
            }
            catch (Exception ex) { BaoLoi(ex); }
        }

        private static void BaoLoi(Exception ex)
            => MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QLKhachSan.GUI
{
    public partial class frmNhanPhong : Form
    {
        public frmNhanPhong()
        {
            InitializeComponent();
        }
    }
}
