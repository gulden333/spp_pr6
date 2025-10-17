namespace spp_pr6;

public enum TravelClass { Economy, Business }
public record TripRequest(
    decimal DistanceKm,
    int Passengers,
    TravelClass TravelClass,
    int Adults,
    int Children,
    int Seniors,
    decimal BaggageKg,
    bool HasPriorityBoarding,
    decimal RegionalMultiplier = 1.0m
);
