using System.ComponentModel.DataAnnotations;

namespace InStoreAdminPortal.Models.Stores;

public class Store
{
    public long Id { get; set; }
    public long CommunityId { get; set; }
    public long UserId { get; set; }
    public long CategoryId { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string? StoreType { get; set; }
    public string? LogoUrl { get; set; }
    public string? BannerUrl { get; set; }
    public string? StoreContact { get; set; }
    public string? StoreEmail { get; set; }
    public string? GstNumber { get; set; }
    public string? FssaiNumber { get; set; }
    public string? Address { get; set; }
    public string? OperatingHours { get; set; }
    public string? WeeklyHolidays { get; set; }
    public int PreparationTimeMin { get; set; }
    public int DeliveryTimeMin { get; set; }
    public int? DeliveryRadiusM { get; set; }
    public bool IsOpen { get; set; }
    public bool IsPaused { get; set; }
    public string? Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

// Store types supported per the FRD (2.6 Store Management).
public static class StoreTypes
{
    public static readonly string[] All =
    {
        "grocery", "food_stall", "bakery", "pharmacy", "vegetable_shop",
        "dairy", "meat_shop", "laundry", "stationery", "flower_shop", "other"
    };
}

public class CreateStoreRequest
{
    [Required]
    public long CommunityId { get; set; }

    [Required, Display(Name = "Store Category")]
    public long CategoryId { get; set; }

    [Required, StringLength(150), Display(Name = "Store Name")]
    public string Name { get; set; } = string.Empty;

    [Required, Display(Name = "Store Type")]
    public string StoreType { get; set; } = string.Empty;

    [Required, Phone, Display(Name = "Mobile Number")]
    public string Mobile { get; set; } = string.Empty;

    [EmailAddress]
    public string? Email { get; set; }

    [Display(Name = "GST Number")]
    public string? GstNumber { get; set; }

    [Display(Name = "FSSAI Number (food businesses)")]
    public string? FssaiNumber { get; set; }

    public string? Address { get; set; }
}

public class CreateStoreResponse
{
    public long StoreId { get; set; }
    public long UserId { get; set; }
    public string? GeneratedUsername { get; set; }
    public string? GeneratedPassword { get; set; }
}

public class LockUnlockStoreRequest
{
    /// <summary>true = lock the store account, false = unlock it.</summary>
    public bool Lock { get; set; }
}

public class StoreCategory
{
    public long Id { get; set; }
    public string? Name { get; set; }
    public string? IconUrl { get; set; }
    public string? ImageUrl { get; set; }
    public int DisplayOrder { get; set; }
}
