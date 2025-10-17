namespace spp_pr6;

using System;

public class TrainStrategy : ICostCalculationStrategy
{
    private readonly decimal _basePerKm = 0.1m;
    private readonly decimal _businessMultiplier = 1.3m;

    public decimal CalculateCost(TripRequest r)
    {
        Validate(r);
        decimal perKm = _basePerKm * r.RegionalMultiplier;
        decimal classMultiplier = r.TravelClass == TravelClass.Business ? _businessMultiplier : 1.0m;

        decimal distanceCost = perKm * r.DistanceKm * classMultiplier;
        decimal baggageCost = 0.01m * r.BaggageKg;
        decimal extra = r.HasPriorityBoarding ? 5m * r.Passengers : 0m;

        return (distanceCost + baggageCost + extra) * r.Passengers;
    }
    private void Validate(TripRequest r)
    {
        if (r.DistanceKm < 0) throw new ArgumentException("Distance must be non-negative");
        if (r.Passengers <= 0) throw new ArgumentException("Passengers must be > 0");
    }
}
