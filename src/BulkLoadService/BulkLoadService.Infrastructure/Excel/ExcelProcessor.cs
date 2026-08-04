using BulkLoadService.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using OfficeOpenXml;

namespace BulkLoadService.Infrastructure.Excel
{
    public class ExcelProcessor : IExcelProcessor
    {
        private readonly ILogger<ExcelProcessor> _logger;

        public ExcelProcessor(ILogger<ExcelProcessor> logger)
        {
            _logger = logger;
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        }

        public IEnumerable<BulkLoadService.Domain.Entities.ExcelRow> Process(Stream fileStream, string defaultPeriodo)
        {
            var rows = new List<BulkLoadService.Domain.Entities.ExcelRow>();
            using var package = new ExcelPackage(fileStream);
            var ws = package.Workbook.Worksheets[0];

            if (ws.Dimension is null)
            {
                _logger.LogWarning("Excel file has no data.");
                return rows;
            }

            int totalRows = ws.Dimension.Rows;
            int totalCols = ws.Dimension.Columns;

            var headers = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (int col = 1; col <= totalCols; col++)
            {
                var header = ws.Cells[1, col].Text?.Trim();
                if (!string.IsNullOrEmpty(header)) headers[header] = col;
            }

            for (int row = 2; row <= totalRows; row++)
            {
                bool rowEmpty = true;
                for (int col = 1; col <= totalCols; col++)
                    if (!string.IsNullOrWhiteSpace(ws.Cells[row, col].Text))
                    { rowEmpty = false; break; }
                if (rowEmpty) continue;

                string GetCell(string colName) =>
                    headers.TryGetValue(colName, out int c)
                        ? ws.Cells[row, c].Text?.Trim() ?? "" : "";

                var excelRow = new BulkLoadService.Domain.Entities.ExcelRow { NumeroFila = row };
                var codigo = GetCell("CodigoProducto");

                if (string.IsNullOrWhiteSpace(codigo))
                {
                    excelRow.EsValida = false;
                    excelRow.MotivoFallo = "CodigoProducto vacío";
                    rows.Add(excelRow);
                    continue;
                }

                excelRow.CodigoProducto = codigo;
                var periodo = GetCell("Periodo");
                excelRow.Periodo = string.IsNullOrWhiteSpace(periodo) ? defaultPeriodo : periodo;
                excelRow.NombreProducto = string.IsNullOrWhiteSpace(GetCell("NombreProducto"))
                    ? "Sin nombre" : GetCell("NombreProducto");
                excelRow.Descripcion = string.IsNullOrWhiteSpace(GetCell("Descripcion"))
                    ? null : GetCell("Descripcion");
                excelRow.Categoria = string.IsNullOrWhiteSpace(GetCell("Categoria"))
                    ? "Sin categoría" : GetCell("Categoria");

                if (decimal.TryParse(GetCell("Precio"),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out var precio))
                    excelRow.Precio = precio;

                if (int.TryParse(GetCell("Cantidad"), out var cantidad))
                    excelRow.Cantidad = cantidad;

                rows.Add(excelRow);
            }

            _logger.LogInformation("Processed {Total} rows ({Valid} valid)",
                rows.Count, rows.Count(r => r.EsValida));
            return rows;
        }
    }
}
