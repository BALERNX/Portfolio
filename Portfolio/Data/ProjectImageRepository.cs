
using Npgsql;
using Portfolio.Models;

namespace Portfolio.Data;

public class ProjectImageRepository
{
    private readonly NpgsqlDataSource _db;

    public ProjectImageRepository(NpgsqlDataSource db)
    {
        _db = db;
    }

    private const string SelectSql = """
        SELECT i.image_id, i.project_id, i.url,
               i.sort_order, p.title
        FROM portfolio.project_image i
        JOIN portfolio.project p
            ON p.project_id = i.project_id
        """;

    private static ProjectImage Map(NpgsqlDataReader r)
    {
        return new ProjectImage
        {
            ImageId = r.GetInt64(0),
            ProjectId = r.GetInt64(1),
            Url = r.GetString(2),
            SortOrder = r.GetInt16(3),
            ProjectTitle = r.GetString(4)
        };
    }

    public async Task<List<ProjectImage>> GetAllAsync()
    {
        var list = new List<ProjectImage>();

        await using var cmd = _db.CreateCommand(
            SelectSql + " ORDER BY p.title, i.sort_order;");

        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
            list.Add(Map(reader));

        return list;
    }

    public async Task<List<ProjectImage>> ByProjectAsync(long projectId)
    {
        var list = new List<ProjectImage>();

        await using var cmd = _db.CreateCommand(
            SelectSql +
            " WHERE i.project_id = @id ORDER BY i.sort_order, i.image_id;");

        cmd.Parameters.AddWithValue("id", projectId);

        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
            list.Add(Map(reader));

        return list;
    }

    public async Task<ProjectImage?> GetAsync(long id)
    {
        await using var cmd = _db.CreateCommand(
            SelectSql + " WHERE i.image_id = @id;");

        cmd.Parameters.AddWithValue("id", id);

        await using var reader = await cmd.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        return Map(reader);
    }

    public async Task<long> AddAsync(ProjectImage image)
    {
        const string sql = """
            INSERT INTO portfolio.project_image
                (project_id, url, sort_order)
            VALUES
                (@project, @url, @sort)
            RETURNING image_id;
            """;

        await using var cmd = _db.CreateCommand(sql);

        cmd.Parameters.AddWithValue("project", image.ProjectId);
        cmd.Parameters.AddWithValue("url", image.Url.Trim());
        cmd.Parameters.AddWithValue("sort", image.SortOrder);

        return (long)(await cmd.ExecuteScalarAsync())!;
    }

    public async Task UpdateAsync(ProjectImage image)
    {
        const string sql = """
            UPDATE portfolio.project_image
            SET project_id = @project,
                url = @url,
                sort_order = @sort
            WHERE image_id = @id;
            """;

        await using var cmd = _db.CreateCommand(sql);

        cmd.Parameters.AddWithValue("id", image.ImageId);
        cmd.Parameters.AddWithValue("project", image.ProjectId);
        cmd.Parameters.AddWithValue("url", image.Url.Trim());
        cmd.Parameters.AddWithValue("sort", image.SortOrder);

        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<bool> DeleteAsync(long id)
    {
        await using var cmd = _db.CreateCommand("""
            DELETE FROM portfolio.project_image
            WHERE image_id = @id;
            """);

        cmd.Parameters.AddWithValue("id", id);

        return await cmd.ExecuteNonQueryAsync() > 0;
    }
}
