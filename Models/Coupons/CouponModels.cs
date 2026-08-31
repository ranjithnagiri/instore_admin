using System.ComponentModel.DataAnnotations;

namespace InStoreAdminPortal.Models.Coupons;

public class Coupon
{
    public long Id { get; set; }
    public string? Code { get; set; }
    public string? Type { get; set; }
    public double Value { get; set; }
    public long? CommunityId { get; set; }
    public long? StoreId { get; set; }
    public DateTime ValidFrom { get; set; }
    public DateTime ValidTo { get; set; }
    public int? UsageLimitTotal { get; set; }
    public int? UsageLimitPerUser { get; set; }
    public double MinOrderAmount { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public static class CouponTypes
{
    public const string Percentage = "percentage";
    public const string Flat = "flat";
    public const string FreeDelivery = "free_delivery";

    public static readonly string[] All = { Percentage, Flat, FreeDelivery };
}

public class CreateCouponRequest
{
    [Required, StringLength(30), Display(Name = "Coupon Code")]
    public string Code { get; set; } = string.Empty;

    [Required, Display(Name = "Discount Type")]
    public string Type { get; set; } = CouponTypes.Percentage;

    [Display(Name = "Value (% or flat amount)")]
    public double Value { get; set; }

    [Display(Name = "Restrict to Community (optional)")]
    public long? CommunityId { get; set; }

    [Display(Name = "Restrict to Store (optional)")]
    public long? StoreId { get; set; }

    [Required, Display(Name = "Valid From")]
    [DataType(DataType.DateTime)]
    public DateTime ValidFrom { get; set; } = DateTime.UtcNow;

    [Required, Display(Name = "Valid To")]
    [DataType(DataType.DateTime)]
    public DateTime ValidTo { get; set; } = DateTime.UtcNow.AddMonths(1);

    [Display(Name = "Total Usage Limit")]
    public int? UsageLimitTotal { get; set; }

    [Display(Name = "Usage Limit Per User")]
    public int? UsageLimitPerUser { get; set; }

    [Display(Name = "Minimum Order Amount")]
    public double MinOrderAmount { get; set; }
}
