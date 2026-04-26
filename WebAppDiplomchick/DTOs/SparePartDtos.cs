using System.ComponentModel.DataAnnotations;

namespace WebAppDiplomchick.DTOs;

public class SparePartCreateDto
{
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string PartNumber { get; set; } = null!;

    [Range(0, int.MaxValue)]
    public int QuantityInStock { get; set; }

    [Range(0, int.MaxValue)]
    public int MinimumRequired { get; set; }

    public int? EquipmentId { get; set; }
}

public class SparePartAdjustStockDto
{
    [Range(1, int.MaxValue)]
    public int Amount { get; set; }
}

public class SparePartReadDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string PartNumber { get; set; } = null!;
    public int QuantityInStock { get; set; }
    public int MinimumRequired { get; set; }
    public bool IsLowStock { get; set; }
    public int? EquipmentId { get; set; }
    public string? EquipmentName { get; set; }
    public DateTime UpdatedAt { get; set; }
}
