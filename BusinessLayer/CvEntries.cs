using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace Portfolio.BusinessLayer;

public sealed class ExperienceEntry
{
    public Guid Id { get; set; }
    [StringLength(200)] public string? Title { get; set; }
    [StringLength(200)] public string? Company { get; set; }
    [StringLength(150)] public string? Location { get; set; }
    [StringLength(100)] public string? Start { get; set; }
    [StringLength(100)] public string? End { get; set; }
    public bool Current { get; set; }
    [StringLength(3500)] public string? Description { get; set; }

    public string Dates => CvEntries.Join(" – ", Start, Current ? "devam ediyor" : End);
    public string Summary => CvEntries.Join(" · ", Title, Company, Dates, Location);

    internal static List<ExperienceEntry> FromLegacy(string experience, string descriptions)
    {
        var notes = CvEntries.Lines(descriptions).Select(line => line.Split('|', 2, StringSplitOptions.TrimEntries))
            .Where(parts => parts.Length == 2)
            .ToLookup(parts => parts[0], parts => parts[1], StringComparer.Create(CultureInfo.GetCultureInfo("tr-TR"), true));
        return CvEntries.Lines(experience).Select((line, index) =>
        {
            var parts = line.Split(" · ", 3, StringSplitOptions.TrimEntries);
            var dates = (parts.ElementAtOrDefault(2) ?? "").Split('–', 2, StringSplitOptions.TrimEntries);
            var end = dates.ElementAtOrDefault(1);
            var current = string.Equals(end, "devam ediyor", StringComparison.OrdinalIgnoreCase);
            return new ExperienceEntry
            {
                Id = new Guid(SHA256.HashData(Encoding.UTF8.GetBytes($"{index}:{line}")).AsSpan(0, 16)),
                Title = parts[0], Company = parts.ElementAtOrDefault(1),
                Location = parts.ElementAtOrDefault(1) == "Neden Tekstil" &&
                    dates[0] is ("Haziran 2026" or "Ekim 2024" or "Temmuz 2023") ? "Avcılar, İstanbul" : null,
                Start = dates[0], End = current ? null : end, Current = current,
                Description = notes[parts[0]].FirstOrDefault()
            };
        }).ToList();
    }
}

public sealed class EducationEntry
{
    [StringLength(200)] public string? School { get; set; }
    [StringLength(200)] public string? Department { get; set; }
    [StringLength(100)] public string? Start { get; set; }
    [StringLength(100)] public string? End { get; set; }
    public string Dates => CvEntries.Join(" – ", Start, End);

    internal static EducationEntry FromLegacy(string line)
    {
        var parts = line.Split(" · ", 3, StringSplitOptions.TrimEntries);
        var dates = (parts.ElementAtOrDefault(2) ?? "").Split('–', 2, StringSplitOptions.TrimEntries);
        return new EducationEntry
        {
            School = parts.ElementAtOrDefault(1) ?? parts[0],
            Department = parts.Length > 1 ? parts[0] : null,
            Start = dates[0], End = dates.ElementAtOrDefault(1)
        };
    }
}

public sealed class ReferenceEntry
{
    [StringLength(150)] public string? Name { get; set; }
    [StringLength(150)] public string? Title { get; set; }
    [StringLength(250)] public string? Contact { get; set; }
}

public sealed class CertificateEntry
{
    [StringLength(200)] public string? Name { get; set; }
    [StringLength(200)] public string? Issuer { get; set; }
    [StringLength(100)] public string? Date { get; set; }
}

internal static class CvEntries
{
    internal static string[] Lines(string? value) =>
        value?.Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries) ?? [];

    internal static string Join(string separator, params string?[] values) =>
        string.Join(separator, values.Where(value => !string.IsNullOrWhiteSpace(value)).Select(value => value!.Trim()));
}
