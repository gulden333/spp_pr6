namespace spp_pr6;

public interface ICostCalculationStrategy
{
    decimal CalculateCost(TripRequest request);
}
