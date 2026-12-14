using System.Data;
using QLKhachSan.BUS;
using QLKhachSan.BUS.Utilities;

namespace QLKhachSan.GUI
{
    public partial class frmSoDoPhong : Form
    {
        private readonly PhongBUS _bus = new();

        // Màu cho từng trạng thái phòng
        private static readonly Dictionary<string, Color> MauTrangThai = new()
        {
            ["Trống"] = Color.FromArgb(198, 239, 206),     // xanh lá nhạt
            ["Đã đặt"] = Color.FromArgb(255, 235, 156),    // vàng
            ["Đang ở"] = Color.FromArgb(255, 199, 206),    // đỏ nhạt
            ["Đang dọn"] = Color.FromArgb(189, 215, 238),  // xanh dương nhạt
            ["Bảo trì"] = Color.FromArgb(217, 217, 217)    // xám
        };

        // Dòng dữ liệu của phòng vừa bấm chuột phải
        private DataRow? _phongDangChon;

        public frmSoDoPhong()
        {
            InitializeComponent();
        }

        private void frmSoDoPhong_Load(object sender, EventArgs e)
        {
            VeChuThich();
            VeSoDo();
        }

        private void VeChuThich()
        {
            foreach (var muc in MauTrangThai)
            {
                flpChuThich.Controls.Add(new Label
                {
                    Text = muc.Key,
                    BackColor = muc.Value,
                    AutoSize = false,
                    Size = new Size(110, 26),
                    TextAlign = ContentAlignment.MiddleCenter,
                    BorderStyle = BorderStyle.FixedSingle,
                    Margin = new Padding(0, 0, 8, 0)
                });
            }
        }

        // Vẽ lại toàn bộ sơ đồ: mỗi phòng là 1 nút, mỗi tầng 1 hàng
        private void VeSoDo()
        {
            try
            {
                DataTable bang = _bus.LaySoDo();
                flpSoDo.SuspendLayout();
                flpSoDo.Controls.Clear();

                int tangTruoc = -1;
                Control? nutCuoi = null;
                foreach (DataRow dong in bang.Rows)
                {
                    int tang = Convert.ToInt32(dong["Tang"]);
                    if (tang != tangTruoc)
                    {
                        if (nutCuoi != null) flpSoDo.SetFlowBreak(nutCuoi, true);   // xuống hàng
                        var lblTang = new Label
                        {
                            Text = $"Tầng {tang}",
                            Font = new Font(Font, FontStyle.Bold),
                            AutoSize = false,
                            Size = new Size(80, 90),
                            TextAlign = ContentAlignment.MiddleLeft
                        };
                        flpSoDo.Controls.Add(lblTang);
                        tangTruoc = tang;
                    }
                    nutCuoi = TaoNutPhong(dong);
                    flpSoDo.Controls.Add(nutCuoi);
                }
                flpSoDo.ResumeLayout();
                CapNhatTongQuan(bang);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private Button TaoNutPhong(DataRow dong)
        {
            string trangThai = dong["TrangThai"].ToString()!;
            string noiDung = $"{dong["SoPhong"]}\n{dong["TenLoai"]}\n{trangThai}";
            if (dong["TenKhach"] != DBNull.Value)
                noiDung += $"\n{dong["TenKhach"]}";

            var nut = new Button
            {
                Text = noiDung,
                Size = new Size(130, 90),
                Margin = new Padding(4),
                FlatStyle = FlatStyle.Flat,
                BackColor = MauTrangThai.GetValueOrDefault(trangThai, Color.White),
                Tag = dong,                 // gắn dữ liệu của phòng vào nút
                ContextMenuStrip = mnuPhong
            };
            nut.Click += NutPhong_Click;
            nut.MouseDown += (s, e) => _phongDangChon = dong;   // nhớ phòng trước khi menu chuột phải hiện
            return nut;
        }

        private void CapNhatTongQuan(DataTable bang)
        {
            var dem = bang.AsEnumerable()
                .GroupBy(r => r["TrangThai"].ToString())
                .Select(g => $"{g.Key}: {g.Count()}");
            lblTongQuan.Text = $"Tổng {bang.Rows.Count} phòng  |  " + string.Join("  |  ", dem);
        }

        // Bấm chuột trái vào phòng: xem thông tin
        private void NutPhong_Click(object? sender, EventArgs e)
        {
            if (sender is Button nut && nut.Tag is DataRow dong)
            {
                _phongDangChon = dong;
                mnuXemThongTin_Click(sender, e);
            }
        }

        private void mnuXemThongTin_Click(object? sender, EventArgs e)
        {
            if (_phongDangChon == null) return;
            var d = _phongDangChon;
            string thongTin =
                $"Phòng: {d["SoPhong"]} (tầng {d["Tang"]})\n" +
                $"Loại: {d["TenLoai"]} - {TienHelper.DinhDangVND(Convert.ToDecimal(d["GiaTheoDem"]))}/đêm\n" +
                $"Trạng thái: {d["TrangThai"]}";
            if (d["MaDP"] != DBNull.Value)
            {
                thongTin += $"\n\nPhiếu đặt: {d["MaDP"]}\nKhách: {d["TenKhach"]}\n" +
                            $"Từ {Convert.ToDateTime(d["NgayNhanDuKien"]):dd/MM/yyyy} " +
                            $"đến {Convert.ToDateTime(d["NgayTraDuKien"]):dd/MM/yyyy}";
            }
            MessageBox.Show(thongTin, "Thông tin phòng", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void DoiTrangThai(string trangThaiMoi)
        {
            if (_phongDangChon == null) return;
            try
            {
                _bus.CapNhatTrangThai(Convert.ToInt32(_phongDangChon["MaPhong"]), trangThaiMoi);
                VeSoDo();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void mnuDonXong_Click(object? sender, EventArgs e) => DoiTrangThai("Trống");

        private void mnuBaoTri_Click(object? sender, EventArgs e) => DoiTrangThai("Bảo trì");

        private void btnLamMoi_Click(object sender, EventArgs e) => VeSoDo();
    }
}