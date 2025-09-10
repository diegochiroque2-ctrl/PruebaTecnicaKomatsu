using Backend.Domain;
using Backend.Data;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services;

public interface IWorkService
{
    Task StartAsync(IEnumerable<string> orderIds, Stage stage);
    Task CreateStopAsync(int sessionId, int reasonId);
    Task ResumeAsync(int sessionId);
    Task ReprogramAsync(string orderId, string reason);
    Task FinishAsync(IEnumerable<int> sessionIds);
}

public class WorkService : IWorkService
{
    private readonly AppDbContext _db;
    private readonly INotifyService _notify;

    public WorkService(AppDbContext db, INotifyService notify)
    {
        _db = db;
        _notify = notify;
    }

    public async Task StartAsync(IEnumerable<string> orderIds, Stage stage)
    {
        var orders = await _db.ServiceOrders
            .Include(x => x.ActiveSession)
            .Where(x => orderIds.Contains(x.Id))
            .ToListAsync();

        foreach (var os in orders)
        {
            if (os.AstApprovedAt == default)
                throw new InvalidOperationException($"OS {os.Id}: AST no aprobado");

            if (os.ActiveSession != null)
                throw new InvalidOperationException($"OS {os.Id}: ya está en proceso");

            os.Status = OsStatus.InProcess;
            os.CurrentStage = stage;
            os.StartedAt ??= DateTime.UtcNow;

            var session = new WorkSession
            {
                ServiceOrderId = os.Id,
                Stage = stage,
                StartedAt = DateTime.UtcNow
            };

            _db.WorkSessions.Add(session);
            os.ActiveSession = session;
        }

        await _db.SaveChangesAsync();
    }

    public async Task CreateStopAsync(int sessionId, int reasonId)
    {
        var session = await _db.WorkSessions
            .Include(s => s.Stops)
            .FirstOrDefaultAsync(s => s.Id == sessionId)
            ?? throw new InvalidOperationException("Sesión no encontrada");

        if (session.Stops.Any(s => s.EndedAt == null))
            throw new InvalidOperationException("Ya existe una parada abierta");

        var reason = await _db.StopReasons.FindAsync(reasonId)
            ?? throw new InvalidOperationException("Motivo no encontrado");

        var stop = new Stop
        {
            WorkSessionId = sessionId,
            ReasonId = reasonId,
            Planned = reason.IsPlanned,
            StartedAt = DateTime.UtcNow
        };

        _db.Stops.Add(stop);
        await _db.SaveChangesAsync();

        var subject = $"Parada en OS {session.ServiceOrderId}";
        var body = $"Motivo: {reason.Name}, inicio: {stop.StartedAt:dd/MM/yyyy HH:mm}";
        await _notify.NotifyAsync(reason.DistributionListId, subject, body);
    }

    public async Task ResumeAsync(int sessionId)
    {
        var stop = await _db.Stops
            .Where(s => s.WorkSessionId == sessionId && s.EndedAt == null)
            .FirstOrDefaultAsync()
            ?? throw new InvalidOperationException("No hay parada abierta para reanudar");

        stop.EndedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }

    public async Task ReprogramAsync(string orderId, string reasonText)
    {
        var os = await _db.ServiceOrders
            .Include(o => o.ActiveSession)
            .FirstOrDefaultAsync(o => o.Id == orderId)
            ?? throw new InvalidOperationException("OS no encontrada");

        if (os.ActiveSession == null)
            throw new InvalidOperationException("La OS no está en proceso");

        os.ActiveSession.EndedAt = DateTime.UtcNow;
        os.ActiveSession.IsReprogrammed = true;

        var reprogramming = new Reprogramming
        {
            ServiceOrderId = os.Id,
            Reason = reasonText
        };

        _db.Reprogrammings.Add(reprogramming);

        await _notify.NotifyAsync(null, 
            $"Reprogramación OS {os.Id}", 
            $"Motivo: {reasonText}");

        await _db.SaveChangesAsync();
    }

    public async Task FinishAsync(IEnumerable<int> sessionIds)
    {
        var sessions = await _db.WorkSessions
            .Include(s => s.Stops)
            .Include(s => s.ServiceOrder)
            .Where(s => sessionIds.Contains(s.Id))
            .ToListAsync();

        foreach (var session in sessions)
        {
            if (session.Stops.Any(s => s.EndedAt == null))
                throw new InvalidOperationException($"Sesión {session.Id}: tiene parada abierta");

            session.EndedAt = DateTime.UtcNow;

            var os = await _db.ServiceOrders.FindAsync(session.ServiceOrderId);
            if (os == null) continue;

            os.Status = OsStatus.Done;
            os.CurrentStage = Stage.None;
            os.FinishedAt = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync();
    }
}


