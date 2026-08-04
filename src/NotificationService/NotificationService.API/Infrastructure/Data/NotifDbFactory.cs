using Microsoft.Data.SqlClient;

namespace NotificationService.API.Infrastructure.Data
{
    public class NotifDbFactory
    {
        private readonly string _conn;
        public NotifDbFactory(IConfiguration cfg) => _conn = cfg.GetConnectionString("DefaultConnection")!;
        public SqlConnection CreateConnection() => new(_conn);
    }
}
