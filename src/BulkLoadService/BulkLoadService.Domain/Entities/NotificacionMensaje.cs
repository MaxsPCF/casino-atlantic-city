namespace BulkLoadService.Domain.Entities
{
    public class NotificacionMensaje
    {
        public int IdCarga { get; set; }
        public string Usuario { get; set; } = string.Empty;
        public DateTime FechaFin { get; set; }
        public int TotalRegistros { get; set; }
        public int RegistrosOk { get; set; }
        public int RegistrosFallidos { get; set; }
    }
}
