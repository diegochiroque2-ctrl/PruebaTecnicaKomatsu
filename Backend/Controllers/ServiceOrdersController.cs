using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Backend.Data;
using Backend.Services;
using Backend.Domain;
using Backend.Dtos;

namespace Backend.Controllers;

[ApiController]
[Route("api/service-orders")]
public class ServiceOrdersController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IWorkService _work;

    public ServiceOrdersController(AppDbContext db, IWorkService work)
    {
        _db = db;
        _work = work;
    }
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? status)
    {
        IQueryable<ServiceOrder> q = _db.ServiceOrders.AsNoTracking();

        if (Enum.TryParse<OsStatus>(status, true, out var s))
            q = q.Where(x => x.Status == s);

        var data = await q
            .OrderBy(x => x.Id)
            .Take(500)
            .ToListAsync();

        return Ok(data.Select(x => new
        {
            x.Id,
            x.Status,
            x.CurrentStage,
            x.StartedAt,
            x.FinishedAt
        }));
    }
    [HttpPost("start")]
    public async Task<IActionResult> Start([FromBody] StartDto dto)
    {
        if (dto.OrderIds == null || !dto.OrderIds.Any())
            return BadRequest("Debe indicar al menos una OS");

        await _work.StartAsync(dto.OrderIds.Distinct(), dto.Stage);
        return NoContent();
    }
    [HttpPost("sessions/{sessionId}/stop")]
    public async Task<IActionResult> Stop(int sessionId, [FromBody] StopDto dto)
    {
        await _work.CreateStopAsync(sessionId, dto.ReasonId);
        return NoContent();
    }
    [HttpPost("sessions/{sessionId}/resume")]
    public async Task<IActionResult> Resume(int sessionId)
    {
        await _work.ResumeAsync(sessionId);
        return NoContent();
    }
    [HttpPost("{orderId}/reprogram")]
    public async Task<IActionResult> Reprogram(string orderId, [FromBody] ReprogramDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Reason))
            return BadRequest("Debe indicar un motivo");

        await _work.ReprogramAsync(orderId, dto.Reason);
        return NoContent();
    }
    [HttpPost("finish")]
    public async Task<IActionResult> Finish([FromBody] FinishDto dto)
    {
        if (dto.SessionIds == null || !dto.SessionIds.Any())
            return BadRequest("Debe indicar al menos una sesión");

        await _work.FinishAsync(dto.SessionIds.Distinct());
        return NoContent();
    }
    
}