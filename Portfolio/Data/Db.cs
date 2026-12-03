
using Npgsql;

namespace Portfolio.Data;

public static class Db
{
    public static string Describe(PostgresException ex)
    {
        return ex.SqlState switch
        {
            PostgresErrorCodes.UniqueViolation =>
                "This record already exists. Please use a different value.",

            PostgresErrorCodes.ForeignKeyViolation =>
                "This record cannot be changed or deleted because it is being used by another record.",

            PostgresErrorCodes.CheckViolation =>
                "The information does not meet the database rules. Please check your input.",

            _ =>
                "The database could not complete your request. Please try again."
        };
    }
}
