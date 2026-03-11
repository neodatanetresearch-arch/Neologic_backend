-- Run this once if your Users table already exists and had NOT NULL Binance columns.
-- Makes BinanceApiKey and BinanceApiSecret nullable (we no longer store keys in DB).

USE pub;  -- or your database name

ALTER TABLE Users ALTER COLUMN BinanceApiKey NVARCHAR(256) NULL;
ALTER TABLE Users ALTER COLUMN BinanceApiSecret NVARCHAR(256) NULL;
