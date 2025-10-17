namespace spp_pr6;

public interface IDiscount
{
    decimal Apply(decimal baseCost, TripRequest request);
}

public class NoDiscount : IDiscount
{
    public decimal Apply(decimal baseCost, TripRequest request) => baseCost;
}

public class AgeDiscount : IDiscount
{
    private readonly decimal _childDiscount = 0.5m; // дети — 50%
    private readonly decimal _seniorDiscount = 0.8m; // пенсионеры — 20% скидка => multiplier 0.8

    public decimal Apply(decimal baseCost, TripRequest request)
    {
        int totalPassengers = request.Passengers;
        if (totalPassengers == 0) return baseCost;
        // Рассчитываем средний множитель по типам пассажиров
        decimal childFactor = request.Children > 0 ? _childDiscount : 1.0m;
        decimal seniorFactor = request.Seniors > 0 ? _seniorDiscount : 1.0m;
        // упрощённо: комбинируем как средневзвешенный фактор
        decimal weighted = ((request.Adults * 1.0m) + (request.Children * childFactor) + (request.Seniors * seniorFactor)) / totalPassengers;
        return baseCost * weighted;
    }
}

public class PercentageDiscount : IDiscount
{
    private readonly decimal _percent; // 0.1 = 10% off
    public PercentageDiscount(decimal percent) { _percent = percent; }
    public decimal Apply(decimal baseCost, TripRequest request) => baseCost * (1 - _percent);
}
