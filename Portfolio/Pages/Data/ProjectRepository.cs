using Npgsql;
using Portfolio.Models;

namespace Portfolio.Data;

public class ProjectRepository
{
    private readonly NpgsqlDataSource _db;
    public ProjectRepository(NpgsqlDataSource db) => _db = db;

    private const string Select = @"
        select p.project_id, p.course_id, c.code, p.title, p.summary, p.video_url,
               p.year_completed::int,
               (select count(*)::int from portfolio.project_image i where i.project_id = p.project_id),
               (select i.url from portfolio.project_image i where i.project_id = p.project_id
                 order by i.sort_order, i.image_id limit 1),
               (select string_agg(i.url, E'\n' order by i.sort_order, i.image_id)
                  from portfolio.project_image i where i.project_id = p.project_id),
               p.due_date, p.status
        from portfolio.project p
        join portfolio.course c on c.course_id = p.course_id";

    private static Project Map(NpgsqlDataReader r) => new()
    {
        ProjectId = r.GetInt32(0),
        CourseId = r.GetInt32(1),
        CourseCode = r.GetString(2),
        Title = r.GetString(3),
        Summary = r.Str(4),
        VideoUrl = r.Str(5),
        YearCompleted = r.GetInt32(6),
        ImageCount = r.GetInt32(7),
        CoverUrl = r.Str(8),
        ImageUrlsText = r.Str(9),
        DueDate = r.IsDBNull(10) ? null : r.GetDateTime(10),
        Status = r.GetString(11)
    };

    private async Task<List<Project>> QueryAsync(string where, params NpgsqlParameter[] ps)
    {
        var list = new List<Project>();
        await using var cmd = _db.CreateCommand(
            Select + where + " order by p.due_date asc nulls last, p.year_completed desc, p.project_id desc");
        foreach (var p in ps) cmd.Parameters.Add(p);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync()) list.Add(Map(r));
        return list;
    }

    public Task<List<Project>> GetAllAsync() => QueryAsync("");
    public Task<List<Project>> GetByCourseAsync(int courseId) =>
        QueryAsync(" where p.course_id = @cid", Db.P("cid", courseId));
    public async Task<Project?> GetAsync(int id) =>
        (await QueryAsync(" where p.project_id = @id", Db.P("id", id))).FirstOrDefault();

    // ONE transaction: the project and ALL its images are saved, or nothing is.
    // Used for adding a project and for editing its images.
    public async Task<int> SaveAsync(Project p, IEnumerable<string> imageUrls)
    {
        await using NpgsqlConnection conn = await _db.OpenConnectionAsync();
        await using NpgsqlTransaction tx = await conn.BeginTransactionAsync();
        try
        {
            int id = p.ProjectId;
            if (id == 0)
            {
                await using var ins = new NpgsqlCommand(
                    @"insert into portfolio.project
                        (course_id, title, summary, video_url, year_completed, due_date, status)
                      values (@cid, @title, @summary, @video, @year::smallint, @due::date, @status)
                      returning project_id", conn, tx);
                AddParams(ins, p);
                id = (int)(await ins.ExecuteScalarAsync())!;
            }
            else
            {
                await using var upd = new NpgsqlCommand(
                    @"update portfolio.project
                      set course_id=@cid, title=@title, summary=@summary, video_url=@video,
                          year_completed=@year::smallint, due_date=@due::date, status=@status
                      where project_id=@id", conn, tx);
                upd.Parameters.Add(Db.P("id", id));
                AddParams(upd, p);
                await upd.ExecuteNonQueryAsync();
            }

            await using (var del = new NpgsqlCommand(
                "delete from portfolio.project_image where project_id = @pid", conn, tx))
            {
                del.Parameters.Add(Db.P("pid", id));
                await del.ExecuteNonQueryAsync();
            }

            int order = 0;
            foreach (var url in imageUrls)      // NO Distinct(): a repeated URL must fail (23505)
            {
                await using var img = new NpgsqlCommand(
                    @"insert into portfolio.project_image (project_id, url, sort_order)
                      values (@pid, @url, @sort::smallint)", conn, tx);
                img.Parameters.Add(Db.P("pid", id));
                img.Parameters.Add(Db.P("url", url));
                img.Parameters.Add(Db.P("sort", order++));
                await img.ExecuteNonQueryAsync();
            }

            await tx.CommitAsync();
            return id;
        }
        catch
        {
            await tx.RollbackAsync();   // nothing is saved
            throw;                      // the controller shows the message
        }
    }

    // Images go too (ON DELETE CASCADE)
    public async Task<bool> DeleteAsync(int id)
    {
        await using var cmd = _db.CreateCommand("delete from portfolio.project where project_id = @id");
        cmd.Parameters.Add(Db.P("id", id));
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    private static void AddParams(NpgsqlCommand cmd, Project p)
    {
        cmd.Parameters.Add(Db.P("cid", p.CourseId));
        cmd.Parameters.Add(Db.P("title", p.Title));
        cmd.Parameters.Add(Db.P("summary", p.Summary));
        cmd.Parameters.Add(Db.P("video", p.VideoUrl));
        cmd.Parameters.Add(Db.P("year", p.YearCompleted));
        cmd.Parameters.Add(Db.P("due", p.DueDate));
        cmd.Parameters.Add(Db.P("status", p.Status));
    }
}