using System.ComponentModel.DataAnnotations;

namespace InStoreAdminPortal.Models.Settlements;

public class SettlementSummaryRow
{
    public long SettlementId { get; set; }
    public long StoreId { get; set; }
    public string? StoreName { get; set; }
    public DateTime PeriodStart { get; set; }
    public DateTime PeriodEnd { get; set; }
    public double GrossAmount { get; set; }
    public double CommissionAmount { get; set; }
    public double NetPayable { get; set; }
    public string? Status { get; set; }
    public DateTime? PaidAt { get; set; }
}

public class ApproveSettlementRequest
{
    [Required, Display(Name = "Store")]
    public long StoreId { get; set; }

    [Required, DataType(DataType.Date), Display(Name = "Period Start")]
    public DateTime PeriodStart { get; set; } = DateTime.UtcNow.AddDays(-7);

    [Required, DataType(DataType.Date), Display(Name = "Period End")]
    public DateTime PeriodEnd { get; set; } = DateTime.UtcNow;

    [Range(0, 100), Display(Name = "Commission %")]
    public double CommissionPercent { get; set; }
}
