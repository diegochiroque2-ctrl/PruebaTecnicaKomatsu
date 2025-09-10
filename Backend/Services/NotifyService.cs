namespace Backend.Services;
public interface INotifyService
{
    Task NotifyAsync(int? distributionListId, string subject, string body);
}

public class NotifyService : INotifyService {
  public Task NotifyAsync(int? listId, string subject, string body) {
    Console.WriteLine($"[MAIL] To DL:{listId} | {subject}\n{body}");
    return Task.CompletedTask; 
  }
}
