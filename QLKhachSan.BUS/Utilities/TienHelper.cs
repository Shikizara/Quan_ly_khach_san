using System.Globalization;

namespace QLKhachSan.BUS.Utilities;

public static class TienHelper
{
    // 1500000 -> "1.500.000 ₫"
    public static string DinhDangVND(decimal soTien)
        => soTien.ToString("#,##0", new CultureInfo("vi-VN")) + " ₫";

    private static readonly string[] ChuSo =
        { "không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín" };
    private static readonly string[] DonVi = { "", " nghìn", " triệu", " tỷ" };

    // Đọc 1 nhóm 3 chữ số (0..999)
    private static string DocBaSo(int so, bool docDayDu)
    {
        int tram = so / 100, chuc = so % 100 / 10, donvi = so % 10;
        var kq = new List<string>();
        if (docDayDu || tram > 0) kq.Add(ChuSo[tram] + " trăm");
        if (chuc == 0 && donvi > 0 && (docDayDu || tram > 0)) kq.Add("lẻ");
        else if (chuc == 1) kq.Add("mười");
        else if (chuc > 1) kq.Add(ChuSo[chuc] + " mươi");
        if (donvi > 0)
        {
            if (donvi == 1 && chuc > 1) kq.Add("mốt");
            else if (donvi == 5 && chuc > 0) kq.Add("lăm");
            else kq.Add(ChuSo[donvi]);
        }
        return string.Join(" ", kq);
    }

    // 1250000 -> "Một triệu hai trăm năm mươi nghìn đồng"
    public static string DocSoThanhChu(decimal soTien)
    {
        long so = (long)Math.Round(soTien);
        if (so == 0) return "Không đồng";
        var nhom = new List<int>();
        while (so > 0) { nhom.Add((int)(so % 1000)); so /= 1000; }
        var phan = new List<string>();
        for (int i = nhom.Count - 1; i >= 0; i--)
        {
            if (nhom[i] == 0) continue;
            phan.Add(DocBaSo(nhom[i], i < nhom.Count - 1) + DonVi[i % 4]);
        }
        string kq = string.Join(" ", phan).Trim() + " đồng";
        return char.ToUpper(kq[0]) + kq[1..];
    }
}