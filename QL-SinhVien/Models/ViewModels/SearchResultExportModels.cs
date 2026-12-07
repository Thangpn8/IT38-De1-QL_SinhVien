namespace QLSinhVien.Models.ViewModels;

public sealed record StudentSearchExportRow(
    string StudentCode, string FullName, string Department, string Cohort,
    string ClassCode, string? Email);
