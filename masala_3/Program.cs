class ReportPrinter
{
    public void Print(string title) 
    {
        System.Console.WriteLine($"{title}.");
    }

    public void Print(string title, decimal total)
    {
        System.Console.WriteLine($"{title}: {total}.");
    }

}

class Program
{
    static void Main()
    {
        ReportPrinter print = new();
        print.Print("Oylik hisobot");
        print.Print("Oylik hisobot", 125000);
    }
}