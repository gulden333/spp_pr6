namespace spp_pr6.StockExchange;

using System;

public class TradingBot : IStockObserver
{
    private readonly string _name;
    private readonly decimal _buyThreshold;
    private readonly decimal _sellThreshold;

    public TradingBot(string name, decimal buyThreshold, decimal sellThreshold)
    {
        _name = name;
        _buyThreshold = buyThreshold;
        _sellThreshold = sellThreshold;
    }

    public void OnPriceUpdated(string symbol, decimal newPrice)
    {
        if (newPrice <= _buyThreshold)
            Console.WriteLine($"[Bot {_name}] BUY {symbol} at {newPrice}");
        else if (newPrice >= _sellThreshold)
            Console.WriteLine($"[Bot {_name}] SELL {symbol} at {newPrice}");
        else
            Console.WriteLine($"[Bot {_name}] HOLD {symbol} at {newPrice}");
    }
}
