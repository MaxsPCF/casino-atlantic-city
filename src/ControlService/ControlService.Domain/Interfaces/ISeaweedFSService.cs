namespace ControlService.Domain.Interfaces
{
    public interface ISeaweedFSService
    {
        Task<string> UploadAsync(Stream fileStream, string fileName);
        Task<Stream> DownloadAsync(string filePath);
    }
}
