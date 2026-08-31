using System.ComponentModel.DataAnnotations;

namespace InStoreAdminPortal.Models.StoreOps;

public class Product
{
    public long Id { get; set; }
    public long StoreId { get; set; }
    public long? CategoryId { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string? Sku { get; set; }
    public string? Barcode { get; set; }
    public string? Brand { get; set; }
    public string? Manufacturer { get; set; }
    public string? Unit { get; set; }
    public string? Weight { get; set; }
    public string? Size { get; set; }
    public double Mrp { get; set; }
    public double SellingPrice { get; set; }
    public double TaxPercent { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public string? ShelfLife { get; set; }
    public int LowStockThreshold { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class UpsertProductRequest
{
    [Display(Name = "Product Id (leave blank to create new)")]
    public long? ProductId { get; set; }

    [Display(Name = "Category Id")]
    public long? CategoryId { get; set; }

    [Required, StringLength(150), Display(Name = "Product Name")]
    public string Name { get; set; } = string.Empty;

    public string? Sku { get; set; }
    public string? Barcode { get; set; }

    [Range(0, double.MaxValue), Display(Name = "MRP")]
    public double Mrp { get; set; }

    [Range(0, double.MaxValue), Display(Name = "Selling Price")]
    public double SellingPrice { get; set; }

    [Display(Name = "Tax %")]
    public double TaxPercent { get; set; }

    public string? Unit { get; set; }

    [Display(Name = "Low Stock Threshold")]
    public int LowStockThreshold { get; set; }

    [Display(Name = "Initial Stock Qty")]
    public int InitialStockQty { get; set; }
}

public class UpdateStockRequest
{
    [Required, Display(Name = "Product Id")]
    public long ProductId { get; set; }

    [Range(0, int.MaxValue), Display(Name = "New Stock Quantity")]
    public int NewStockQty { get; set; }
}
