namespace AuthService.Application.DTOs
{
    public record LoginRequest(string Email, string Password);
    public record RefreshTokenRequest(string RefreshToken);
    public record AuthResponse(
        string AccessToken,
        string RefreshToken,
        string Nombre,
        string Email,
        string Rol);

    public record UsuarioDto(int Id, string Email, string Nombre, string Rol, bool Activo);
}
