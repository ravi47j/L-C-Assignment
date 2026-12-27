namespace OrderManagement;

public class OrderItem
{
    public string ProductName { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public int AvailableStock { get; set; }

    public decimal LineTotal => Price * Quantity;
}

public class Customer
{
    public string Name { get; set; }
    public string Email { get; set; }
    public string Address { get; set; }
}

public class OrderDetails
{
    public List<OrderItem> Items { get; set; }
    public Customer Customer { get; set; }
    public string PaymentMethod { get; set; }
    public string DiscountCode { get; set; }
    public bool SendEmail { get; set; }
    public bool UpdateInventory { get; set; }
}

public class OrderAmount
{
    public decimal Subtotal { get; set; }
    public decimal Discount { get; set; }
    public decimal FinalAmount { get; set; }
}
