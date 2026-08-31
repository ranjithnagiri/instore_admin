namespace InStoreAdminPortal.Models.StoreOps;

public class DailySalesRow
{
    public long StoreId { get; set; }
    public DateTime SaleDate { get; set; }
    public int OrdersDelivered { get; set; }
    public double GrossSales { get; set; }
    public double TotalDiscounts { get; set; }
}

public class BestSellerRow
{
    public long StoreId { get; set; }
    public long ProductId { get; set; }
    public string? ProductName { get; set; }
    public int TotalQtySold { get; set; }
    public double TotalRevenue { get; set; }
}
