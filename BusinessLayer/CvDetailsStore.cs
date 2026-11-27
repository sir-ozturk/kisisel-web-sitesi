using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Data.SqlClient;

namespace Portfolio.BusinessLayer;

public sealed class SocialProfile
{
    [Required, StringLength(55)] public string Name { get; set; } = "";
    [Required, StringLength(300), RegularExpression(@"(?i)https://[^\s]+")]
    public string Url { get; set; } = "";
}

public sealed class CvDetails
{
    [Required, StringLength(100)] public string Headline { get; set; } = "";
    [StringLength(40)] public string? Phone { get; set; }
    [EmailAddress, StringLength(100)] public string? Email { get; set; }
    [StringLength(100)] public string? Location { get; set; }
    [StringLength(700)] public string? Languages { get; set; }
    [StringLength(700)] public string? Hobbies { get; set; }
    public List<ReferenceEntry> References { get; set; } = [];
    public List<CertificateEntry> Certificates { get; set; } = [];
    [StringLength(300), RegularExpression(@"(?i)https://[^\s]+")] public string? LinkedIn { get; set; }
    [StringLength(300), RegularExpression(@"(?i)https://[^\s]+")] public string? GitHub { get; set; }
    public List<SocialProfile> AdditionalSocialProfiles { get; set; } = [];

    public IEnumerable<SocialProfile> SocialProfiles => EnumerateSocialProfiles(LinkedIn, GitHub, AdditionalSocialProfiles);

    internal static IEnumerable<SocialProfile> EnumerateSocialProfiles(string? linkedIn, string? gitHub,
        IEnumerable<SocialProfile> additional)
    {
        if (!string.IsNullOrWhiteSpace(linkedIn)) yield return new SocialProfile { Name = "LinkedIn", Url = linkedIn };
        if (!string.IsNullOrWhiteSpace(gitHub)) yield return new SocialProfile { Name = "GitHub", Url = gitHub };
        foreach (var profile in additional) yield return profile;
    }

    public bool PublishContact { get; set; }
    [BindNever] public byte[]? Photo { get; set; }
}

public sealed class CvDetailsStore(IConfiguration configuration)
{
    public async Task<CvDetails> GetAsync(CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(configuration.GetConnectionString("Portfolio"));
        await using var command = new SqlCommand("dbo.CvDetails_GetRevision", connection) { CommandType = CommandType.StoredProcedure };
        await connection.OpenAsync(cancellationToken);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken)) throw new InvalidOperationException("CV bilgileri kurulmadı.");
        return new CvDetails
        {
            Headline = reader.GetString(0), Phone = reader.GetString(1), Email = reader.GetString(2),
            Location = reader.GetString(3), Languages = reader.GetString(4), Hobbies = reader.GetString(5),
            References = reader.IsDBNull(6) ? [] : JsonSerializer.Deserialize<List<ReferenceEntry>>(reader.GetString(6))!,
            Certificates = reader.IsDBNull(7) ? [] : JsonSerializer.Deserialize<List<CertificateEntry>>(reader.GetString(7))!,
            LinkedIn = reader.GetString(8), GitHub = reader.GetString(10), PublishContact = reader.GetBoolean(11),
            Photo = reader.IsDBNull(9) ? null : reader.GetFieldValue<byte[]>(9),
            AdditionalSocialProfiles = ReadAdditionalProfiles(reader, 12)
        };
    }

    public async Task<IEnumerable<SocialProfile>> GetSocialLinksAsync(CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(configuration.GetConnectionString("Portfolio"));
        await using var command = new SqlCommand("dbo.CvSocialLinks_Get", connection) { CommandType = CommandType.StoredProcedure };
        await connection.OpenAsync(cancellationToken);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken)
            ? CvDetails.EnumerateSocialProfiles(reader.GetString(0), reader.GetString(1), ReadAdditionalProfiles(reader, 2))
            : [];
    }

    private static List<SocialProfile> ReadAdditionalProfiles(SqlDataReader reader, int column)
    {
        return reader.IsDBNull(column) ? [] : JsonSerializer.Deserialize<List<SocialProfile>>(reader.GetString(column))!;

    }

    public async Task SaveAsync(CvDetails details, bool removePhoto, CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(configuration.GetConnectionString("Portfolio"));
        await using var command = new SqlCommand("dbo.CvDetails_SaveRevision", connection) { CommandType = CommandType.StoredProcedure };
        command.Parameters.Add("@Headline", SqlDbType.NVarChar, 100).Value = details.Headline.Trim();
        command.Parameters.Add("@Phone", SqlDbType.NVarChar, 40).Value = details.Phone?.Trim() ?? "";
        command.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = details.Email?.Trim() ?? "";
        command.Parameters.Add("@Location", SqlDbType.NVarChar, 100).Value = details.Location?.Trim() ?? "";
        command.Parameters.Add("@Languages", SqlDbType.NVarChar, 700).Value = details.Languages ?? "";
        command.Parameters.Add("@Hobbies", SqlDbType.NVarChar, 700).Value = details.Hobbies ?? "";
        command.Parameters.Add("@References", SqlDbType.NVarChar, -1).Value = JsonSerializer.Serialize(details.References);
        command.Parameters.Add("@Certificates", SqlDbType.NVarChar, -1).Value = DBNull.Value;
        command.Parameters.Add("@LinkedIn", SqlDbType.NVarChar, 300).Value = details.LinkedIn?.Trim() ?? "";
        command.Parameters.Add("@GitHub", SqlDbType.NVarChar, 300).Value = details.GitHub?.Trim() ?? "";
        command.Parameters.Add("@AdditionalSocialProfiles", SqlDbType.NVarChar, -1).Value =
            JsonSerializer.Serialize(details.AdditionalSocialProfiles);
        command.Parameters.Add("@PublishContact", SqlDbType.Bit).Value = details.PublishContact;
        command.Parameters.Add("@Photo", SqlDbType.VarBinary, -1).Value = (object?)details.Photo ?? DBNull.Value;
        command.Parameters.Add("@RemovePhoto", SqlDbType.Bit).Value = removePhoto;
        await connection.OpenAsync(cancellationToken);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}
