namespace WebAppDiplomchick.Models;

public class EventLog
{
    public int Id { get; set; }
    public int? UserId { get; set; }
    public string? UserLogin { get; set; }
    public string Action { get; set; } = null!;
    public string EntityType { get; set; } = null!;
    public string? EntityId { get; set; }
    public string? Details { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
