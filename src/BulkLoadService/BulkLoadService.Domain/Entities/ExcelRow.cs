namespace BulkLoadService.Domain.Entities
{
    public class ExcelRow
    {
        public int NumeroFila { get; set; }
        public string CodigoProducto { get; set; } = string.Empty;
        public string NombreProducto { get; set; } = "Sin nombre";
        public string? Descripcion { get; set; }
        public decimal Precio { get; set; } = 0;
        public int Cantidad { get; set; } = 0;
        public string Categoria { get; set; } = "Sin categoría";
        public string Periodo { get; set; } = string.Empty;
        public bool EsValida { get; set; } = true;
        public string? MotivoFallo { get; set; }
    }
}
