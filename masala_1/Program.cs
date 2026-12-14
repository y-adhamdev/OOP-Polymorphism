using System.Globalization;

class Notification(string recipient, string message)
{
    public string Recipient = recipient;
    public string Message = message;

    public virtual void Send()
    {
        System.Console.WriteLine("Bildirishnoma yuborildi!");
    }
}

class EmailNotification(string channel, string recipient, string message) : Notification(recipient, message)
{
    public string Channel = channel;
    public override void Send()
    {
        System.Console.WriteLine($"Send channel: {Channel}");
        System.Console.WriteLine($"Recipient: {Recipient}");
        System.Console.WriteLine($"Message: {Message}\n");

    }
}

class SmsNotification(string channel, string recipient, string message) : Notification(recipient, message)
{
    public string Channel = channel;
 
    public override void Send()
    {
        System.Console.WriteLine($"Send channel: {Channel}");
        System.Console.WriteLine($"Recipient: {Recipient}");
        System.Console.WriteLine($"Message: {Message}\n");
    }
}

class Program
{
    static void Main()
    {
        var email = new EmailNotification("Email", "Ali", "Hello world");
        var sms = new SmsNotification("SMS", "Vali", "I missed the bus");
        Notification[] notifications = [email,sms];

        foreach(Notification notification in notifications)
        {
            notification.Send();
        }
    }
}