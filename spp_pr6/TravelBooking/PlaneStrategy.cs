namespace spp_pr6;

using System;

public class PlaneStrategy : ICostCalculationStrategy
{
    private readonly decimal _basePerKm = 0.25m; // базовая цена за км
    private readonly decimal _businessMultiplier = 2.0m;
    private readonly decimal _fuelSurchargePerPassenger = 15m;

    public decimal CalculateCost(TripRequest r)
    {
        Validate(r);
        decimal perKm = _basePerKm * r.RegionalMultiplier;
        decimal classMultiplier = r.TravelClass == TravelClass.Business ? _businessMultiplier : 1.0m;

        decimal distanceCost = perKm * r.DistanceKm * classMultiplier;
        decimal baggageCost = 0.02m * r.BaggageKg; // небольшая плата за кг багажа
        decimal surcharge = _fuelSurchargePerPassenger * r.Passengers;

        decimal subtotalPerPassenger = distanceCost + baggageCost + surcharge;
        return subtotalPerPassenger * r.Passengers;
    }

    private void Validate(TripRequest r)
    {
        if (r.DistanceKm < 0) throw new ArgumentException("Distance must be non-negative");
        if (r.Passengers <= 0) throw new ArgumentException("There must be at least one passenger");
    }
}
