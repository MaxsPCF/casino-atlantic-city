namespace ControlService.Application.DTOs
{
    public record UploadResponse(int IdCarga, string Estado, string Mensaje);
    public record CargaDto(
        int Id, string NombreArchivo, string Periodo, string Estado,
        int? TotalRegistros, int? RegistrosOk, int? RegistrosFallidos,
        DateTime FechaRegistro, DateTime? FechaFin);
    public record CargaMasivaMensaje(int IdCarga, string RutaArchivo, string Usuario);
}
