using Microsoft.EntityFrameworkCore;
using NeologicApi.Data;
using NeologicApi.Models;

namespace NeologicApi.Services;

public class ChatBotService : IChatBotService
{
    private readonly AppDbContext _db;
    private readonly ITradingBotService _trading;

    public ChatBotService(AppDbContext db, ITradingBotService trading)
    {
        _db = db;
        _trading = trading;
    }

    public async Task<ChatMessage> SendMessageAsync(int userId, string content)
    {
        var userMsg = new ChatMessage { UserId = userId, Content = content, IsFromBot = false, CreatedAt = DateTime.UtcNow };
        _db.ChatMessages.Add(userMsg);
        await _db.SaveChangesAsync();

        var response = await GenerateResponseAsync(userId, content);

        var botMsg = new ChatMessage { UserId = userId, Content = response, IsFromBot = true, CreatedAt = DateTime.UtcNow };
        _db.ChatMessages.Add(botMsg);
        await _db.SaveChangesAsync();

        return botMsg;
    }

    public async Task<List<ChatMessage>> GetHistoryAsync(int userId, int limit = 50)
    {
        return await _db.ChatMessages
            .Where(c => c.UserId == userId)
            .OrderByDescending(c => c.CreatedAt)
            .Take(limit)
            .OrderBy(c => c.CreatedAt)
            .ToListAsync();
    }

    private async Task<string> GenerateResponseAsync(int userId, string input)
    {
        var lower = input.ToLower().Trim();

        if (lower.Contains("balance") || lower.Contains("portfolio") || lower.Contains("equity"))
        {
            var portfolio = await _trading.GetPortfolioAsync(userId);
            return $"📊 Your portfolio:\n• Balance: ${portfolio.Balance:F2}\n• Equity: ${portfolio.Equity:F2}\n• P&L: ${portfolio.TotalPnl:F2}\n• Win Rate: {portfolio.WinRate:F1}%\n• Open Positions: {portfolio.OpenPositions}";
        }

        if (lower.Contains("bot") && (lower.Contains("status") || lower.Contains("running")))
        {
            var status = await _trading.GetBotStatusAsync(userId);
            return status.IsRunning
                ? $"🤖 Your bot is running!\n• Symbol: {status.Symbol}\n• Timeframe: {status.Timeframe}\n• Started: {status.StartedAt:g}"
                : $"🤖 Your bot is currently stopped. {status.Message}";
        }

        if (lower.Contains("trade") && (lower.Contains("history") || lower.Contains("recent") || lower.Contains("last")))
        {
            var trades = await _trading.GetTradeHistoryAsync(userId, 1, 5);
            if (trades.Count == 0) return "📋 You have no recent trades.";
            var lines = trades.Select(t =>
                $"• {t.Symbol} {t.Side} @ ${t.EntryPrice:F2} — {(t.PnlUsd >= 0 ? "+" : "")}${t.PnlUsd:F2} ({t.Status})");
            return $"📋 Recent trades:\n{string.Join("\n", lines)}";
        }

        if (lower.Contains("help") || lower == "?" || lower.Contains("what can"))
        {
            return "🤖 I'm your NeoLogic trading assistant! Try asking:\n• \"What's my balance?\"\n• \"Is my bot running?\"\n• \"Show recent trades\"\n• \"What pairs can I trade?\"\n• \"How do I start the bot?\"\n• \"What's the win rate?\"";
        }

        if (lower.Contains("pair") || lower.Contains("symbol") || lower.Contains("what can i trade"))
        {
            try
            {
                var symbols = await _trading.GetAvailableSymbolsAsync();
                var top = symbols.Take(10).Select(s => s.Symbol);
                return $"📈 Top trading pairs:\n{string.Join(", ", top)}\n\nUse the Trade page to place orders.";
            }
            catch { return "📈 Popular pairs include BTCUSDT, ETHUSDT, BNBUSDT. Check the Trade page for the full list."; }
        }

        if (lower.Contains("start") && lower.Contains("bot"))
        {
            return "🚀 To start the bot:\n1. Go to the **Bot Control** page\n2. Click **Start bot**\n3. Enter your Binance API key and secret\n4. Click confirm\n\nThe bot will trade based on your configured symbol, timeframe, and risk settings.";
        }

        if (lower.Contains("win rate") || lower.Contains("winrate"))
        {
            var portfolio = await _trading.GetPortfolioAsync(userId);
            return $"🎯 Your win rate is {portfolio.WinRate:F1}% across {portfolio.TotalTrades} total trades.";
        }

        if (lower.Contains("setting") || lower.Contains("config") || lower.Contains("leverage"))
        {
            var user = await _db.Users.FindAsync(userId);
            if (user == null) return "Unable to load settings.";
            return $"⚙️ Your trading settings:\n• Symbol: {user.PreferredSymbol}\n• Timeframe: {user.PreferredTimeframe}\n• Leverage: {user.Leverage}x\n• Margin: {user.MarginType}\n• Risk: {user.RiskPercent}%\n\nGo to Settings to update.";
        }

        if (lower.Contains("hello") || lower.Contains("hi") || lower.Contains("hey"))
        {
            return "👋 Hello! I'm your NeoLogic trading assistant. Ask me about your portfolio, bot status, recent trades, or type **help** to see all commands.";
        }

        return "🤖 I can help with:\n• Portfolio & balance info\n• Bot status\n• Trade history\n• Trading pairs\n• Settings overview\n\nType **help** for all commands.";
    }
}
