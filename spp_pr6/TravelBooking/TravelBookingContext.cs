namespace spp_pr6;

using System;

public class TravelBookingContext
{
    private ICostCalculationStrategy? _strategy;
    private IDiscount? _discount;

    public void SetStrategy(ICostCalculationStrategy strategy) => _strategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
    public void SetDiscount(IDiscount discount) => _discount = discount ?? throw new ArgumentNullException(nameof(discount));

    public decimal CalculateFinalCost(TripRequest request)
    {
        if (_strategy == null) throw new InvalidOperationException("Strategy not set");
        decimal baseCost = _strategy.CalculateCost(request);
        var applied = (_discount ?? new NoDiscount()).Apply(baseCost, request);
        // Можно добавить налог/комиссионирование
        decimal tax = applied * 0.05m; // 5% tax
        return applied + tax;
    }
}
