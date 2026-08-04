using ControlService.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace ControlService.Infrastructure.Storage
{
    public class SeaweedFSService : ISeaweedFSService
    {
        private readonly HttpClient _http;
        private readonly string _filerUrl;
        private readonly ILogger<SeaweedFSService> _logger;

        public SeaweedFSService(HttpClient http, IConfiguration config, ILogger<SeaweedFSService> logger)
        {
            _http = http;
            _filerUrl = config["SeaweedFS:FilerUrl"] ?? "http://seaweedfs-filer:8888";
            _logger = logger;
        }

        public async Task<string> UploadAsync(Stream fileStream, string fileName)
        {
            var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            var path = $"/uploads/{DateTime.UtcNow:yyyy/MM}/{timestamp}_{fileName}";

            using var content = new MultipartFormDataContent();
            using var streamContent = new StreamContent(fileStream);
            content.Add(streamContent, "file", fileName);

            var response = await _http.PostAsync($"{_filerUrl}{path}", content);
            response.EnsureSuccessStatusCode();
            _logger.LogInformation("File uploaded to SeaweedFS at {Path}", path);
            return path;
        }

        public async Task<Stream> DownloadAsync(string filePath)
        {
            var response = await _http.GetAsync($"{_filerUrl}{filePath}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStreamAsync();
        }
    }
}
