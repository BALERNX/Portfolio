using Npgsql;
using Portfolio.Models;

namespace Portfolio.Data;

public class ProjectImageRepository
{
    private readonly NpgsqlDataSource _db;
    public ProjectImageRepository(NpgsqlDataSource db) => _db = db;

    private const string Select = @"
        select i.image_id, i.project_id, i.url, i.sort_order::int, p.title
        from portfolio.project_image i
        join portfolio.project p on p.project_id = i.project_id";

    private static ProjectImage Map(NpgsqlDataReader r) => new()
    {
        ImageId = r.GetInt32(0),
        ProjectId = r.GetInt32(1),
        Url = r.GetString(2),
        SortOrder = r.GetInt32(3),
        ProjectTitle = r.GetString(4)
    };

    private async Task<List<ProjectImage>> QueryAsync(string where, string order, params NpgsqlParameter[] ps)
    {
        var list = new List<ProjectImage>();
        await using var cmd = _db.CreateCommand(Select + where + order);
        foreach (var p in ps) cmd.Parameters.Add(p);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync()) list.Add(Map(r));
        return list;
    }

    public Task<List<ProjectImage>> GetAllAsync() =>
        QueryAsync("", " order by p.title, i.sort_order, i.image_id");

    public Task<List<ProjectImage>> ByProjectAsync(int projectId) =>
        QueryAsync(" where i.project_id = @pid", " order by i.sort_order, i.image_id", Db.P("pid", projectId));

    public async Task<ProjectImage?> GetAsync(int id) =>
        (await QueryAsync(" where i.image_id = @id", "", Db.P("id", id))).FirstOrDefault();

    public async Task<int> AddAsync(ProjectImage img)
    {
        await using var cmd = _db.CreateCommand(
            @"insert into portfolio.project_image (project_id, url, sort_order)
              values (@pid, @url, @sort::smallint) returning image_id");
        cmd.Parameters.Add(Db.P("pid", img.ProjectId));
        cmd.Parameters.Add(Db.P("url", img.Url));
        cmd.Parameters.Add(Db.P("sort", img.SortOrder));
        return (int)(await cmd.ExecuteScalarAsync())!;
    }

    public async Task UpdateAsync(ProjectImage img)
    {
        await using var cmd = _db.CreateCommand(
            @"update portfolio.project_image
              set project_id=@pid, url=@url, sort_order=@sort::smallint where image_id=@id");
        cmd.Parameters.Add(Db.P("id", img.ImageId));
        cmd.Parameters.Add(Db.P("pid", img.ProjectId));
        cmd.Parameters.Add(Db.P("url", img.Url));
        cmd.Parameters.Add(Db.P("sort", img.SortOrder));
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await using var cmd = _db.CreateCommand("delete from portfolio.project_image where image_id = @id");
        cmd.Parameters.Add(Db.P("id", id));
        return await cmd.ExecuteNonQueryAsync() > 0;
    }
}