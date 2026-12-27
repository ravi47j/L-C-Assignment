namespace OrderManagement;

public class EmailSender
{
    public void SendConfirmation(string email)
    {
        Console.WriteLine("Sending confirmation email to " + email);
        Console.WriteLine("Email sent successfully.");
    }
}
