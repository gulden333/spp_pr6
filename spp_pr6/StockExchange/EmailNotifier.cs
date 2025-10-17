namespace spp_pr6.StockExchange;

using System;

public class EmailNotifier : IStockObserver
{
    private readonly string _email;
    public EmailNotifier(string email) => _email = email;

    public void OnPriceUpdated(string symbol, decimal newPrice)
    {
        // Симуляция отправки email
        Console.WriteLine($"[Email -> {_email}] {symbol} new price {newPrice}");
    }
}
