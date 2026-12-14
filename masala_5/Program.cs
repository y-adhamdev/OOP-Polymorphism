class Delivery(double distanceKm)
{
    public double DistanceKm {get;} = distanceKm;

    public virtual double CalculateCost()
    {
        return DistanceKm * 2_000;
    }
}

class StandardDelivery(double distanceKm) : Delivery(distanceKm)
{
}

class ExpressDelivery(double distanceKm) : Delivery(distanceKm)
{
    public override double CalculateCost()
    {
         return DistanceKm * 3_500 + 10_000;
    }
}

class Program
{
    static void Main()
    {
        Delivery[] deliveries =
        [
            new StandardDelivery(5),
            new ExpressDelivery(5),
            new StandardDelivery(12)
        ];
        
       double sum = 0;
        
        foreach (Delivery delivery in deliveries)
        {
            double deliveryCost = delivery.CalculateCost();

            Console.WriteLine($"{delivery.DistanceKm} km yetkazib berish: {deliveryCost} so'm.");
            sum  += deliveryCost;
        }

        System.Console.WriteLine($"Total cost: {sum} so'm.");
    }
}