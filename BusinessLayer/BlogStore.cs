using System.ComponentModel.DataAnnotations;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Portfolio.BusinessLayer;

public sealed record BlogPost(int Id, string Title, string Body, bool IsPublished, DateTime? PublishedAt);

public sealed class BlogForm
{
    [Required, StringLength(200)] public string Title { get; set; } = "";
    [Required, StringLength(30000)] public string Body { get; set; } = "";
    public bool IsPublished { get; set; }
}

public sealed class BlogStore(IConfiguration configuration)
{
    public async Task<IReadOnlyList<BlogPost>> ReadAsync(int? id, bool publishedOnly, int? limit, CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(configuration.GetConnectionString("Portfolio"));
        await using var command = new SqlCommand("dbo.BlogPosts_Read", connection) { CommandType = CommandType.StoredProcedure };
        command.Parameters.Add("@Id", SqlDbType.Int).Value = (object?)id ?? DBNull.Value;
        command.Parameters.Add("@PublishedOnly", SqlDbType.Bit).Value = publishedOnly;
        command.Parameters.Add("@Limit", SqlDbType.Int).Value = limit ?? int.MaxValue;
        await connection.OpenAsync(cancellationToken);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var posts = new List<BlogPost>();
        while (await reader.ReadAsync(cancellationToken))
            posts.Add(new BlogPost(reader.GetInt32(0), reader.GetString(1), reader.GetString(2),
                reader.GetBoolean(3), reader.IsDBNull(4) ? null : reader.GetDateTime(4)));
        return posts;
    }

    public async Task<int?> SaveAsync(int? id, BlogForm form, CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(configuration.GetConnectionString("Portfolio"));
        await using var command = new SqlCommand("dbo.BlogPosts_Save", connection) { CommandType = CommandType.StoredProcedure };
        command.Parameters.Add("@Id", SqlDbType.Int).Value = (object?)id ?? DBNull.Value;
        command.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = form.Title.Trim();
        command.Parameters.Add("@Body", SqlDbType.NVarChar, -1).Value = form.Body;
        command.Parameters.Add("@IsPublished", SqlDbType.Bit).Value = form.IsPublished;
        await connection.OpenAsync(cancellationToken);
        return (int?)await command.ExecuteScalarAsync(cancellationToken);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(configuration.GetConnectionString("Portfolio"));
        await using var command = new SqlCommand("dbo.BlogPosts_Delete", connection) { CommandType = CommandType.StoredProcedure };
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        await connection.OpenAsync(cancellationToken);
        return (int)(await command.ExecuteScalarAsync(cancellationToken))! == 1;
    }
}
