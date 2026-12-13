using System.Security.Cryptography;
using System.Text;

namespace QLKhachSan.BUS.Utilities;

public static class MatKhauHelper
{
    public static string BamSHA256(string matKhau)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(matKhau));
        return Convert.ToHexString(bytes);
    }
}