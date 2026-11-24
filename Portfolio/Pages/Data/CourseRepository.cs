using Npgsql;
using Portfolio.Models;

namespace Portfolio.Data;

public class CourseRepository
{
    private readonly NpgsqlDataSource _db;
    public CourseRepository(NpgsqlDataSource db) => _db = db;

    private const string Select = @"
        select c.course_id, c.code, c.title, c.term, c.description,
               (select count(*)::int from portfolio.project p where p.course_id = c.course_id)
        from portfolio.course c";

    private static Course Map(NpgsqlDataReader r) => new()
    {
        CourseId = r.GetInt32(0),
        Code = r.GetString(1),
        Title = r.GetString(2),
        Term = r.Str(3),
        Description = r.Str(4),
        ProjectCount = r.GetInt32(5)
    };

    public async Task<List<Course>> GetAllAsync()
    {
        var list = new List<Course>();
        await using var cmd = _db.CreateCommand(Select + " order by c.code");
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync()) list.Add(Map(r));
        return list;
    }

    public async Task<Course?> GetAsync(int id)
    {
        await using var cmd = _db.CreateCommand(Select + " where c.course_id = @id");
        cmd.Parameters.Add(Db.P("id", id));
        await using var r = await cmd.ExecuteReaderAsync();
        return await r.ReadAsync() ? Map(r) : null;
    }

    public async Task<int> AddAsync(Course c)
    {
        await using var cmd = _db.CreateCommand(
            @"insert into portfolio.course (code, title, term, description)
              values (@code, @title, @term, @desc) returning course_id");
        AddParams(cmd, c);
        return (int)(await cmd.ExecuteScalarAsync())!;
    }

    public async Task UpdateAsync(Course c)
    {
        await using var cmd = _db.CreateCommand(
            @"update portfolio.course set code=@code, title=@title, term=@term, description=@desc
              where course_id=@id");
        cmd.Parameters.Add(Db.P("id", c.CourseId));
        AddParams(cmd, c);
        await cmd.ExecuteNonQueryAsync();
    }

    // Throws PostgresException 23503 if the course still has projects
    public async Task<bool> DeleteAsync(int id)
    {
        await using var cmd = _db.CreateCommand("delete from portfolio.course where course_id = @id");
        cmd.Parameters.Add(Db.P("id", id));
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    private static void AddParams(NpgsqlCommand cmd, Course c)
    {
        cmd.Parameters.Add(Db.P("code", c.Code));
        cmd.Parameters.Add(Db.P("title", c.Title));
        cmd.Parameters.Add(Db.P("term", c.Term));
        cmd.Parameters.Add(Db.P("desc", c.Description));
    }
}