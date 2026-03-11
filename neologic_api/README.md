# neologic_api

ASP.NET Core 8 Web API for the NeoLogic trading bot (NeoDataNet Companies Limited).

## Features

- **Auth**: Register, Login, Profile, Settings (JWT)
- **Trading**: Start/Stop bot, Place order, Close all positions
- **Portfolio**: Balance, equity, P&L, trade history
- **Market data**: Symbols, bid/ask, 24h stats
- **SignalR**: Real-time updates at `/hubs/trading`

## Run

1. Start the Python bot bridge (from the main NeoLogic repo):
   ```bash
   cd bot_bridge && uvicorn bot_bridge:app --host 0.0.0.0 --port 5050
   ```
2. Run this API:
   ```bash
   dotnet run
   ```
   - HTTP: http://localhost:5100  
   - HTTPS: https://localhost:7100  
   - Swagger: http://localhost:5100 (when `Development`)

## Database (SQL Server Express)

The app uses **SQL Server Express** by default. Connection string in `appsettings.json`:

- `Server=.\\SQLEXPRESS` — local default instance (use `localhost\\SQLEXPRESS` or `(localdb)\\mssqllocaldb` if needed).
- `Database=NeologicApi` — created automatically on first run.
- `Trusted_Connection=True` — Windows authentication.

For SQL login instead, use:  
`Server=.\\SQLEXPRESS;Database=NeologicApi;User Id=youruser;Password=yourpassword;TrustServerCertificate=True;`

## Config

Edit `appsettings.json`: `ConnectionStrings:DefaultConnection`, `Jwt:Secret`, `TradingBot:BaseUrl`, `Cors:AllowedOrigins`.
