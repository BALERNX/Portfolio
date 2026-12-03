using Npgsql;

namespace Portfolio.Data;

// Reads and writes the project's video columns only (images use ProjectImageRepository).
public class MediaRepository
{
    private readonly NpgsqlDataSource _db;

    public MediaRepository(NpgsqlDataSource db)
    {
        _db = db;
    }

    public async Task<string?> GetVideoFileAsync(long projectId)
    {
        await using var cmd = _db.CreateCommand(
            "SELECT video_file_url FROM portfolio.project WHERE project_id = @id;");
        cmd.Parameters.AddWithValue("id", projectId);

        var value = await cmd.ExecuteScalarAsync();
        return value as string;
    }

    // A project has ONE video: a YouTube link or an uploaded file. Pass null for both to remove it.
    public async Task SetVideoAsync(long projectId, string? youTubeUrl, string? fileUrl)
    {
        await using var cmd = _db.CreateCommand("""
            UPDATE portfolio.project
            SET video_url = @youtube,
                video_file_url = @file
            WHERE project_id = @id;
            """);

        cmd.Parameters.AddWithValue("id", projectId);
        cmd.Parameters.AddWithValue("youtube", (object?)youTubeUrl ?? DBNull.Value);
        cmd.Parameters.AddWithValue("file", (object?)fileUrl ?? DBNull.Value);

        await cmd.ExecuteNonQueryAsync();
    }
}
