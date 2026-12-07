using System.Globalization;
using ClosedXML.Excel;
using QLSinhVien.Models.ViewModels;

namespace QLSinhVien.Services;

public static class StudentReportExcel
{
    public static byte[] Create(StudentReportViewModel report, DateTimeOffset exportedAt,
        CancellationToken cancellationToken)
    {
        using var workbook = new XLWorkbook();
        var summary = workbook.Worksheets.Add("Tổng hợp");
        Header(summary, "Chỉ tiêu", "Giá trị");
        Text(summary, 2, 1, "Thời điểm xuất (UTC)");
        Text(summary, 2, 2, exportedAt.UtcDateTime.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
        Text(summary, 3, 1, "Khoa");
        Text(summary, 3, 2, report.DepartmentLabel);
        Text(summary, 4, 1, "Khóa");
        Text(summary, 4, 2, report.CohortLabel);
        Text(summary, 5, 1, "Lớp");
        Text(summary, 5, 2, report.ClassRoomLabel);
        Text(summary, 6, 1, "Tổng số sinh viên");
        summary.Cell(6, 2).Value = report.TotalStudents;
        Text(summary, 7, 1, "Số lớp trong phạm vi lọc");
        summary.Cell(7, 2).Value = report.Classes.Count;
        Text(summary, 8, 1, "Số khoa có lớp trong phạm vi lọc");
        summary.Cell(8, 2).Value = report.ByDepartment.Count;
        Text(summary, 9, 1, "Số khóa có lớp trong phạm vi lọc");
        summary.Cell(9, 2).Value = report.ByCohort.Count;
        summary.Column(1).Width = 42;
        summary.Column(2).Width = 55;
        summary.Column(2).Style.Alignment.WrapText = true;

        WriteGroups(workbook.Worksheets.Add("Theo khoa"), report.ByDepartment, "khoa", cancellationToken);
        WriteGroups(workbook.Worksheets.Add("Theo khóa"), report.ByCohort, "khóa", cancellationToken);
        var classes = workbook.Worksheets.Add("Theo lớp");
        Header(classes, "Mã lớp", "Tên lớp", "Mã khoa", "Tên khoa", "Mã khóa", "Tên khóa", "Số sinh viên");
        int row = 2;
        foreach (var item in report.Classes)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Text(classes, row, 1, item.Code);
            Text(classes, row, 2, item.Name);
            Text(classes, row, 3, item.DepartmentCode);
            Text(classes, row, 4, item.DepartmentName);
            Text(classes, row, 5, item.CohortCode);
            Text(classes, row, 6, item.CohortName);
            classes.Cell(row++, 7).Value = item.StudentCount;
        }
        FinishTable(classes, row - 1, 18, 38, 18, 38, 18, 38, 18);

        cancellationToken.ThrowIfCancellationRequested();
        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    private static void WriteGroups(IXLWorksheet sheet, IReadOnlyList<ReportGroupRow> items,
        string dimension, CancellationToken cancellationToken)
    {
        Header(sheet, $"Mã {dimension}", $"Tên {dimension}", "Số lớp", "Số sinh viên");
        int row = 2;
        foreach (var item in items)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Text(sheet, row, 1, item.Code);
            Text(sheet, row, 2, item.Name);
            sheet.Cell(row, 3).Value = item.ClassCount;
            sheet.Cell(row++, 4).Value = item.StudentCount;
        }
        FinishTable(sheet, row - 1, 18, 44, 14, 18);
    }

    // Catalog labels are written as text values, never as Excel formulas.
    private static void Text(IXLWorksheet sheet, int row, int column, string value) =>
        sheet.Cell(row, column).Value = value;

    private static void Header(IXLWorksheet sheet, params string[] labels)
    {
        for (int i = 0; i < labels.Length; i++) Text(sheet, 1, i + 1, labels[i]);
        var header = sheet.Range(1, 1, 1, labels.Length);
        header.Style.Font.Bold = true;
        header.Style.Font.FontColor = XLColor.White;
        header.Style.Fill.BackgroundColor = XLColor.FromHtml("#234A45");
        sheet.SheetView.FreezeRows(1);
    }

    private static void FinishTable(IXLWorksheet sheet, int lastRow, params int[] widths)
    {
        for (int i = 0; i < widths.Length; i++) sheet.Column(i + 1).Width = widths[i];
        if (lastRow > 1) sheet.Range(1, 1, lastRow, widths.Length).SetAutoFilter();
    }
}
