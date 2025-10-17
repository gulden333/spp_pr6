namespace spp_pr6.StockExchange;

using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IStockExchange
{
    void Subscribe(string symbol, IStockObserver observer);
    void Unsubscribe(string symbol, IStockObserver observer);
    IReadOnlyDictionary<string, List<IStockObserver>> GetSubscriptions();
    Task UpdatePriceAsync(string symbol, decimal newPrice);
}
