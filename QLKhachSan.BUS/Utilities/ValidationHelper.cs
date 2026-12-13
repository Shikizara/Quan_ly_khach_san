using System.Text.RegularExpressions;

namespace QLKhachSan.BUS.Utilities;

public static class ValidationHelper
{
    public static bool LaCCCDHopLe(string? cccd)
        => !string.IsNullOrWhiteSpace(cccd) && Regex.IsMatch(cccd, @"^\d{12}$");

    public static bool LaSoDienThoaiHopLe(string? sdt)
        => !string.IsNullOrWhiteSpace(sdt) && Regex.IsMatch(sdt, @"^0\d{9}$");

    public static bool LaEmailHopLe(string? email)
        => string.IsNullOrWhiteSpace(email)
           || Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
}