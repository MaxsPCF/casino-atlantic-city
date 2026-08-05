namespace ControlService.API.Models
{
    public class UploadRequest
    {
        public IFormFile File { get; set; }
        public string Periodo { get; set; }
    }
}
