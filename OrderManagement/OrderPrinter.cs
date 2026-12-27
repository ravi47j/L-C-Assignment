namespace OrderManagement;

public class OrderPrinter
{
    public void PrintProcessingHeader()
    {
        Console.WriteLine("================================");
        Console.WriteLine("       ORDER PROCESSING");
        Console.WriteLine("================================");
    }

    public void PrintError(string message)
    {
        Console.WriteLine(message);
    }

    public void PrintPaymentSelected(string paymentMethod)
    {
        Console.WriteLine(paymentMethod + " payment selected.");
    }

    public void PrintCustomerDetails(Customer customer, string paymentMethod)
    {
        Console.WriteLine("--------------------------------");
        Console.WriteLine("Customer: " + customer.Name);
        Console.WriteLine("Email: " + customer.Email);
        Console.WriteLine("Address: " + customer.Address);
        Console.WriteLine("Payment: " + paymentMethod);
        Console.WriteLine("--------------------------------");
    }

    public void PrintOrderItems(List<OrderItem> items)
    {
        foreach (var item in items)
        {
            Console.WriteLine(
                item.ProductName + " | " +
                item.Quantity + " | " +
                item.Price + " | " +
                item.LineTotal);
        }
    }

    public void PrintTotals(OrderAmount orderAmount, string orderId)
    {
        Console.WriteLine("--------------------------------");
        Console.WriteLine("Subtotal: " + orderAmount.Subtotal);
        Console.WriteLine("Discount: " + orderAmount.Discount);
        Console.WriteLine("Final Amount: " + orderAmount.FinalAmount);
        Console.WriteLine("Order ID: " + orderId);
    }

    public void PrintSuccessFooter()
    {
        Console.WriteLine("Order processed successfully.");
        Console.WriteLine("================================");
    }

    public void PrintReturnedTotal(decimal total)
    {
        Console.WriteLine("Returned Total: " + total);
    }

    public void PrintOrderHistory(IEnumerable<string> orders)
    {
        Console.WriteLine("ORDER HISTORY");

        foreach (var order in orders)
        {
            Console.WriteLine(order);
        }
    }
}
