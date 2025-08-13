using Cuidemoslos.BLL.Contracts;
using Cuidemoslos.BLL.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace Cuidemoslos.Web.Controllers;

[ApiController]
[Route("api/patients/{pacienteId:guid}/mood")]
public class MoodController : ControllerBase
{
    private readonly IMoodManager _mood;
    public MoodController(IMoodManager mood) => _mood = mood;

    public record MoodDto(int Valor, string? Comentario);

    [HttpPost]
    public async Task<IActionResult> Post(Guid pacienteId, [FromBody] MoodDto dto, CancellationToken ct)
    {
        try
        {
            var id = await _mood.RegistrarEstadoAsync(
                new RegistrarEstadoRequest(pacienteId, dto.Valor, dto.Comentario), ct);
            return Created(string.Empty, new { EstadoId = id });
        }
        catch (ArgumentOutOfRangeException ex) { return BadRequest(ex.Message); }
        catch (InvalidOperationException ex) { return Conflict(ex.Message); }
    }
}

