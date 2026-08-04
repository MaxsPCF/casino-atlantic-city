namespace AuthService.Domain.Entities
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Rol { get; set; } = "Operador";
        public bool Activo { get; set; } = true;
        public DateTime FechaCreacion { get; set; }
    }
}
