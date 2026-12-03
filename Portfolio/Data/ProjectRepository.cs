
using Npgsql;
using Portfolio.Models;

namespace Portfolio.Data;

public class ProjectRepository
{
    private readonly NpgsqlDataSource _db;

    public ProjectRepository(NpgsqlDataSource db)
    {
        _db = db;
    }

    private const string SelectSql = """
        SELECT
            p.project_id,
            p.course_id,
            c.code,
            p.title,
            p.summary,
            p.year_completed,
            p.status,
            p.due_date,
            p.video_url,
            (
                SELECT i.url
                FROM portfolio.project_image i
                WHERE i.project_id = p.project_id
                ORDER BY i.sort_order, i.image_id
                LIMIT 1
            ) AS cover_url
        FROM portfolio.project p
        JOIN portfolio.course c
            ON c.course_id = p.course_id
        """;

    private static Project Map(NpgsqlDataReader r)
    {
        return new Project
        {
            ProjectId = r.GetInt64(0),
            CourseId = r.GetInt64(1),
            CourseCode = r.GetString(2),
            Title = r.GetString(3),
            Summary = r.IsDBNull(4) ? null : r.GetString(4),
            YearCompleted = r.GetInt32(5),
            Status = r.GetString(6),
            DueDate = r.IsDBNull(7) ? null : r.GetDateTime(7),
            VideoUrl = r.IsDBNull(8) ? null : r.GetString(8),
            CoverUrl = r.IsDBNull(9) ? null : r.GetString(9)
        };
    }

    public async Task<List<Project>> GetAllAsync()
    {
        var list = new List<Project>();

        await using var cmd = _db.CreateCommand(
            SelectSql + " ORDER BY p.project_id DESC;");

        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
            list.Add(Map(reader));

        return list;
    }

    public async Task<Project?> GetAsync(long id)
    {
        await using var cmd = _db.CreateCommand(
            SelectSql + " WHERE p.project_id = @id;");

        cmd.Parameters.AddWithValue("id", id);

        await using var reader = await cmd.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        return Map(reader);
    }

    public async Task<List<Project>> GetByCourseAsync(long courseId)
    {
        var list = new List<Project>();

        await using var cmd = _db.CreateCommand(
            SelectSql + " WHERE p.course_id = @id ORDER BY p.title;");

        cmd.Parameters.AddWithValue("id", courseId);

        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
            list.Add(Map(reader));

        return list;
    }

    public async Task SaveAsync(Project project, List<string> imageUrls)
    {
        await using var connection = await _db.OpenConnectionAsync();
        await using var transaction =
            await connection.BeginTransactionAsync();

        try
        {
            if (project.ProjectId == 0)
            {
                const string insertSql = """
                    INSERT INTO portfolio.project
                        (course_id, title, summary, year_completed,
                         status, due_date, video_url)
                    VALUES
                        (@course, @title, @summary, @year,
                         @status, @due, @video)
                    RETURNING project_id;
                    """;

                await using var cmd =
                    new NpgsqlCommand(insertSql, connection, transaction);

                AddProjectParameters(cmd, project);

                project.ProjectId =
                    (long)(await cmd.ExecuteScalarAsync())!;
            }
            else
            {
                const string updateSql = """
                    UPDATE portfolio.project
                    SET course_id = @course,
                        title = @title,
                        summary = @summary,
                        year_completed = @year,
                        status = @status,
                        due_date = @due,
                        video_url = @video
                    WHERE project_id = @id;
                    """;

                await using var cmd =
                    new NpgsqlCommand(updateSql, connection, transaction);

                AddProjectParameters(cmd, project);
                cmd.Parameters.AddWithValue("id", project.ProjectId);

                int affected = await cmd.ExecuteNonQueryAsync();

                if (affected == 0)
                    throw new InvalidOperationException(
                        "The project no longer exists.");

                const string deleteImagesSql = """
                    DELETE FROM portfolio.project_image
                    WHERE project_id = @id;
                    """;

                await using var deleteCmd =
                    new NpgsqlCommand(deleteImagesSql, connection, transaction);

                deleteCmd.Parameters.AddWithValue("id", project.ProjectId);
                await deleteCmd.ExecuteNonQueryAsync();
            }

            const string imageSql = """
                INSERT INTO portfolio.project_image
                    (project_id, url, sort_order)
                VALUES
                    (@project, @url, @sort);
                """;

            for (int i = 0; i < imageUrls.Count; i++)
            {
                await using var imageCmd =
                    new NpgsqlCommand(imageSql, connection, transaction);

                imageCmd.Parameters.AddWithValue(
                    "project", project.ProjectId);

                imageCmd.Parameters.AddWithValue(
                    "url", imageUrls[i]);

                imageCmd.Parameters.AddWithValue(
                    "sort", (short)(i + 1));

                await imageCmd.ExecuteNonQueryAsync();
            }

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    private static void AddProjectParameters(
        NpgsqlCommand cmd, Project project)
    {
        cmd.Parameters.AddWithValue("course", project.CourseId);
        cmd.Parameters.AddWithValue("title", project.Title.Trim());

        cmd.Parameters.AddWithValue(
            "summary", (object?)project.Summary ?? DBNull.Value);

        cmd.Parameters.AddWithValue("year", project.YearCompleted);
        cmd.Parameters.AddWithValue("status", project.Status);

        cmd.Parameters.AddWithValue(
            "due", (object?)project.DueDate ?? DBNull.Value);

        cmd.Parameters.AddWithValue(
            "video", (object?)project.VideoUrl ?? DBNull.Value);
    }

    public async Task<bool> DeleteAsync(long id)
    {
        await using var cmd = _db.CreateCommand("""
            DELETE FROM portfolio.project
            WHERE project_id = @id;
            """);

        cmd.Parameters.AddWithValue("id", id);

        return await cmd.ExecuteNonQueryAsync() > 0;
    }
}
