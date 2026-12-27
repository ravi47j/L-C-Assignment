namespace OrderManagement;

public class OrderInputValidator
{
    private const string Cash = "Cash";
    private const string Card = "Card";
    private const string Upi = "UPI";

    public string FindValidationError(OrderDetails orderDetails)
    {
        string itemsError = FindItemsError(orderDetails.Items);
        if (itemsError != null)
        {
            return itemsError;
        }

        string customerError = FindCustomerError(orderDetails.Customer);
        if (customerError != null)
        {
            return customerError;
        }

        if (!IsSupportedPaymentMethod(orderDetails.PaymentMethod))
        {
            return "Invalid payment method.";
        }

        return FindStockAndPriceError(orderDetails.Items);
    }

    private static string FindItemsError(List<OrderItem> items)
    {
        if (items == null || items.Count == 0)
        {
            return "Order items cannot be empty.";
        }

        return null;
    }

    private static string FindCustomerError(Customer customer)
    {
        if (string.IsNullOrEmpty(customer.Name))
        {
            return "Customer name is required.";
        }

        if (string.IsNullOrEmpty(customer.Email))
        {
            return "Email is required.";
        }

        if (string.IsNullOrEmpty(customer.Address))
        {
            return "Address is required.";
        }

        return null;
    }

    private static bool IsSupportedPaymentMethod(string paymentMethod)
    {
        return paymentMethod == Cash
            || paymentMethod == Card
            || paymentMethod == Upi;
    }

    private static string FindStockAndPriceError(List<OrderItem> items)
    {
        foreach (var item in items)
        {
            if (item.Quantity <= 0 || item.Price <= 0)
            {
                return "Invalid product details.";
            }

            if (item.Quantity > item.AvailableStock)
            {
                return $"Insufficient stock for {item.ProductName}";
            }
        }

        return null;
    }
}
