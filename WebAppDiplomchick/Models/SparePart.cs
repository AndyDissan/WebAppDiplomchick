namespace WebAppDiplomchick.Models;

public class SparePart
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string PartNumber { get; set; } = null!;
    public int QuantityInStock { get; set; }
    public int MinimumRequired { get; set; }
    public int? EquipmentId { get; set; }
    public Equipment? Equipment { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
