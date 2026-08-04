using BulkLoadService.Domain.Entities;

namespace BulkLoadService.Domain.Interfaces
{
    public interface IExcelProcessor
    {
        IEnumerable<ExcelRow> Process(Stream fileStream, string periodo);
    }
}
