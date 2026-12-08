using System.ComponentModel.DataAnnotations;
using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace QLSinhVien.Infrastructure;

/// <summary>
/// Ngày sinh hợp lệ: không ở tương lai và tuổi (tính đủ ngày, tháng theo giờ Việt Nam) nằm trong [MinAge, MaxAge].
/// - Server: kiểm tra khi model binding (ModelState).
/// - Trình duyệt: thêm min/max cho ô input type="date" kèm thông báo tiếng Việt (data-msg-min / data-msg-max).
/// Nhận cả DateTime và DateOnly; để trống thì do [Required] xử lý.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class BirthDateAttribute(int minAge = 16, int maxAge = 70) : ValidationAttribute, IClientModelValidator
{
    public int MinAge { get; } = minAge;
    public int MaxAge { get; } = maxAge;

    /// <summary>Hôm nay theo giờ Việt Nam (UTC+7), không phụ thuộc múi giờ của máy chủ.</summary>
    public static DateOnly TodayInVietnam() => DateOnly.FromDateTime(DateTime.UtcNow.AddHours(7));

    /// <summary>Ngày sinh sớm nhất được chấp nhận (tuổi = MaxAge).</summary>
    public DateOnly Earliest(DateOnly today) => today.AddYears(-MaxAge);

    /// <summary>Ngày sinh muộn nhất được chấp nhận (vừa đủ MinAge tuổi).</summary>
    public DateOnly Latest(DateOnly today) => today.AddYears(-MinAge);

    public override string FormatErrorMessage(string name) =>
        $"{name} không hợp lệ: tuổi phải từ {MinAge} đến {MaxAge}.";

    public override bool IsValid(object? value)
    {
        DateOnly? dob = value switch
        {
            DateOnly d => d,
            DateTime dt => DateOnly.FromDateTime(dt),
            _ => null
        };
        if (dob is null) return true;
        var today = TodayInVietnam();
        return dob >= Earliest(today) && dob <= Latest(today);
    }

    public void AddValidation(ClientModelValidationContext context)
    {
        var today = TodayInVietnam();
        var message = FormatErrorMessage(context.ModelMetadata.GetDisplayName());
        // Giá trị của input date luôn ở dạng yyyy-MM-dd.
        context.Attributes.TryAdd("min", Earliest(today).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        context.Attributes.TryAdd("max", Latest(today).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        context.Attributes.TryAdd("data-val", "true");
        context.Attributes.TryAdd("data-msg-min", message);
        context.Attributes.TryAdd("data-msg-max", message);
    }
}
