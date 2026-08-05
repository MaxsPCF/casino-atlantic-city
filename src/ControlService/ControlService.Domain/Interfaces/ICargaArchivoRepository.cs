using ControlService.Domain.Entities;

namespace ControlService.Domain.Interfaces
{
    public interface ICargaArchivoRepository
    {
        Task<int> CreateAsync(CargaArchivo carga);
        Task<IEnumerable<CargaArchivo>> GetByUsuarioAsync(int usuarioId);
        Task<CargaArchivo?> GetByIdAsync(int id);
        Task<string?> GetEstadoPorPeriodoAsync(string periodo);
        Task UpdateEstadoAsync(int id, string estado);
        Task<(IEnumerable<DataProcesada> Items, int TotalRecords)> GetPagedAsync(int cargaId, int page, int pageSize);
    }
}
