namespace spp_pr6.StockExchange;

public interface IStockObserver
{
    // symbol — тикер акции, newPrice — новая цена
    void OnPriceUpdated(string symbol, decimal newPrice);
}
