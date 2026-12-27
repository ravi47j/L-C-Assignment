namespace OrderManagement;

public class InventoryUpdater
{
    public void ReduceStock(List<OrderItem> items)
    {
        foreach (var item in items)
        {
            item.AvailableStock -= item.Quantity;
        }
    }
}
