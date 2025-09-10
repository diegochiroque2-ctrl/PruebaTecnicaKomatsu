using Backend.Domain;
using Microsoft.EntityFrameworkCore;

namespace Backend.Data;
public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (await db.ServiceOrders.AnyAsync()) return;

        var dl = new DistributionList
        {
            Name = "Planeamiento",
            Members =
            [
                new DistributionListMember { Email = "planeamiento@empresa.com" },
                new DistributionListMember { Email = "jefe.planeamiento@empresa.com" }
            ]
        };
        db.DistributionLists.Add(dl);

        var reasons = new List<StopReason>
        {
            new() { Name = "Cambio de turno",     IsPlanned = true,  DistributionListId = null },
            new() { Name = "Reunión de seguridad",IsPlanned = true,  DistributionListId = null },
            new() { Name = "Limpieza programada", IsPlanned = true,  DistributionListId = null },

            new() { Name = "Falla de equipo",     IsPlanned = false, DistributionListId = dl.Id },
            new() { Name = "Falta de repuesto",   IsPlanned = false, DistributionListId = dl.Id },
            new() { Name = "Corte de energía",    IsPlanned = false, DistributionListId = dl.Id },
        };
        db.StopReasons.AddRange(reasons);

        DateTime utcNow = DateTime.UtcNow;

        var todos = Enumerable.Range(1, 4).Select(i => new ServiceOrder
        {
            Id = $"00010000{i}", 
            AstApprovedAt = utcNow.AddDays(-1),
            Status = OsStatus.ToDo,
            CurrentStage = Stage.None,
        }).ToList();

        var inproc = new List<ServiceOrder>();
        foreach (var i in Enumerable.Range(5, 3)) 
        {
            var os = new ServiceOrder
            {
                Id = $"00010000{i}",
                AstApprovedAt = utcNow.AddDays(-2),
                Status = OsStatus.InProcess,
                CurrentStage = (i % 2 == 0) ? Stage.Armado : Stage.Desarme,
                StartedAt = utcNow.AddHours(-6),
            };
            var session = new WorkSession
            {
                ServiceOrderId = os.Id,
                Stage = os.CurrentStage,
                StartedAt = utcNow.AddHours(-2),
                IsReprogrammed = false,
                Stops = new List<Stop>() 
            };
            os.ActiveSession = session;
            inproc.Add(os);
        }

        var done = new List<ServiceOrder>();
        foreach (var i in Enumerable.Range(8, 3)) 
        {
            var os = new ServiceOrder
            {
                Id = $"0001000{i}",
                AstApprovedAt = utcNow.AddDays(-3),
                Status = OsStatus.Done,
                CurrentStage = Stage.None,
                StartedAt = utcNow.AddDays(-2),
                FinishedAt = utcNow.AddHours(-1),
            };
            var session = new WorkSession
            {
                ServiceOrderId = os.Id,
                Stage = Stage.Armado,
                StartedAt = utcNow.AddDays(-1),
                EndedAt = utcNow.AddHours(-1),
                IsReprogrammed = false,
                Stops = new List<Stop>
                {
                    new Stop
                    {
                        ReasonId = reasons.First(r => !r.IsPlanned).Id, 
                        Planned = false,
                        StartedAt = utcNow.AddHours(-3),
                        EndedAt = utcNow.AddHours(-2)
                    }
                }
            };
            
            done.Add(os);
            db.WorkSessions.Add(session);
        }

        db.ServiceOrders.AddRange(todos);
        db.ServiceOrders.AddRange(inproc);
        db.ServiceOrders.AddRange(done);

        await db.SaveChangesAsync();
    }
}