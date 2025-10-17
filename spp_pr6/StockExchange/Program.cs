namespace spp_pr6.StockExchange;

using System;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        var exchange = new StockExchange();

        var traderAlice = new Trader("Alice");
        var botJoe = new TradingBot("JoeBot", buyThreshold: 95m, sellThreshold: 110m);
        var email = new EmailNotifier("user@domain.com");

        // Подписки на тикеры
        exchange.Subscribe("ACME", traderAlice);
        exchange.Subscribe("ACME", botJoe);
        exchange.Subscribe("ACME", email);

        exchange.Subscribe("FOO", botJoe); // бот следит за двумя акциями

        // Симуляция изменения цен
        await exchange.UpdatePriceAsync("ACME", 100m);
        await exchange.UpdatePriceAsync("ACME", 92.5m);
        await exchange.UpdatePriceAsync("FOO", 50m);
        await exchange.UpdatePriceAsync("ACME", 115m);

        // Лог: подписчики по тикеру
        var subscriptions = exchange.GetSubscriptions();
        Console.WriteLine("\n--- Subscriptions report ---");
        foreach (var kv in subscriptions)
        {
            Console.WriteLine($"{kv.Key}: {kv.Value.Count} subscribers");
        }
    }
}
