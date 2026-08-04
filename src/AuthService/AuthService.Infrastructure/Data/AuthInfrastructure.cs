using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace AuthService.Infrastructure.Data
{
    public class DbConnectionFactory
    {
        private readonly string _conn;
        public DbConnectionFactory(IConfiguration cfg)
            => _conn = cfg.GetConnectionString("DefaultConnection")!;
        public SqlConnection CreateConnection() => new(_conn);
    }

    public static class DatabaseInitializer
    {
        public static async Task InitializeAsync(DbConnectionFactory factory)
        {
            using var conn = factory.CreateConnection();
            await conn.OpenAsync();
        }
    }
}
