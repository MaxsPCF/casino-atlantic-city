using ControlService.Domain.Constants;

namespace ControlService.Domain.Entities
{
    public class CargaArchivo
    {
        public int Id { get; set; }
        public string NombreArchivo { get; set; } = string.Empty;
        public string? RutaSeaweed { get; set; }
        public string Usuario { get; set; } = string.Empty;
        public int UsuarioId { get; set; }
        public string Periodo { get; set; } = string.Empty;
        public string Estado { get; set; } = EstadoCarga.Pendiente;
        public int? TotalRegistros { get; set; }
        public int? RegistrosOk { get; set; }
        public int? RegistrosFallidos { get; set; }
        public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
        public DateTime? FechaInicioProceso { get; set; }
        public DateTime? FechaFin { get; set; }
        public string? MensajeError { get; set; }
    }
}
