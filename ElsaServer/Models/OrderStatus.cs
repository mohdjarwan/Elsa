namespace ElsaServer.Models
{
    public enum OrderStatus
    {
        Pending,
        Validated,
        PaymentProcessed,
        InventoryReserved,
        Shipped,
        Completed,
        Cancelled,
        Failed
    }

}
