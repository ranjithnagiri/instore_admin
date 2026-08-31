using System.ComponentModel.DataAnnotations;

namespace InStoreAdminPortal.Models.StoreOps;

public class MenuItem
{
    public long Id { get; set; }
    public long StoreId { get; set; }
    public long? ComboId { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public double Price { get; set; }
    public string? VegFlag { get; set; }
    public int PreparationTimeMin { get; set; }
    public bool IsDailySpecial { get; set; }
    public bool IsAvailable { get; set; }
    public string? ImageUrl { get; set; }
    public DateTime CreatedAt { get; set; }
}

public static class VegFlags
{
    public static readonly string[] All = { "veg", "non_veg", "egg" };
}

public class CreateMenuItemRequest
{
    [Required, StringLength(150), Display(Name = "Item Name")]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Range(0, double.MaxValue)]
    public double Price { get; set; }

    [Display(Name = "Veg / Non-Veg / Egg")]
    public string? VegFlag { get; set; }

    [Display(Name = "Preparation Time (minutes)")]
    public int PreparationTimeMin { get; set; }

    [Display(Name = "Combo Id (optional)")]
    public long? ComboId { get; set; }
}

public class CreateAddonRequest
{
    [Required, Display(Name = "Menu Item")]
    public long MenuItemId { get; set; }

    [Required, StringLength(100), Display(Name = "Addon Name")]
    public string Name { get; set; } = string.Empty;

    public double Price { get; set; }
}
