using AuthService.Application.DTOs;
using AuthService.Application.UseCases.Queries;
using AuthService.Domain.Interfaces;
using MediatR;

namespace AuthService.Application.UseCases.Queries.Handlers
{
    public class GetUsuariosQueryHandler : IRequestHandler<GetUsuariosQuery, IEnumerable<UsuarioDto>>
    {
        private readonly IUsuarioRepository _userRepo;
        private readonly IDatabaseSeeder _seederRepo;

        public GetUsuariosQueryHandler(IUsuarioRepository userRepo, IDatabaseSeeder seederRepo)
        {
            _userRepo = userRepo;
            _seederRepo = seederRepo;
        }

        public async Task<IEnumerable<UsuarioDto>> Handle(GetUsuariosQuery request, CancellationToken ct)
        {
            //Cargar usuarios pruebas
            var usuariosBD = await _seederRepo.SeedAsync();
            var usuarios = await _userRepo.GetAllAsync();
            return usuarios.Select(u => new UsuarioDto(u.Id, u.Email, u.Nombre, u.Rol, u.Activo));
        }
    }
}
