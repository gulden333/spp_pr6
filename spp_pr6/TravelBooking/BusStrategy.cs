namespace spp_pr6;

using System;

public class BusStrategy : ICostCalculationStrategy
{
    private readonly decimal _basePerKm = 0.06m;

    public decimal CalculateCost(TripRequest r)
    {
        Validate(r);
        decimal perKm = _basePerKm * r.RegionalMultiplier;
        decimal distanceCost = perKm * r.DistanceKm;
        decimal baggageCost = 0.005m * r.BaggageKg;
        decimal groupDiscount = r.Passengers >= 10 ? 0.9m : 1.0m; // скидка для групп

        decimal baseTotal = (distanceCost + baggageCost) * r.Passengers;
        return baseTotal * groupDiscount;
    }
    private void Validate(TripRequest r)
    {
        if (r.DistanceKm < 0) throw new ArgumentException("Distance must be >= 0");
        if (r.Passengers <= 0) throw new ArgumentException("Passengers must be >0");
    }
}
