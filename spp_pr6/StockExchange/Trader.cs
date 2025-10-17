namespace spp_pr6.StockExchange;

using System;

public class Trader : IStockObserver
{
    private readonly string _name;
    public Trader(string name) => _name = name;
    public void OnPriceUpdated(string symbol, decimal newPrice)
    {
        Console.WriteLine($"[Trader {_name}] {symbol} price updated to {newPrice}");
    }
}
