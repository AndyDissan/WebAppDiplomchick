using System.ComponentModel.DataAnnotations;

namespace WebAppDiplomchick.DTOs;

public class EquipmentCreateDto
{
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = null!;

    [Required]
    [MaxLength(200)]
    public string SerialNumber { get; set; } = null!;

    [Required]
    public DateTime PurchaseDate { get; set; }

    public DateTime? NextMaintenanceDate { get; set; }

    [Range(1, int.MaxValue)]
    public int DepartmentId { get; set; }

    [Range(1, int.MaxValue)]
    public int SupplierId { get; set; }
}

public class EquipmentReadDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string SerialNumber { get; set; } = null!;
    public DateTime PurchaseDate { get; set; }
    public DateTime? NextMaintenanceDate { get; set; }
    public string Status { get; set; } = null!;
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = null!;
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = null!;
}