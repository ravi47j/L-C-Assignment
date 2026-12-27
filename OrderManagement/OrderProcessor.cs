namespace OrderManagement;

public class OrderProcessor
{
    private readonly OrderInputValidator _validator = new();
    private readonly OrderCalculator _calculator = new();
    private readonly InventoryUpdater _inventoryUpdater = new();
    private readonly OrderHistory _orderHistory = new();
    private readonly EmailSender _emailSender = new();
    private readonly OrderPrinter _printer = new();

    public decimal ProcessOrder(
        List<OrderItem> items,
        string customerName,
        string email,
        string address,
        string paymentMethod,
        string discountCode,
        bool sendEmail,
        bool updateInventory)
    {
        var orderDetails = CreateOrderDetails(
            items,
            customerName,
            email,
            address,
            paymentMethod,
            discountCode,
            sendEmail,
            updateInventory);

        return ProcessOrder(orderDetails);
    }

    public void ShowOrderHistory()
    {
        _printer.PrintOrderHistory(_orderHistory.Entries);
    }

    private decimal ProcessOrder(OrderDetails orderDetails)
    {
        _printer.PrintProcessingHeader();

        string validationError = _validator.FindValidationError(orderDetails);
        if (validationError != null)
        {
            _printer.PrintError(validationError);
            return 0;
        }

        var orderAmount = _calculator.Calculate(orderDetails.Items, orderDetails.DiscountCode);
        string orderId = Guid.NewGuid().ToString();

        PrintOrder(orderDetails, orderAmount, orderId);
        UpdateInventoryIfRequested(orderDetails);
        _orderHistory.Save(orderId, orderDetails.Customer.Name, orderDetails.Customer.Email, orderAmount.FinalAmount);
        SendEmailIfRequested(orderDetails);
        _printer.PrintSuccessFooter();

        return orderAmount.FinalAmount;
    }

    private static OrderDetails CreateOrderDetails(
        List<OrderItem> items,
        string customerName,
        string email,
        string address,
        string paymentMethod,
        string discountCode,
        bool sendEmail,
        bool updateInventory)
    {
        return new OrderDetails
        {
            Items = items,
            Customer = new Customer
            {
                Name = customerName,
                Email = email,
                Address = address
            },
            PaymentMethod = paymentMethod,
            DiscountCode = discountCode,
            SendEmail = sendEmail,
            UpdateInventory = updateInventory
        };
    }

    private void PrintOrder(OrderDetails orderDetails, OrderAmount orderAmount, string orderId)
    {
        _printer.PrintPaymentSelected(orderDetails.PaymentMethod);
        _printer.PrintCustomerDetails(orderDetails.Customer, orderDetails.PaymentMethod);
        _printer.PrintOrderItems(orderDetails.Items);
        _printer.PrintTotals(orderAmount, orderId);
    }

    private void UpdateInventoryIfRequested(OrderDetails orderDetails)
    {
        if (!orderDetails.UpdateInventory)
        {
            return;
        }

        _inventoryUpdater.ReduceStock(orderDetails.Items);
    }

    private void SendEmailIfRequested(OrderDetails orderDetails)
    {
        if (!orderDetails.SendEmail)
        {
            return;
        }

        _emailSender.SendConfirmation(orderDetails.Customer.Email);
    }
}
