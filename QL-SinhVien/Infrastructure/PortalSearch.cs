using System.Data.Common;
using System.Globalization;
using System.Text;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace QLSinhVien.Infrastructure;

/// <summary>
/// Accent-insensitive, case-insensitive text matching shared by the student and
/// training-catalog searches. The SQLite function delegates here so matching is
/// identical for database queries and regular .NET calls.
/// </summary>
public static class PortalSearch
{
    public const string FunctionName = "portal_contains_ci";

    public static string NormalizeForSearch(string value)
    {
        var decomposed = value.Normalize(NormalizationForm.FormD);
        var result = new StringBuilder(decomposed.Length);

        foreach (var rune in decomposed.EnumerateRunes())
        {
            var category = Rune.GetUnicodeCategory(rune);
            if (category is UnicodeCategory.NonSpacingMark
                or UnicodeCategory.SpacingCombiningMark
                or UnicodeCategory.EnclosingMark)
                continue;

            // Vietnamese đ/Đ do not decompose into a base letter + combining mark.
            if (rune.Value is 0x0110 or 0x0111)
            {
                result.Append('d');
                continue;
            }

            result.Append(rune.ToString().ToLowerInvariant());
        }

        return result.ToString().Normalize(NormalizationForm.FormC);
    }

    public static bool Contains(string? text, string? term)
    {
        if (text is null || term is null) return false;
        var normalizedText = NormalizeForSearch(text);
        var normalizedTerm = NormalizeForSearch(term);
        return normalizedText.Contains(normalizedTerm, StringComparison.Ordinal);
    }
}

public sealed class SqliteSearchInterceptor : DbConnectionInterceptor
{
    private static void Register(DbConnection connection)
    {
        if (connection is SqliteConnection sqlite)
            sqlite.CreateFunction<string?, string?, bool>(PortalSearch.FunctionName, PortalSearch.Contains, isDeterministic: true);
    }

    public override void ConnectionOpened(DbConnection connection, ConnectionEndEventData eventData) => Register(connection);

    public override Task ConnectionOpenedAsync(DbConnection connection, ConnectionEndEventData eventData,
        CancellationToken cancellationToken = default)
    {
        Register(connection);
        return Task.CompletedTask;
    }
}
