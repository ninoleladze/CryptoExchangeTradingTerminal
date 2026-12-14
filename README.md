# Crypto Exchange Trading Terminal

[![Build](https://github.com/ninoleladze/CryptoExchangeTradingTerminal/actions/workflows/build.yml/badge.svg)](https://github.com/ninoleladze/CryptoExchangeTradingTerminal/actions/workflows/build.yml)

A colorful console simulation of a crypto exchange terminal, written in C# (.NET 10). The user logs in with a password and a 2FA code, then manages a demo portfolio of BTC, ETH, SOL, BNB, XRP and USDT from a menu of trading and account actions.

Built as a practice project for C# fundamentals: variables and types, conditions, loops, `switch`, input validation and console formatting.

## Features

**Portfolio and market**
- Portfolio total value and all balances
- Live prices and 24h changes
- Trade history, active orders, P&L statistics

**Trading**
- Market buy / sell
- Limit buy / sell orders
- Stop-loss and take-profit
- Cancel orders, swap between coins

**Account**
- Price alerts (create, delete)
- KYC verification level, VIP status and fee tariff
- Login with password + 2FA code and a PIN check for sensitive actions

## Run

```bash
cd 5.13.26_DI_CryptoExchangeTradingTerminal
dotnet run
```

Demo login: `niniko` / `nini123`, 2FA code `999999`. All data is fake and lives in memory.
