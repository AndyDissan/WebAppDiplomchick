namespace WebAppDiplomchick.Models;

public class Maintenance
{
    public int Id { get; set; }

    public int EquipmentId { get; set; }
    public Equipment Equipment { get; set; } = null!;

    public DateTime ScheduledDate { get; set; }
    public DateTime? CompletedDate { get; set; }

    public string Status { get; set; } = "Planned";
}