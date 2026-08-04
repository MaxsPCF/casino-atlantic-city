using BulkLoadService.Domain.Interfaces;
using Microsoft.Extensions.Configuration;

namespace BulkLoadService.Infrastructure.Storage
{
    public class SeaweedFSDownloader : ISeaweedFSDownloader
    {
        private readonly HttpClient _http;
        private readonly string _filerUrl;

        public SeaweedFSDownloader(HttpClient http, IConfiguration config)
        {
            _http = http;
            _filerUrl = config["SeaweedFS:FilerUrl"] ?? "http://seaweedfs-filer:8888";
        }

        public async Task<Stream> DownloadAsync(string filePath)
        {
            var response = await _http.GetAsync($"{_filerUrl}{filePath}");
            response.EnsureSuccessStatusCode();
            var ms = new MemoryStream();
            await (await response.Content.ReadAsStreamAsync()).CopyToAsync(ms);
            ms.Position = 0;
            return ms;
        }
    }
}
