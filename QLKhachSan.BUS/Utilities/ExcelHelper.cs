using System.Data;
using ClosedXML.Excel;

namespace QLKhachSan.BUS.Utilities;

public static class ExcelHelper
{
    // Xuất 1 DataTable ra file .xlsx (dòng tiêu đề in đậm, tự giãn cột)
    public static void XuatExcel(DataTable bang, string duongDan, string tenSheet = "DuLieu")
    {
        if (bang.Rows.Count == 0)
            throw new ArgumentException("Không có dữ liệu để xuất.");

        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add(bang, tenSheet);
        ws.Row(1).Style.Font.Bold = true;
        ws.Columns().AdjustToContents();
        wb.SaveAs(duongDan);
    }
}