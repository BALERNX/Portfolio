
using Npgsql;
using Portfolio.Models;

namespace Portfolio.Data;

public class CourseRepository
{
    private readonly NpgsqlDataSource _db;

    public CourseRepository(NpgsqlDataSource db)
    {
        _db = db;
    }

    public async Task<List<Course>> GetAllAsync()
    {
        var list = new List<Course>();

        const string sql = """
            SELECT c.course_id, c.code, c.title, c.term,
                   c.description,
                   COUNT(p.project_id)::int AS project_count
            FROM portfolio.course c
            LEFT JOIN portfolio.project p
                ON p.course_id = c.course_id
            GROUP BY c.course_id
            ORDER BY c.code;
            """;

        await using var cmd = _db.CreateCommand(sql);
        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(new Course
            {
                CourseId = reader.GetInt64(0),
                Code = reader.GetString(1),
                Title = reader.GetString(2),
                Term = reader.GetString(3),
                Description = reader.IsDBNull(4)
                    ? null : reader.GetString(4),
                ProjectCount = reader.GetInt32(5)
            });
        }

        return list;
    }

    public async Task<Course?> GetAsync(long id)
    {
        const string sql = """
            SELECT course_id, code, title, term, description
            FROM portfolio.course
            WHERE course_id = @id;
            """;

        await using var cmd = _db.CreateCommand(sql);
        cmd.Parameters.AddWithValue("id", id);

        await using var reader = await cmd.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        return new Course
        {
            CourseId = reader.GetInt64(0),
            Code = reader.GetString(1),
            Title = reader.GetString(2),
            Term = reader.GetString(3),
            Description = reader.IsDBNull(4)
                ? null : reader.GetString(4)
        };
    }

    public async Task<long> AddAsync(Course course)
    {
        const string sql = """
            INSERT INTO portfolio.course
                (code, title, term, description)
            VALUES
                (@code, @title, @term, @description)
            RETURNING course_id;
            """;

        await using var cmd = _db.CreateCommand(sql);

        cmd.Parameters.AddWithValue("code", course.Code.Trim());
        cmd.Parameters.AddWithValue("title", course.Title.Trim());
        cmd.Parameters.AddWithValue("term", course.Term.Trim());
        cmd.Parameters.AddWithValue("description",
            (object?)course.Description ?? DBNull.Value);

        return (long)(await cmd.ExecuteScalarAsync())!;
    }

    public async Task UpdateAsync(Course course)
    {
        const string sql = """
            UPDATE portfolio.course
            SET code = @code,
                title = @title,
                term = @term,
                description = @description
            WHERE course_id = @id;
            """;

        await using var cmd = _db.CreateCommand(sql);

        cmd.Parameters.AddWithValue("id", course.CourseId);
        cmd.Parameters.AddWithValue("code", course.Code.Trim());
        cmd.Parameters.AddWithValue("title", course.Title.Trim());
        cmd.Parameters.AddWithValue("term", course.Term.Trim());
        cmd.Parameters.AddWithValue("description",
            (object?)course.Description ?? DBNull.Value);

        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<bool> DeleteAsync(long id)
    {
        const string sql = """
            DELETE FROM portfolio.course
            WHERE course_id = @id;
            """;

        await using var cmd = _db.CreateCommand(sql);
        cmd.Parameters.AddWithValue("id", id);

        return await cmd.ExecuteNonQueryAsync() > 0;
    }
}
