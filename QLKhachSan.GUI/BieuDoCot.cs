namespace QLKhachSan.GUI
{
    // Biểu đồ cột tự vẽ bằng GDI+ (không cần thư viện ngoài)
    public class BieuDoCot : Panel
    {
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public string TieuDe { get; set; } = "";
        private string[] _nhan = Array.Empty<string>();
        private decimal[] _giaTri = Array.Empty<decimal>();

        public BieuDoCot()
        {
            DoubleBuffered = true;          // chống nháy khi vẽ lại
            BackColor = Color.White;
            ResizeRedraw = true;
        }

        public void NapDuLieu(string[] nhan, decimal[] giaTri)
        {
            _nhan = nhan;
            _giaTri = giaTri;
            Invalidate();                   // yêu cầu vẽ lại
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            using var fontTieuDe = new Font(Font.FontFamily, 11, FontStyle.Bold);
            g.DrawString(TieuDe, fontTieuDe, Brushes.Black, 10, 6);
            if (_giaTri.Length == 0) return;

            int trai = 70, phai = 20, tren = 40, duoi = 40;
            int rong = Width - trai - phai, cao = Height - tren - duoi;
            if (rong <= 0 || cao <= 0) return;

            decimal max = _giaTri.Max();
            if (max <= 0) max = 1;

            // Trục và 4 vạch chia
            using var butLuoi = new Pen(Color.Gainsboro);
            for (int i = 0; i <= 4; i++)
            {
                int y = tren + cao - cao * i / 4;
                g.DrawLine(butLuoi, trai, y, trai + rong, y);
                string nhanTruc = (max * i / 4 / 1_000_000m).ToString("0.#") + " tr";
                g.DrawString(nhanTruc, Font, Brushes.Gray, 4, y - 8);
            }

            // Các cột
            float oCot = (float)rong / _giaTri.Length;
            float rongCot = oCot * 0.6f;
            using var coCot = new SolidBrush(Color.FromArgb(68, 114, 196));
            for (int i = 0; i < _giaTri.Length; i++)
            {
                float h = (float)(_giaTri[i] / max) * cao;
                float x = trai + i * oCot + (oCot - rongCot) / 2;
                g.FillRectangle(coCot, x, tren + cao - h, rongCot, h);
                var sz = g.MeasureString(_nhan[i], Font);
                g.DrawString(_nhan[i], Font, Brushes.Black, x + (rongCot - sz.Width) / 2, tren + cao + 4);
            }
        }
    }
}