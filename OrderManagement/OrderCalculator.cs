namespace OrderManagement;

public class OrderCalculator
{
    private const string Save10 = "SAVE10";
    private const string Save20 = "SAVE20";
    private const string Welcome = "WELCOME";
    private const decimal Save10Rate = 0.10m;
    private const decimal Save20Rate = 0.20m;
    private const decimal WelcomeRate = 0.05m;

    public OrderAmount Calculate(List<OrderItem> items, string discountCode)
    {
        decimal subtotal = CalculateSubtotal(items);
        decimal discount = CalculateDiscount(subtotal, discountCode);

        return new OrderAmount
        {
            Subtotal = subtotal,
            Discount = discount,
            FinalAmount = subtotal - discount
        };
    }

    private static decimal CalculateSubtotal(List<OrderItem> items)
    {
        decimal subtotal = 0;

        foreach (var item in items)
        {
            subtotal += item.LineTotal;
        }

        return subtotal;
    }

    private static decimal CalculateDiscount(decimal subtotal, string discountCode)
    {
        if (discountCode == Save10)
        {
            return subtotal * Save10Rate;
        }

        if (discountCode == Save20)
        {
            return subtotal * Save20Rate;
        }

        if (discountCode == Welcome)
        {
            return subtotal * WelcomeRate;
        }

        return 0;
    }
}
