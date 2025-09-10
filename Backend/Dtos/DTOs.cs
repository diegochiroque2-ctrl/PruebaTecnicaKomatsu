using Backend.Domain;

namespace Backend.Dtos;

public class StartDto
{
    public IEnumerable<string> OrderIds { get; set; } = new List<string>();
    public Stage Stage { get; set; }
}

public class StopDto
{
    public int ReasonId { get; set; }
}

public class ReprogramDto
{
    public string Reason { get; set; } = string.Empty;
}

public class FinishDto
{
    public IEnumerable<int> SessionIds { get; set; } = new List<int>();
}