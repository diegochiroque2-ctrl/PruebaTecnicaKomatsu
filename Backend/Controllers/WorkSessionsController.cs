using Backend.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

[ApiController]
[Route("api/work-sessions")]
public class WorkSessionsController : ControllerBase
{
    private readonly AppDbContext _db;
    public WorkSessionsController(AppDbContext db) { _db = db; }

    
    [HttpGet("active")]
    public async Task<IActionResult> Active()
    {
        var data = await _db.WorkSessions
            .AsNoTracking()
            .Where(s => s.EndedAt == null)
            .Select(s => new {
                sessionId = s.Id,
                orderId = s.ServiceOrderId,
                stage = s.Stage
            })
            .ToListAsync();

        return Ok(data);
    }
}
