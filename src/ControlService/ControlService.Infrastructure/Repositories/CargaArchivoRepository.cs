using ControlService.Domain.Entities;
using ControlService.Domain.Interfaces;
using ControlService.Infrastructure.Data;
using Dapper;

namespace ControlService.Infrastructure.Repositories
{
    public class CargaArchivoRepository : ICargaArchivoRepository
    {
        private readonly DbConnectionFactory _factory;
        public CargaArchivoRepository(DbConnectionFactory factory) => _factory = factory;

        public async Task<int> CreateAsync(CargaArchivo carga)
        {
            using var conn = _factory.CreateConnection();
            return await conn.ExecuteScalarAsync<int>(
                @"INSERT INTO CargaArchivo (NombreArchivo, RutaSeaweed, Usuario, UsuarioId, Periodo, Estado)
                  OUTPUT INSERTED.Id
                  VALUES (@NombreArchivo, @RutaSeaweed, @Usuario, @UsuarioId, @Periodo, @Estado)",
                carga);
        }

        public async Task<IEnumerable<CargaArchivo>> GetByUsuarioAsync(int usuarioId)
        {
            using var conn = _factory.CreateConnection();
            return await conn.QueryAsync<CargaArchivo>(
                "EXEC sp_GetCargasByUsuario @UsuarioId", new { UsuarioId = usuarioId });
        }

        public async Task<CargaArchivo?> GetByIdAsync(int id)
        {
            using var conn = _factory.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<CargaArchivo>(
                "SELECT * FROM CargaArchivo WHERE Id = @Id", new { Id = id });
        }

        public async Task<string?> GetEstadoPorPeriodoAsync(string periodo)
        {
            using var conn = _factory.CreateConnection();
            var param = new DynamicParameters();
            param.Add("Periodo", periodo);
            param.Add("Estado", dbType: System.Data.DbType.String, size: 50,
                direction: System.Data.ParameterDirection.Output);
            await conn.ExecuteAsync("EXEC sp_VerificarPeriodo @Periodo, @Estado OUTPUT", param);
            return param.Get<string?>("Estado");
        }

        public async Task UpdateEstadoAsync(int id, string estado)
        {
            using var conn = _factory.CreateConnection();
            await conn.ExecuteAsync(
                "EXEC sp_ActualizarEstadoCarga @Id, @Estado", new { Id = id, Estado = estado });
        }
    }
}
