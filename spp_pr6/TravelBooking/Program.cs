namespace spp_pr6;

using System;

class Program
{
    static void Main()
    {
        var ctx = new TravelBookingContext();

        // Пример запроса
        var request = new TripRequest(
            DistanceKm: 1200m,
            Passengers: 2,
            TravelClass: TravelClass.Economy,
            Adults: 2, Children: 0, Seniors: 0,
            BaggageKg: 30m,
            HasPriorityBoarding: true,
            RegionalMultiplier: 1.0m
        );

        // Выбираем стратегию (например, самолёт)
        ctx.SetStrategy(new PlaneStrategy());

        // Можно применить скидку (детская/пенсионная или процент)
        ctx.SetDiscount(new AgeDiscount());

        decimal cost = ctx.CalculateFinalCost(request);
        Console.WriteLine($"Total cost (plane, age discount): {cost:F2}");

        // Меняем стратегию на поезд
        ctx.SetStrategy(new TrainStrategy());
        ctx.SetDiscount(new PercentageDiscount(0.10m)); // 10% off
        decimal cost2 = ctx.CalculateFinalCost(request);
        Console.WriteLine($"Total cost (train, 10% off): {cost2:F2}");

        // Пример ночного расширения: можно обернуть стратегию или создать новую
        ctx.SetStrategy(new BusStrategy());
        ctx.SetDiscount(new NoDiscount());
        var groupRequest = request with { Passengers = 12, Adults = 12, BaggageKg = 120m };
        Console.WriteLine($"Bus group cost: {ctx.CalculateFinalCost(groupRequest):F2}");
    }
}
