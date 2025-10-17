namespace spp_pr6.StockExchange;

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class StockExchange : IStockExchange
{
    // подписки: тикер -> список наблюдателей
    private readonly ConcurrentDictionary<string, List<IStockObserver>> _subs = new();

    // логирование простое
    private void Log(string msg) => Console.WriteLine($"[Exchange] {msg}");

    public void Subscribe(string symbol, IStockObserver observer)
    {
        _subs.AddOrUpdate(symbol,
            _ => { Log($"Subscriber added to {symbol}"); return new List<IStockObserver> { observer }; },
            (_, list) =>
            {
                if (!list.Contains(observer)) list.Add(observer);
                Log($"Subscriber added to {symbol} (existing list)");
                return list;
            });
    }

    public void Unsubscribe(string symbol, IStockObserver observer)
    {
        if (_subs.TryGetValue(symbol, out var list))
        {
            if (list.Remove(observer)) Log($"Subscriber removed from {symbol}");
            else Log($"Attempt to remove non-subscribed observer from {symbol}");
        }
    }

    public IReadOnlyDictionary<string, List<IStockObserver>> GetSubscriptions()
        => _subs.ToDictionary(kv => kv.Key, kv => kv.Value);

    // Асинхронное уведомление (имитируем реальное время)
    public async Task UpdatePriceAsync(string symbol, decimal newPrice)
    {
        Log($"Price update {symbol} = {newPrice}");
        if (!_subs.TryGetValue(symbol, out var list) || list.Count == 0)
        {
            Log($"No subscribers for {symbol}");
            return;
        }

        var tasks = list.Select(obs => Task.Run(() =>
        {
            try
            {
                obs.OnPriceUpdated(symbol, newPrice);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Observer error] {ex.Message}");
            }
        })).ToArray();

        await Task.WhenAll(tasks);
    }
}
