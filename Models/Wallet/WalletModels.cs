using System.ComponentModel.DataAnnotations;

namespace InStoreAdminPortal.Models.Wallet;

public class ManualWalletAdjustmentRequest
{
    [Required, Display(Name = "Resident Id")]
    public long ResidentId { get; set; }

    [Required, Display(Name = "Amount (use a negative value to debit)")]
    public double Amount { get; set; }

    [Display(Name = "Reason / Remarks")]
    public string? Remarks { get; set; }
}
