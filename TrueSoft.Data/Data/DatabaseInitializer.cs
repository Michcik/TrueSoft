using Dapper;
using System;
using System.Data.SqlClient;
using System.Threading.Tasks;

public class DatabaseInitializer
{
    private readonly string _connectionString;

    public DatabaseInitializer(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task InitializeAsync()
    {
        using (var connection = new SqlConnection(_connectionString))
        {

            try
            {
                await connection.OpenAsync();

                // Verify tables exist
                const string checkTablesSQL = @"
                SELECT COUNT(*) 
                FROM INFORMATION_SCHEMA.TABLES 
                WHERE TABLE_NAME IN ('Products', 'Categories')";

                var tableCount = await connection.ExecuteScalarAsync<int>(checkTablesSQL);

                if (tableCount < 2)
                {
                    throw new Exception("Database tables not found. Please publish the TrueSoft.Database project first.");
                }
            }
            catch (SqlException ex)
            {
                throw new Exception($"Database failed: {ex.Message}\n\nPublish TrueSoft.Database project first!", ex);
            }
        }
    }
}
