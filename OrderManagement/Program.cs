namespace OrderManagement;

internal class Program
{
    static void Main(string[] args)
    {
        var items = CreateSampleItems();
        var processor = new OrderProcessor();
        var printer = new OrderPrinter();

        decimal total = processor.ProcessOrder(
            items,
            "Rahul",
            "rahul@example.com",
            "Patna, Bihar",
            "UPI",
            "SAVE10",
            true,
            true);

        printer.PrintReturnedTotal(total);
        processor.ShowOrderHistory();

        Console.ReadLine();
    }

    private static List<OrderItem> CreateSampleItems()
    {
        return new List<OrderItem>
        {
            new OrderItem
            {
                ProductName = "Laptop",
                Price = 50000,
                Quantity = 1,
                AvailableStock = 5
            },
            new OrderItem
            {
                ProductName = "Mouse",
                Price = 1000,
                Quantity = 2,
                AvailableStock = 10
            }
        };
    }
}
