using ControlService.API.Models;
using ControlService.Application.UseCases.Commands;
using ControlService.Application.UseCases.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;

namespace ControlService.API.Controllers;

[ApiController]
[Route("upload")]
[Authorize]
public class UploadController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<UploadController> _logger;

    public UploadController(IMediator mediator, ILogger<UploadController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpPost]
    [EnableRateLimiting("upload")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Upload([FromForm] UploadRequest request)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                     ?? User.FindFirst("sub")?.Value ?? "0");
        var userEmail = User.FindFirst(ClaimTypes.Email)?.Value
                     ?? User.FindFirst("email")?.Value ?? "";

        _logger.LogInformation("Upload request from {Email} for period {Periodo}", userEmail, request.Periodo);

        var result = await _mediator.Send(new UploadFileCommand(request.File, request.Periodo, userId, userEmail));
        return Ok(result);
    }


    [HttpGet("historial")]
    public async Task<IActionResult> GetHistorial()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                     ?? User.FindFirst("sub")?.Value ?? "0");
        var result = await _mediator.Send(new GetHistorialQuery(userId));
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetCarga(int id)
    {
        var result = await _mediator.Send(new GetCargaDetalleQuery(id));
        if (result is null) return NotFound();
        return Ok(result);
    }

    [HttpGet("{id:int}/datos")]
    public async Task<IActionResult> GetDatos(int id, [FromQuery] int page = 1, [FromQuery] int size = 50)
    {
        var result = await _mediator.Send(new GetDatosProcesadosQuery(id, page, size));
        return Ok(result);
    }
}
