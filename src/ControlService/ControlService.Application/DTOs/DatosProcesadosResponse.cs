using ControlService.Domain.Entities;

namespace ControlService.Application.DTOs
{
    public class DatosProcesadosResponse
    {
        public int CargaId { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalRecords { get; set; }
        public int TotalPages { get; set; }
        public bool HasNextPage { get; set; }
        public bool HasPreviousPage { get; set; }
        public IEnumerable<DataProcesada> Items { get; set; } = Enumerable.Empty<DataProcesada>();
    }
}
