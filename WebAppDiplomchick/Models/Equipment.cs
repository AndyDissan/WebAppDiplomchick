namespace WebAppDiplomchick.Models;

public class Equipment
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;
    public string SerialNumber { get; set; } = null!;

    public DateTime PurchaseDate { get; set; }
    public DateTime? NextMaintenanceDate { get; set; }

    public string Status { get; set; } = "Active";

    public int DepartmentId { get; set; }
    public Department? Department { get; set; }

    public int SupplierId { get; set; }
    public Supplier? Supplier { get; set; }
}