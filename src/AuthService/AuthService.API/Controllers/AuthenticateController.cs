using AuthService.Application.DTOs;
using AuthService.Application.UseCases.Commands;
using AuthService.Application.UseCases.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.API.Controllers
{
    [ApiController]
    [Route("auth")]
    public class AuthenticateController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<AuthenticateController> _logger;

        public AuthenticateController(IMediator mediator, ILogger<AuthenticateController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            _logger.LogInformation("Login attempt for {Email}", request.Email);
            var result = await _mediator.Send(new LoginCommand(request.Email, request.Password));
            if (result is null)
                return Unauthorized(new { message = "Credenciales inválidas" });

            return Ok(result);
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequest request)
        {
            var result = await _mediator.Send(new RefreshTokenCommand(request.RefreshToken));
            if (result is null)
                return Unauthorized(new { message = "Refresh token inválido o expirado" });

            return Ok(result);
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] RefreshTokenRequest request)
        {
            await _mediator.Send(new RevokeTokenCommand(request.RefreshToken));
            return Ok(new { message = "Sesión cerrada correctamente" });
        }

        /// <summary>
        /// POST /auth/reseed — Carga los usuarios y sus hashes de pruebas.
        /// </summary>
        [HttpPost("reseed")]
        public async Task<IActionResult> Reseed()
        {
            _logger.LogInformation("Carga inicial de usuarios de pruebas");
            var users = await _mediator.Send(new GetUsuariosQuery());
            return Ok(new
            {
                message = "Hashes regenerados con BCrypt.Net-Next. Intenta login nuevamente.",
                users
            });
        }
    }
}
