using Npgsql;

namespace Portfolio.Data;

public static class Db
{
    public static NpgsqlParameter P(string name, object? value) =>
        new NpgsqlParameter(name, value ?? DBNull.Value);

    public static string? Str(this NpgsqlDataReader r, int i) =>
        r.IsDBNull(i) ? null : r.GetString(i);

    // Turns a refusal from PostgreSQL into a message for the page
    public static string Describe(PostgresException ex) => ex.ConstraintName switch
    {
        "uq_course_code" => "A course with that code already exists.",
        "ck_course_code_format" => "Course code must be capital letters then digits, e.g. DBMWEB1.",
        "ck_course_title_notblank" => "Title cannot be blank.",
        "uq_project_course_title" => "That course already has a project with this title.",
        "ck_project_year" => "Year must be between 2015 and 2100.",
        "ck_project_status" => "Status must be Not started, In progress or Done.",
        "ck_project_video_url" => "Video must be a YouTube link.",
        "fk_project_course" => "This course still has projects. Delete or move them first.",
        "fk_image_project" => "That project does not exist.",
        "uq_image_project_url" => "The same image URL appears twice for this project. Nothing was saved.",
        "ck_image_url" => "Image URL must start with http(s):// and end in .png, .jpg, .jpeg, .gif, .webp or .svg.",
        "ck_image_sort" => "Sort order cannot be negative.",
        _ => ex.SqlState switch
        {
            PostgresErrorCodes.UniqueViolation => "That value already exists (23505).",
            PostgresErrorCodes.ForeignKeyViolation => "A related record is missing or still in use (23503).",
            PostgresErrorCodes.CheckViolation => "A value is not allowed (23514).",
            _ => "The database refused the request: " + ex.MessageText
        }
    };
}