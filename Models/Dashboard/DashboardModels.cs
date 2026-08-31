namespace InStoreAdminPortal.Models.Dashboard;

public class AdminDashboardRow
{
    public long CommunityId { get; set; }
    public string? CommunityName { get; set; }
    public string? CommunityStatus { get; set; }
    public int TotalStores { get; set; }
    public int ActiveStores { get; set; }
    public int TotalResidents { get; set; }
    public int TotalOrders { get; set; }
    public int PendingOrders { get; set; }
    public int CompletedOrders { get; set; }
    public int CancelledOrders { get; set; }
    public double TotalRevenue { get; set; }
    public double TodaysRevenue { get; set; }
}

public class LowStockRow
{
    public long CommunityId { get; set; }
    public long StoreId { get; set; }
    public string? StoreName { get; set; }
    public long ProductId { get; set; }
    public string? ProductName { get; set; }
    public int StockQty { get; set; }
    public int ReservedQty { get; set; }
    public int SellableQty { get; set; }
    public int LowStockThreshold { get; set; }
}

public class AuditLog
{
    public long Id { get; set; }
    public long? UserId { get; set; }
    public string? EntityType { get; set; }
    public long EntityId { get; set; }
    public string? Action { get; set; }
    public string? OldValue { get; set; }
    public string? NewValue { get; set; }
    public string? IpAddress { get; set; }
    public DateTime CreatedAt { get; set; }
}
