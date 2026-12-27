namespace OrderManagement;

public class OrderHistory
{
    private const string HistoryFilePath = "order-history.txt";
    private readonly List<string> _entries = new();

    public IReadOnlyList<string> Entries => _entries;

    public void Save(string orderId, string customerName, string email, decimal totalAmount)
    {
        _entries.Add(orderId + " - " + customerName + " - " + totalAmount);

        File.AppendAllText(
            HistoryFilePath,
            orderId + "," + customerName + "," + email + "," + totalAmount + Environment.NewLine);
    }
}
