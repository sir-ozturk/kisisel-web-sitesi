using System.Data;
using Microsoft.Data.SqlClient;

namespace Portfolio.BusinessLayer;

public sealed record Project(string Slug, string Title, string DetailTitle, string Status,
    string Summary, string Description, string ResultHeading, string Result, string RepositoryUrl);

public sealed class Projects(IConfiguration configuration)
{
    public async Task<IReadOnlyList<Project>> GetPublishedAsync(string? slug, CancellationToken cancellationToken)
    {
        var connectionString = configuration.GetConnectionString("Portfolio")
            ?? throw new InvalidOperationException("Portfolio veritabanı bağlantısı yapılandırılmadı.");
        await using var connection = new SqlConnection(connectionString);
        await using var command = new SqlCommand("dbo.Projects_GetPublished", connection);
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.Add("@Slug", SqlDbType.NVarChar, 100).Value = (object?)slug ?? DBNull.Value;

        await connection.OpenAsync(cancellationToken);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var projects = new List<Project>();
        while (await reader.ReadAsync(cancellationToken))
        {
            projects.Add(new Project(reader.GetString(0), reader.GetString(1), reader.GetString(2),
                reader.GetString(3), reader.GetString(4), reader.GetString(5), reader.GetString(6),
                reader.GetString(7), reader.GetString(8)));
        }
        return projects;
    }

    public async Task<IReadOnlyList<ProjectForm>> GetForAdminAsync(string? slug, CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(configuration.GetConnectionString("Portfolio"));
        await using var command = new SqlCommand("dbo.Projects_GetForAdmin", connection) { CommandType = CommandType.StoredProcedure };
        command.Parameters.Add("@Slug", SqlDbType.NVarChar, 100).Value = (object?)slug ?? DBNull.Value;
        await connection.OpenAsync(cancellationToken);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var results = new List<ProjectForm>();
        while (await reader.ReadAsync(cancellationToken))
        {
            results.Add(new ProjectForm
            {
                Slug = reader.GetString(0), Title = reader.GetString(1), DetailTitle = reader.GetString(2),
                Status = reader.GetString(3), Summary = reader.GetString(4), Description = reader.GetString(5),
                ResultHeading = reader.GetString(6), Result = reader.GetString(7), RepositoryUrl = reader.GetString(8),
                IsPublished = reader.GetBoolean(9), SortOrder = reader.GetInt32(10),
                IncludeInCv = reader.GetBoolean(11), CvSummary = reader.IsDBNull(12) ? null : reader.GetString(12)
            });
        }
        return results;
    }

    public async Task<bool> SaveAsync(ProjectForm form, bool create, CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(configuration.GetConnectionString("Portfolio"));
        await using var command = new SqlCommand("dbo.Projects_Save", connection) { CommandType = CommandType.StoredProcedure };
        command.Parameters.Add("@Slug", SqlDbType.NVarChar, 100).Value = form.Slug;
        command.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = form.Title;
        command.Parameters.Add("@DetailTitle", SqlDbType.NVarChar, 300).Value = form.DetailTitle;
        command.Parameters.Add("@Status", SqlDbType.NVarChar, 80).Value = form.Status;
        command.Parameters.Add("@Summary", SqlDbType.NVarChar, 500).Value = form.Summary;
        command.Parameters.Add("@Description", SqlDbType.NVarChar, 1500).Value = form.Description;
        command.Parameters.Add("@ResultHeading", SqlDbType.NVarChar, 100).Value = form.ResultHeading;
        command.Parameters.Add("@Result", SqlDbType.NVarChar, 1500).Value = form.Result;
        command.Parameters.Add("@RepositoryUrl", SqlDbType.NVarChar, 300).Value = form.RepositoryUrl;
        command.Parameters.Add("@IsPublished", SqlDbType.Bit).Value = form.IsPublished;
        command.Parameters.Add("@SortOrder", SqlDbType.Int).Value = form.SortOrder;
        command.Parameters.Add("@Create", SqlDbType.Bit).Value = create;
        command.Parameters.Add("@IncludeInCv", SqlDbType.Bit).Value = form.IncludeInCv;
        command.Parameters.Add("@CvSummary", SqlDbType.NVarChar, 500).Value =
            string.IsNullOrWhiteSpace(form.CvSummary) ? DBNull.Value : form.CvSummary.Trim();
        await connection.OpenAsync(cancellationToken);
        try
        {
            return (int)(await command.ExecuteScalarAsync(cancellationToken))! == 1;
        }
        catch (SqlException exception) when (create && exception.Number is 2601 or 2627)
        {
            return false;
        }
    }

    public async Task<IReadOnlyList<CvProject>> GetForCvAsync(CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(configuration.GetConnectionString("Portfolio"));
        await using var command = new SqlCommand("dbo.Projects_GetForCv", connection) { CommandType = CommandType.StoredProcedure };
        await connection.OpenAsync(cancellationToken);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var projects = new List<CvProject>();
        while (await reader.ReadAsync(cancellationToken))
            projects.Add(new CvProject(reader.GetString(0), reader.GetString(1), reader.GetString(2)));
        return projects;
    }
}

public sealed record CvProject(string Title, string Summary, string RepositoryUrl);
