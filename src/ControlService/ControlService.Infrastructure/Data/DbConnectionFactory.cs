using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace ControlService.Infrastructure.Data
{
    public class DbConnectionFactory
    {
        private readonly string _conn;
        public DbConnectionFactory(IConfiguration cfg)
            => _conn = cfg.GetConnectionString("DefaultConnection")!;
        public SqlConnection CreateConnection() => new(_conn);
    }
}
