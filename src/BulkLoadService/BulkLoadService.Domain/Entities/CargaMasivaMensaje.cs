namespace BulkLoadService.Domain.Entities
{
    public class CargaMasivaMensaje
    {
        public int IdCarga { get; set; }
        public string RutaArchivo { get; set; } = string.Empty;
        public string Usuario { get; set; } = string.Empty;
    }
}
