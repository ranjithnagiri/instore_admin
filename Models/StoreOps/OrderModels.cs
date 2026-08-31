using System.ComponentModel.DataAnnotations;

namespace InStoreAdminPortal.Models.StoreOps;

public class StoreOrderQueueRow
{
    public long OrderId { get; set; }
    public string? OrderNumber { get; set; }
    public long StoreId { get; set; }
    public string? Status { get; set; }
    public string? PaymentMode { get; set; }
    public double TotalAmount { get; set; }
    public DateTime? PlacedAt { get; set; }
    public string? FlatNumber { get; set; }
    public string? BlockName { get; set; }
    public string? ResidentName { get; set; }
    public string? ResidentMobile { get; set; }
    public int MinutesSincePlaced { get; set; }
}

public class RejectOrderRequest
{
    [Display(Name = "Reason")]
    public string? Reason { get; set; }
}

public class ProposeSubstitutionRequest
{
    [Required, Display(Name = "Order Item Id")]
    public long OrderItemId { get; set; }

    [Required, StringLength(255), Display(Name = "Substitution Note")]
    public string Note { get; set; } = string.Empty;
}

public class MarkDeliveredRequest
{
    [Display(Name = "Delivery OTP Verified")]
    public bool OtpVerified { get; set; }

    [Display(Name = "Collected Amount (COD)")]
    public double? CollectedAmount { get; set; }
}

// Order lifecycle per the FRD: New -> Accepted -> Preparing (Packed) -> Out for Delivery -> Delivered
public static class OrderStatuses
{
    public const string New = "new";
    public const string Accepted = "accepted";
    public const string Rejected = "rejected";
    public const string Packed = "packed";
    public const string OutForDelivery = "out_for_delivery";
    public const string Delivered = "delivered";
    public const string Cancelled = "cancelled";
}
