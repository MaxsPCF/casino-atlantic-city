namespace ControlService.Domain.Entities
{
    public class DataProcesada
    {
        public int Id { get; set; }
        public int CargaArchivoId { get; set; }
        public string CodigoProducto { get; set; } = string.Empty;
        public string NombreProducto { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public int Precio { get; set; }
        public int Cantidad { get; set; }
        public string Categoria { get; set; } = string.Empty;
        public string Periodo { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; }
    }
}
