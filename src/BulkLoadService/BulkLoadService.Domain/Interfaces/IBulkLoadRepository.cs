using BulkLoadService.Domain.Entities;

namespace BulkLoadService.Domain.Interfaces
{
    public interface IBulkLoadRepository
    {
        Task UpdateEstadoAsync(int cargaId, string estado);
        Task<(bool Insertado, string Motivo)> InsertarDataAsync(int cargaId, ExcelRow row);
        Task InsertarFallidoAsync(int cargaId, int? fila, string? codigo, string motivo, string? datosOriginales);
        Task UpdateResumenAsync(int cargaId, int total, int ok, int fallidos);
        Task<string?> GetEstadoPorPeriodoAsync(string periodo);
    }
}
