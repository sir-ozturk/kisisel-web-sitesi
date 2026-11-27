using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace Portfolio.BusinessLayer;

public sealed class Profile
{
    [Required, StringLength(100)] public string Name { get; set; } = "";
    [Required, StringLength(600)] public string Introduction { get; set; } = "";
    [Required, StringLength(2000)] public string About { get; set; } = "";
    public List<ExperienceEntry> Experiences { get; set; } = [];
    public List<EducationEntry> Educations { get; set; } = [];
    public List<CertificateEntry> Certificates { get; set; } = [];
    [StringLength(1000)] public string? Skills { get; set; }
}

public sealed class ProfileStore(IConfiguration configuration)
{
    public async Task<Profile> GetAsync(CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(configuration.GetConnectionString("Portfolio"));
        await using var command = new SqlCommand("dbo.Profile_GetRevision", connection) { CommandType = CommandType.StoredProcedure };
        await connection.OpenAsync(cancellationToken);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
            throw new InvalidOperationException("Profil kaydı oluşturulmadı.");

        return new Profile
        {
            Name = reader.GetString(0), Introduction = reader.GetString(1), About = reader.GetString(2),
            Experiences = reader.IsDBNull(6) ? ExperienceEntry.FromLegacy(reader.GetString(3), reader.GetString(8))
                : JsonSerializer.Deserialize<List<ExperienceEntry>>(reader.GetString(6))!,
            Educations = reader.IsDBNull(7) ? CvEntries.Lines(reader.GetString(4)).Select(EducationEntry.FromLegacy).ToList()
                : JsonSerializer.Deserialize<List<EducationEntry>>(reader.GetString(7))!,
            Skills = reader.GetString(5),
            Certificates = reader.IsDBNull(9) ? [] : JsonSerializer.Deserialize<List<CertificateEntry>>(reader.GetString(9))!
        };
    }

    public async Task SaveAsync(Profile profile, CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(configuration.GetConnectionString("Portfolio"));
        await using var command = new SqlCommand("dbo.Profile_SaveRevision", connection) { CommandType = CommandType.StoredProcedure };
        command.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = profile.Name;
        command.Parameters.Add("@Introduction", SqlDbType.NVarChar, 600).Value = profile.Introduction;
        command.Parameters.Add("@About", SqlDbType.NVarChar, 2000).Value = profile.About;
        command.Parameters.Add("@Experiences", SqlDbType.NVarChar, -1).Value = JsonSerializer.Serialize(profile.Experiences);
        command.Parameters.Add("@Educations", SqlDbType.NVarChar, -1).Value = JsonSerializer.Serialize(profile.Educations);
        command.Parameters.Add("@Skills", SqlDbType.NVarChar, 1000).Value = profile.Skills ?? "";
        command.Parameters.Add("@Certificates", SqlDbType.NVarChar, -1).Value = JsonSerializer.Serialize(profile.Certificates);
        await connection.OpenAsync(cancellationToken);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}
