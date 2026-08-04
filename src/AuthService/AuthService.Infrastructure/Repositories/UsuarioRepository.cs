using AuthService.Domain.Entities;
using AuthService.Domain.Interfaces;
using AuthService.Infrastructure.Data;
using Dapper;

namespace AuthService.Infrastructure.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly DbConnectionFactory _factory;
        public UsuarioRepository(DbConnectionFactory factory) => _factory = factory;

        public async Task<Usuario?> GetByEmailAsync(string email)
        {
            using var conn = _factory.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<Usuario>(
                "SELECT * FROM Usuarios WHERE Email = @Email AND Activo = 1",
                new { Email = email });
        }

        public async Task<Usuario?> GetByIdAsync(int id)
        {
            using var conn = _factory.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<Usuario>(
                "SELECT * FROM Usuarios WHERE Id = @Id AND Activo = 1",
                new { Id = id });
        }

        public async Task<IEnumerable<Usuario>> GetAllAsync()
        {
            using var conn = _factory.CreateConnection();
            return await conn.QueryAsync<Usuario>("SELECT * FROM Usuarios");
        }
    }
}
