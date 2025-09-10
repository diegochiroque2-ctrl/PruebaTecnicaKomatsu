namespace Backend.Domain;
public class ServiceOrder
{
    public string Id { get; set; } = default!; 
    public DateTime AstApprovedAt { get; set; }
    public OsStatus Status { get; set; } = OsStatus.ToDo;
    public Stage CurrentStage { get; set; } = Stage.None;
    public DateTime? StartedAt { get; set; }
    public DateTime? FinishedAt { get; set; }
    public WorkSession? ActiveSession { get; set; }
    public List<Reprogramming> Reprogrammings { get; set; } = [];
}

public class WorkSession
{
    public int Id { get; set; }
    public string ServiceOrderId { get; set; } = default!;
    public Stage Stage { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }
    public bool IsReprogrammed { get; set; }
    public List<Stop> Stops { get; set; } = [];
    public ServiceOrder? ServiceOrder { get; set; }
}

public class Stop
{
    public int Id { get; set; }
    public int WorkSessionId { get; set; }
    public int ReasonId { get; set; }
    public bool Planned { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }
}

public class StopReason
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public bool IsPlanned { get; set; }
    public int? DistributionListId { get; set; }
}

public class Reprogramming
{
    public int Id { get; set; }

    public string ServiceOrderId { get; set; } = default!;

    public string Reason { get; set; } = default!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class DistributionList
{
    public int Id { get; set; }

    public string Name { get; set; } = default!;
   
    public List<DistributionListMember> Members { get; set; } = new();
}

public class DistributionListMember
{
    public int Id { get; set; }

    public int DistributionListId { get; set; }

    public string Email { get; set; } = default!;
}