class Payment
{
    public virtual void Pay(decimal amount)
    {
        
    }
}

class CardPayment : Payment
{
    public override void Pay(decimal amount)
    {
        System.Console.WriteLine($"Karta orqali to'landi: {amount} so'm");
    }
}

class BankTransferPayment : Payment
{
    public override void Pay(decimal amount)
    {
        System.Console.WriteLine($"Bank o'tkazmasi orqali to'landi: {amount} so'm");
    }
}

class WalletPayment : Payment
{
    public override void Pay(decimal amount)
    {
        System.Console.WriteLine($"Elektron hamyon orqali to'landi: {amount} so'm");
    }
}



class Program
{
    static void Main()
    {
        Payment[] payments = 
        [
            new CardPayment(),
            new BankTransferPayment(),
            new WalletPayment()
        ];
    
        foreach(Payment payment in payments)
        {
            payment.Pay(5000);
        }
    }
}