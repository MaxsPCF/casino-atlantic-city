namespace BulkLoadService.Domain.Interfaces
{
    public interface ISeaweedFSDownloader
    {
        Task<Stream> DownloadAsync(string filePath);
    }
}
