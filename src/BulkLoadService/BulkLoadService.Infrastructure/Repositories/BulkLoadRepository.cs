using BulkLoadService.Domain.Entities;
using BulkLoadService.Domain.Interfaces;
using BulkLoadService.Infrastructure.Data;
using Dapper;

namespace BulkLoadService.Infrastructure.Repositories
{
    public class BulkLoadRepository : IBulkLoadRepository
    {
        private readonly DbConnectionFactory _factory;
        public BulkLoadRepository(DbConnectionFactory factory)
            => _factory = factory;

        public async Task UpdateEstadoAsync(int cargaId, string estado)
        {
            using var conn = _factory.CreateConnection();
            await conn.ExecuteAsync("EXEC sp_ActualizarEstadoCarga @Id, @Estado",
                new { Id = cargaId, Estado = estado });
        }

        public async Task<(bool Insertado, string Motivo)> InsertarDataAsync(int cargaId, ExcelRow row)
        {
            using var conn = _factory.CreateConnection();
            var result = await conn.QueryFirstOrDefaultAsync<dynamic>(
                "EXEC sp_InsertarDataProcesada @CargaArchivoId, @CodigoProducto, @NombreProducto, @Descripcion, @Precio, @Cantidad, @Categoria, @Periodo",
                new
                {
                    CargaArchivoId = cargaId,
                    row.CodigoProducto,
                    row.NombreProducto,
                    row.Descripcion,
                    row.Precio,
                    row.Cantidad,
                    row.Categoria,
                    row.Periodo
                });
            return (result?.Insertado == 1, (string)(result?.Motivo ?? "Error"));
        }

        public async Task InsertarFallidoAsync(int cargaId, int? fila, string? codigo,
            string motivo, string? datosOriginales)
        {
            using var conn = _factory.CreateConnection();
            await conn.ExecuteAsync(
                @"INSERT INTO AuditoriaFallidos
                    (CargaArchivoId, NumeroFila, CodigoProducto, MotivoFallo, DatosOriginales)
                  VALUES (@CargaArchivoId, @NumeroFila, @CodigoProducto, @MotivoFallo, @DatosOriginales)",
                new
                {
                    CargaArchivoId = cargaId,
                    NumeroFila = fila,
                    CodigoProducto = codigo,
                    MotivoFallo = motivo,
                    DatosOriginales = datosOriginales
                });
        }

        public async Task UpdateResumenAsync(int cargaId, int total, int ok, int fallidos)
        {
            using var conn = _factory.CreateConnection();
            await conn.ExecuteAsync(
                "UPDATE CargaArchivo SET TotalRegistros=@Total, RegistrosOk=@Ok, RegistrosFallidos=@Fallidos WHERE Id=@Id",
                new { Id = cargaId, Total = total, Ok = ok, Fallidos = fallidos });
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
    }
}
