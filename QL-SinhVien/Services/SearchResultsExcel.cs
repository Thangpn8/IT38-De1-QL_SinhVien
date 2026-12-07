using ClosedXML.Excel;
using QLSinhVien.Models.ViewModels;

namespace QLSinhVien.Services;

/// <summary>Generates .xlsx downloads from full filtered result sets.</summary>
public static class SearchResultsExcel
{
    public static byte[] CreateStudents(IReadOnlyList<StudentSearchExportRow> rows)
    {
        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add("Kết quả sinh viên");
        WriteHeader(sheet, "Mã sinh viên", "Họ và tên", "Khoa", "Khóa", "Lớp", "Email");
        var row = 2;
        foreach (var item in rows)
        {
            WriteText(sheet, row, 1, item.StudentCode); WriteText(sheet, row, 2, item.FullName);
            WriteText(sheet, row, 3, item.Department); WriteText(sheet, row, 4, item.Cohort);
            WriteText(sheet, row, 5, item.ClassCode); WriteText(sheet, row, 6, item.Email ?? string.Empty); row++;
        }
        Finish(sheet, row - 1, 20, 30, 32, 20, 20, 36);
        return Save(workbook);
    }

    public static byte[] CreateCatalog(string kind, string label, IReadOnlyList<CatalogRow> rows)
    {
        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add(label);
        switch (kind)
        {
            case "khoa": WriteHeader(sheet, "Mã khoa", "Tên khoa"); break;
            case "khoahoc": WriteHeader(sheet, "Mã khóa", "Tên khóa", "Năm bắt đầu"); break;
            case "lop": WriteHeader(sheet, "Mã lớp", "Tên lớp", "Khoa", "Khóa"); break;
            default: throw new ArgumentOutOfRangeException(nameof(kind));
        }
        var row = 2;
        foreach (var item in rows)
        {
            WriteText(sheet, row, 1, item.Code); WriteText(sheet, row, 2, item.Name);
            if (kind == "khoahoc") sheet.Cell(row, 3).Value = item.StartYear ?? 0;
            if (kind == "lop") { WriteText(sheet, row, 3, item.Department ?? string.Empty); WriteText(sheet, row, 4, item.Cohort ?? string.Empty); }
            row++;
        }
        var columns = kind switch { "khoa" => 2, "khoahoc" => 3, "lop" => 4, _ => 2 };
        Finish(sheet, row - 1, Enumerable.Repeat(30, columns).ToArray());
        return Save(workbook);
    }

    private static void WriteHeader(IXLWorksheet sheet, params string[] headers)
    {
        for (var column = 0; column < headers.Length; column++) WriteText(sheet, 1, column + 1, headers[column]);
        var header = sheet.Range(1, 1, 1, headers.Length);
        header.Style.Font.Bold = true; header.Style.Font.FontColor = XLColor.White;
        header.Style.Fill.BackgroundColor = XLColor.FromHtml("#234A45");
        sheet.SheetView.FreezeRows(1);
    }

    // Strings from users/catalog are explicitly stored as text, never formulas.
    private static void WriteText(IXLWorksheet sheet, int row, int column, string value) => sheet.Cell(row, column).Value = value;

    private static void Finish(IXLWorksheet sheet, int lastRow, params int[] widths)
    {
        for (var column = 0; column < widths.Length; column++) sheet.Column(column + 1).Width = widths[column];
        if (lastRow > 1) sheet.Range(1, 1, lastRow, widths.Length).SetAutoFilter();
    }

    private static byte[] Save(XLWorkbook workbook)
    {
        using var stream = new MemoryStream(); workbook.SaveAs(stream); return stream.ToArray();
    }
}
