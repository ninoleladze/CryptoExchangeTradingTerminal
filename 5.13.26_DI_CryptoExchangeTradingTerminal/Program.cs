Console.ForegroundColor = ConsoleColor.Magenta;
Console.WriteLine("  _____              __     \r\n / ___/_____ _____  / /____ \r\n/ /__/ __/ // / _ \\/ __/ _ \\\r\n\\___/_/  \\_, / .__/\\__/\\___/\r\n        /___/_/             ");
Console.ResetColor();

string TRADER_USER = "niniko";
string TRADER_PASS = "nini123";
string TRADER_EMAIL = "niniko@trader.com";
string AUTH_CODE = "999999";
string TRADER_PIN = "8842";

char KYC_LEVEL = 'B';
bool IS_VIP = true;
bool TWO_FA = true;

decimal BTC_PRICE = 67500.50m;
decimal ETH_PRICE = 3450.25m;
decimal SOL_PRICE = 142.80m;
decimal BNB_PRICE = 580.40m;
decimal XRP_PRICE = 0.62m;

decimal BTC_CHANGE = 2.45m;
decimal ETH_CHANGE = -1.20m;
decimal SOL_CHANGE = 5.80m;
decimal BNB_CHANGE = 0.75m;
decimal XRP_CHANGE = -3.10m;

decimal USDT_BAL = 15000000000m;
decimal BTC_BAL = 0.45m;
decimal ETH_BAL = 2.5m;
decimal SOL_BAL = 25.0m;
decimal BNB_BAL = 8.0m;
decimal XRP_BAL = 0m;

decimal TRADING_FEE = 0.001m;
decimal TOTAL_PNL = 2350.75m;
int TOTAL_TRADES = 187;

char CURRENCY = '$';


Console.WriteLine("Welcome to Crypto Trading Terminal!");
Console.WriteLine("==================================");

Console.Write("Please enter your username: ");
string userName = Console.ReadLine();

Console.Write("Please enter your password: ");
string password = Console.ReadLine();

if (userName == TRADER_USER && password == TRADER_PASS)
{
    if (TWO_FA)
    {
        Console.Write("Enter 2FA code: ");
        string code = Console.ReadLine();
        if (code != AUTH_CODE)
        {
            Console.BackgroundColor = ConsoleColor.Red;
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Error. Wrong 2FA code");
            Console.ResetColor();
            return;
        }
    }

    Console.Clear();
    Console.ForegroundColor = ConsoleColor.White;
    Console.WriteLine("Successfully logged in");
    Console.WriteLine("--- Info & Analytics ---");
    Console.WriteLine("1. Portfolio Total Value");
    Console.WriteLine("2. View All Balances");
    Console.WriteLine("3. Live Prices");
    Console.WriteLine("4. 24h Changes");
    Console.WriteLine("5. Trade History");
    Console.WriteLine("6. Active Orders");
    Console.WriteLine("7. Price Alerts");
    Console.WriteLine("8. P&L Statistics");
    Console.WriteLine("9. KYC Verification");
    Console.WriteLine("10. Fee Tariff");
    Console.WriteLine("--- Trading ---");
    Console.WriteLine("11. Market Buy");
    Console.WriteLine("12. Market Sell");
    Console.WriteLine("13. Limit Buy Order");
    Console.WriteLine("14. Limit Sell Order");
    Console.WriteLine("15. Stop-Loss");
    Console.WriteLine("16. Take-Profit");
    Console.WriteLine("17. Cancel Order");
    Console.WriteLine("18. Swap");
    Console.WriteLine("19. Create Price Alert");
    Console.WriteLine("20. Delete Alert");
    Console.WriteLine("--- Account & Security ---");
    Console.WriteLine("21. Fiat Deposit");
    Console.WriteLine("22. Fiat Withdraw");
    Console.WriteLine("23. Crypto Deposit");
    Console.WriteLine("24. Crypto Withdraw");
    Console.WriteLine("25. Change Password");
    Console.WriteLine("26. Toggle 2FA");
    Console.WriteLine("27. Security Log");
    Console.WriteLine("28. Staking");
    Console.WriteLine("29. Referral Program");
    Console.WriteLine("30. VIP Upgrade");
    Console.ResetColor();

    Console.Write("Choose Action: ");
    string menuChoice = Console.ReadLine();


    if (menuChoice == "1")
    {
        Console.Clear();
        decimal total = USDT_BAL + BTC_BAL * BTC_PRICE + ETH_BAL * ETH_PRICE + SOL_BAL * SOL_PRICE + BNB_BAL * BNB_PRICE + XRP_BAL * XRP_PRICE;
        Console.BackgroundColor = ConsoleColor.Green;
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine($"{TRADER_USER} Your Portfolio Total Is: {total} {CURRENCY}");
        Console.ResetColor();
    }
    else if (menuChoice == "2")
    {
        Console.Clear();
        Console.BackgroundColor = ConsoleColor.Green;
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("All Balances:");
        Console.ResetColor();
        Console.WriteLine($"USDT | {USDT_BAL} | {USDT_BAL} {CURRENCY}");
        Console.WriteLine($"BTC  | {BTC_BAL}  | {BTC_BAL * BTC_PRICE} {CURRENCY}");
        Console.WriteLine($"ETH  | {ETH_BAL}  | {ETH_BAL * ETH_PRICE} {CURRENCY}");
        Console.WriteLine($"SOL  | {SOL_BAL}  | {SOL_BAL * SOL_PRICE} {CURRENCY}");
        Console.WriteLine($"BNB  | {BNB_BAL}  | {BNB_BAL * BNB_PRICE} {CURRENCY}");
        Console.WriteLine($"XRP  | {XRP_BAL}  | {XRP_BAL * XRP_PRICE} {CURRENCY}");
    }
    else if (menuChoice == "3")
    {
        Console.Clear();
        Console.BackgroundColor = ConsoleColor.Green;
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("Market Watch:");
        Console.ResetColor();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"BTC/USDT: {BTC_PRICE} {CURRENCY}");
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"ETH/USDT: {ETH_PRICE} {CURRENCY}");
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine($"SOL/USDT: {SOL_PRICE} {CURRENCY}");
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine($"BNB/USDT: {BNB_PRICE} {CURRENCY}");
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.WriteLine($"XRP/USDT: {XRP_PRICE} {CURRENCY}");
        Console.ResetColor();
    }
    else if (menuChoice == "4")
    {
        Console.Clear();
        Console.BackgroundColor = ConsoleColor.Green;
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("24h Changes:");
        Console.ResetColor();

        if (BTC_CHANGE >= 0) Console.ForegroundColor = ConsoleColor.Green;
        else Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"BTC: {BTC_CHANGE} %");

        if (ETH_CHANGE >= 0) Console.ForegroundColor = ConsoleColor.Green;
        else Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"ETH: {ETH_CHANGE} %");

        if (SOL_CHANGE >= 0) Console.ForegroundColor = ConsoleColor.Green;
        else Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"SOL: {SOL_CHANGE} %");

        if (BNB_CHANGE >= 0) Console.ForegroundColor = ConsoleColor.Green;
        else Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"BNB: {BNB_CHANGE} %");

        if (XRP_CHANGE >= 0) Console.ForegroundColor = ConsoleColor.Green;
        else Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"XRP: {XRP_CHANGE} %");
        Console.ResetColor();
    }
    else if (menuChoice == "5")
    {
        Console.Clear();
        Console.BackgroundColor = ConsoleColor.Green;
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("Trade History:");
        Console.ResetColor();
        Console.WriteLine($"{TRADER_USER} -> BUY  BTC | 2026-05-10 | 3375 {CURRENCY}");
        Console.WriteLine($"{TRADER_USER} -> SELL ETH | 2026-05-09 | 3450 {CURRENCY}");
        Console.WriteLine($"{TRADER_USER} -> BUY  SOL | 2026-05-08 | 1428 {CURRENCY}");
        Console.WriteLine($"{TRADER_USER} -> BUY  BNB | 2026-05-07 | 1160 {CURRENCY}");
        Console.WriteLine($"{TRADER_USER} -> SELL BTC | 2026-05-05 | 1350 {CURRENCY}");
        Console.WriteLine($"{TRADER_USER} -> BUY  ETH | 2026-05-03 | 1725 {CURRENCY}");
        Console.WriteLine($"{TRADER_USER} -> SELL SOL | 2026-05-01 | 714  {CURRENCY}");
    }
    else if (menuChoice == "6")
    {
        Console.Clear();
        Console.BackgroundColor = ConsoleColor.Green;
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("Active Orders:");
        Console.ResetColor();
        Console.WriteLine("LIMIT #1001 BUY 0.1 BTC @ 65000 $");
        Console.WriteLine("STOP-LOSS    1.0 ETH @ 3300 $");
        Console.WriteLine("TAKE-PROFIT  5.0 SOL @ 160 $");
    }
    else if (menuChoice == "7")
    {
        Console.Clear();
        Console.BackgroundColor = ConsoleColor.Green;
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("Price Alerts:");
        Console.ResetColor();
        Console.WriteLine($"BTC -> 70000 {CURRENCY}");
        Console.WriteLine($"ETH -> 4000 {CURRENCY}");
    }
    else if (menuChoice == "8")
    {
        Console.Clear();
        decimal currVal = USDT_BAL + BTC_BAL * BTC_PRICE + ETH_BAL * ETH_PRICE + SOL_BAL * SOL_PRICE + BNB_BAL * BNB_PRICE + XRP_BAL * XRP_PRICE;
        decimal initial = 20000m;
        decimal pnl = currVal - initial;

        Console.BackgroundColor = ConsoleColor.Green;
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("P&L Statistics:");
        Console.ResetColor();
        Console.WriteLine($"Initial Deposit: {initial} {CURRENCY}");
        Console.WriteLine($"Current Value:   {currVal} {CURRENCY}");
        Console.WriteLine($"P&L:             {pnl} {CURRENCY}");
        Console.WriteLine($"Total Trades:    {TOTAL_TRADES}");
        Console.WriteLine($"Win Rate:        62.3 %");
        Console.WriteLine($"Best Trade:      +840.50 {CURRENCY}");
        Console.WriteLine($"Worst Trade:     -320.10 {CURRENCY}");
    }
    else if (menuChoice == "9")
    {
        Console.Clear();
        Console.BackgroundColor = ConsoleColor.Green;
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine($"KYC Level: {KYC_LEVEL}");
        Console.ResetColor();
        if (KYC_LEVEL == 'A') Console.WriteLine("Basic - Withdraw limit 1000 $/day");
        else if (KYC_LEVEL == 'B') Console.WriteLine("Intermediate - Withdraw limit 10000 $/day");
        else if (KYC_LEVEL == 'C') Console.WriteLine("Full - Withdraw limit unlimited");
    }
    else if (menuChoice == "10")
    {
        Console.Clear();
        Console.BackgroundColor = ConsoleColor.Green;
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("Fee Tariff:");
        Console.ResetColor();
        Console.WriteLine("VIP:     0.1 %");
        Console.WriteLine("Regular: 0.2 %");
        if (IS_VIP) Console.WriteLine("Your tier: VIP");
        else Console.WriteLine("Your tier: Regular");
    }
    else if (menuChoice == "11")
    {
        Console.Clear();
        Console.WriteLine("Choose coin (BTC/ETH/SOL/BNB/XRP): ");
        string coin = Console.ReadLine();
        Console.WriteLine("Enter amount: ");
        decimal amount = decimal.Parse(Console.ReadLine());

        decimal price = 0m;
        if (coin == "BTC") price = BTC_PRICE;
        else if (coin == "ETH") price = ETH_PRICE;
        else if (coin == "SOL") price = SOL_PRICE;
        else if (coin == "BNB") price = BNB_PRICE;
        else if (coin == "XRP") price = XRP_PRICE;

        if (price == 0 || amount <= 0)
        {
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine("Error. Wrong coin or amount");
            Console.ResetColor();
            return;
        }

        decimal cost = amount * price;
        decimal fee = cost * TRADING_FEE;
        decimal total = cost + fee;

        if (total > USDT_BAL)
        {
            Console.BackgroundColor = ConsoleColor.Red;
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Error. Not enough USDT");
            Console.ResetColor();
        }
        else
        {
            USDT_BAL = USDT_BAL - total;
            if (coin == "BTC") BTC_BAL = BTC_BAL + amount;
            else if (coin == "ETH") ETH_BAL = ETH_BAL + amount;
            else if (coin == "SOL") SOL_BAL = SOL_BAL + amount;
            else if (coin == "BNB") BNB_BAL = BNB_BAL + amount;
            else if (coin == "XRP") XRP_BAL = XRP_BAL + amount;

            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"Bought {amount} {coin} for {total} {CURRENCY} (fee {fee})");
            Console.ResetColor();
        }
    }
    else if (menuChoice == "12")
    {
        Console.Clear();
        Console.WriteLine("Choose coin: ");
        string coin = Console.ReadLine();
        Console.WriteLine("Enter amount: ");
        decimal amount = decimal.Parse(Console.ReadLine());

        decimal price = 0m;
        decimal bal = 0m;
        if (coin == "BTC") 
        {
            price = BTC_PRICE; bal = BTC_BAL; 
        }
        else if (coin == "ETH")
        {
            price = ETH_PRICE; bal = ETH_BAL; 
        }
        else if (coin == "SOL") 
        {
            price = SOL_PRICE; bal = SOL_BAL; 
        }
        else if (coin == "BNB") 
        { 
            price = BNB_PRICE; bal = BNB_BAL; 
        }
        else if (coin == "XRP")
        { price = XRP_PRICE; bal = XRP_BAL; 
        }

        if (price == 0 || amount <= 0)
        {
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine("Error. Wrong coin or amount");
            Console.ResetColor();
            return;
        }

        if (amount > bal)
        {
            Console.BackgroundColor = ConsoleColor.Red;
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Error. Not enough coins");
            Console.ResetColor();
        }
        else
        {
            decimal revenue = amount * price;
            decimal fee = revenue * TRADING_FEE;
            decimal net = revenue - fee;

            if (coin == "BTC") BTC_BAL = BTC_BAL - amount;
            else if (coin == "ETH") ETH_BAL = ETH_BAL - amount;
            else if (coin == "SOL") SOL_BAL = SOL_BAL - amount;
            else if (coin == "BNB") BNB_BAL = BNB_BAL - amount;
            else if (coin == "XRP") XRP_BAL = XRP_BAL - amount;
            USDT_BAL = USDT_BAL + net;

            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"Sold {amount} {coin}. Got {net} {CURRENCY} (fee {fee})");
            Console.ResetColor();
        }
    }
    else if (menuChoice == "13")
    {
        Console.Clear();
        Console.WriteLine("Coin: ");
        string coin = Console.ReadLine();
        Console.WriteLine("Price: ");
        decimal price = decimal.Parse(Console.ReadLine());
        Console.WriteLine("Amount: ");
        decimal amount = decimal.Parse(Console.ReadLine());

        if (price <= 0 || amount <= 0)
        {
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine("Error. Invalid price or amount");
            Console.ResetColor();
        }
        else
        {
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"Limit BUY order created: {amount} {coin} @ {price} {CURRENCY}");
            Console.ResetColor();
        }
    }
    else if (menuChoice == "14")
    {
        Console.Clear();
        Console.WriteLine("Coin: ");
        string coin = Console.ReadLine();
        Console.WriteLine("Price: ");
        decimal price = decimal.Parse(Console.ReadLine());
        Console.WriteLine("Amount: ");
        decimal amount = decimal.Parse(Console.ReadLine());

        if (price <= 0 || amount <= 0)
        {
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine("Error. Invalid price or amount");
            Console.ResetColor();
        }
        else
        {
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"Limit SELL order created: {amount} {coin} @ {price} {CURRENCY}");
            Console.ResetColor();
        }
    }
    else if (menuChoice == "15")
    {
        Console.Clear();
        Console.WriteLine("Coin: ");
        string coin = Console.ReadLine();
        Console.WriteLine("Amount: ");
        decimal amount = decimal.Parse(Console.ReadLine());
        Console.WriteLine("Stop Price: ");
        decimal stopPrice = decimal.Parse(Console.ReadLine());

        decimal currentPrice = 0m;
        if (coin == "BTC") currentPrice = BTC_PRICE;
        else if (coin == "ETH") currentPrice = ETH_PRICE;
        else if (coin == "SOL") currentPrice = SOL_PRICE;
        else if (coin == "BNB") currentPrice = BNB_PRICE;
        else if (coin == "XRP") currentPrice = XRP_PRICE;

        if (stopPrice >= currentPrice || amount <= 0)
        {
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine("Error. Stop price must be lower than current price");
            Console.ResetColor();
        }
        else
        {
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"Stop-Loss set: {amount} {coin} @ {stopPrice} {CURRENCY}");
            Console.ResetColor();
        }
    }
    else if (menuChoice == "16")
    {
        Console.Clear();
        Console.WriteLine("Coin: ");
        string coin = Console.ReadLine();
        Console.WriteLine("Amount: ");
        decimal amount = decimal.Parse(Console.ReadLine());
        Console.WriteLine("Take Profit Price: ");
        decimal tpPrice = decimal.Parse(Console.ReadLine());

        decimal currentPrice = 0m;
        if (coin == "BTC") currentPrice = BTC_PRICE;
        else if (coin == "ETH") currentPrice = ETH_PRICE;
        else if (coin == "SOL") currentPrice = SOL_PRICE;
        else if (coin == "BNB") currentPrice = BNB_PRICE;
        else if (coin == "XRP") currentPrice = XRP_PRICE;

        if (tpPrice <= currentPrice || amount <= 0)
        {
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine("Error. Take Profit price must be higher than current");
            Console.ResetColor();
        }
        else
        {
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"Take-Profit set: {amount} {coin} @ {tpPrice} {CURRENCY}");
            Console.ResetColor();
        }
    }
    else if (menuChoice == "17")
    {
        Console.Clear();
        Console.WriteLine("Enter Order ID: ");
        string orderId = Console.ReadLine();
        Console.BackgroundColor = ConsoleColor.Green;
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine($"Order #{orderId} cancelled.");
        Console.ResetColor();
    }
    else if (menuChoice == "18")
    {
        Console.Clear();
        Console.WriteLine("From coin: ");
        string fromCoin = Console.ReadLine();
        Console.WriteLine("To coin: ");
        string toCoin = Console.ReadLine();
        Console.WriteLine("Amount: ");
        decimal amount = decimal.Parse(Console.ReadLine());

        decimal fromPrice = 0m;
        decimal toPrice = 0m;
        decimal fromBal = 0m;
        if (fromCoin == "BTC") { 
            fromPrice = BTC_PRICE; fromBal = BTC_BAL;
        }
        else if (fromCoin == "ETH") {
            fromPrice = ETH_PRICE; fromBal = ETH_BAL; 
        }
        else if (fromCoin == "SOL") { 
            fromPrice = SOL_PRICE; fromBal = SOL_BAL; 
        }
        else if (fromCoin == "BNB") {
            fromPrice = BNB_PRICE; fromBal = BNB_BAL;
        }
        else if (fromCoin == "XRP") {
            fromPrice = XRP_PRICE; fromBal = XRP_BAL;
        }


        if (toCoin == "BTC") toPrice = BTC_PRICE;
        else if (toCoin == "ETH") toPrice = ETH_PRICE;
        else if (toCoin == "SOL") toPrice = SOL_PRICE;
        else if (toCoin == "BNB") toPrice = BNB_PRICE;
        else if (toCoin == "XRP") toPrice = XRP_PRICE;

        if (fromPrice == 0 || toPrice == 0 || fromCoin == toCoin || amount <= 0)
        {
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine("Error. Invalid swap");
            Console.ResetColor();
            return;
        }

        if (amount > fromBal)
        {
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine("Error. Not enough balance");
            Console.ResetColor();
        }
        else
        {
            decimal usdValue = amount * fromPrice;
            decimal received = (usdValue / toPrice) * (1 - TRADING_FEE);

            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"Swapped {amount} {fromCoin} -> {received} {toCoin}");
            Console.ResetColor();
        }
    }
    else if (menuChoice == "19")
    {
        Console.Clear();
        Console.WriteLine("Coin: ");
        string coin = Console.ReadLine();
        Console.WriteLine("Target Price: ");
        decimal target = decimal.Parse(Console.ReadLine());

        if (target <= 0)
        {
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine("Error. Invalid price");
            Console.ResetColor();
        }
        else
        {
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"Alert created: {coin} -> {target} {CURRENCY}");
            Console.ResetColor();
        }
    }
    else if (menuChoice == "20")
    {
        Console.Clear();
        Console.WriteLine("Coin to remove alert for: ");
        string coin = Console.ReadLine();
        Console.BackgroundColor = ConsoleColor.Green;
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine($"Alert for {coin} deleted.");
        Console.ResetColor();
    }
    else if (menuChoice == "21")
    {
        Console.Clear();
        Console.WriteLine("Currency (USD/GEL): ");
        string curr = Console.ReadLine();
        Console.WriteLine("Amount: ");
        decimal amount = decimal.Parse(Console.ReadLine());

        if (amount <= 0)
        {
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine("Error. Invalid amount");
            Console.ResetColor();
        }
        else
        {
            decimal usd = amount;
            if (curr == "GEL") usd = amount / 2.7m;
            USDT_BAL = USDT_BAL + usd;
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"Deposited {usd} {CURRENCY}. New balance: {USDT_BAL} {CURRENCY}");
            Console.ResetColor();
        }
    }
    else if (menuChoice == "22")
    {
        Console.Clear();
        Console.WriteLine("Enter PIN: ");
        string pin = Console.ReadLine();
        Console.WriteLine("Amount USD: ");
        decimal amount = decimal.Parse(Console.ReadLine());

        if (pin != TRADER_PIN)
        {
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine("Error. Wrong PIN");
            Console.ResetColor();
            return;
        }

        decimal limit = 0m;
        if (KYC_LEVEL == 'A') limit = 1000m;
        else if (KYC_LEVEL == 'B') limit = 10000m;
        else if (KYC_LEVEL == 'C') limit = 999999999m;

        if (amount <= 0 || amount > USDT_BAL)
        {
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine("Error. Invalid amount or not enough USDT");
            Console.ResetColor();
        }
        else if (amount > limit)
        {
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine($"Error. KYC {KYC_LEVEL} limit is {limit} {CURRENCY}");
            Console.ResetColor();
        }
        else
        {
            USDT_BAL = USDT_BAL - amount;
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"Withdrew {amount} {CURRENCY}. Balance: {USDT_BAL} {CURRENCY}");
            Console.ResetColor();
        }
    }
    else if (menuChoice == "23")
    {
        Console.Clear();

       
        Console.BackgroundColor = ConsoleColor.DarkMagenta;
        Console.WriteLine(" _______  _______    __   __  _______  ______      _______  _______  __   __  ___   _______  _______  ___   ______   ______  \r\n|       ||       |  |  | |  ||       ||    _ |    |       ||   _   ||  | |  ||   | |       ||       ||   | |      | |      | \r\n|    ___||  _____|  |  |_|  ||    ___||   | ||    |    ___||  |_|  ||  |_|  ||   | |    ___||    ___||___| |  _    ||  _    |\r\n|   |___ | |_____   |       ||   |___ |   |_||_   |   | __ |       ||       ||   | |   | __ |   |___  ___  | | |   || | |   |\r\n|    ___||_____  |  |       ||    ___||    __  |  |   ||  ||       ||       ||   | |   ||  ||    ___||   | | |_|   || |_|   |\r\n|   |___  _____| |   |     | |   |___ |   |  | |  |   |_| ||   _   | |     | |   | |   |_| ||   |___ |___| |       ||       |\r\n|_______||_______|    |___|  |_______||___|  |_|  |_______||__| |__|  |___|  |___| |_______||_______|      |______| |______| ");
        Console.ResetColor();

        //Console.WriteLine("Choose coin: ");
        //string coin = Console.ReadLine();

        //string address = "";
        //if (coin == "BTC") address = "sdkmkfmskfl";
        //else if (coin == "ETH") address = "sdjcnsjkcnksd";
        //else if (coin == "SOL") address = "fdsewfc3N7Uo";
        //else if (coin == "BNB") address = "sdffdszykzq3ar5nm";
        //else if (coin == "XRP") address = "dfsefsFczFgL";

        //if (address == "")
        //{
        //    Console.BackgroundColor = ConsoleColor.Red;
        //    Console.WriteLine("Error. Unknown coin");
        //    Console.ResetColor();
        //}
        //else
        //{
        //    Console.BackgroundColor = ConsoleColor.Green;
        //    Console.ForegroundColor = ConsoleColor.White;
        //    Console.WriteLine($"Your {coin} deposit address:");
        //    Console.ResetColor();
        //    Console.WriteLine(address);
        //}
    }
    else if (menuChoice == "24")
    {
        Console.Clear();

        string BTC_ADDRESS = "bc1qxy2kgdyg2n0yr";
        string ETH_ADDRESS = "0x742d35Cc66353292";
        string SOL_ADDRESS = "7EYnhQoR9YM3N7Uo";
        string BNB_ADDRESS = "bnb1grpf0955h0ykzq3ar5nm";
        string XRP_ADDRESS = "rN7n7otQDd6FczFgL";

        Console.WriteLine("Enter PIN: ");
        string pin = Console.ReadLine();

        if (pin != TRADER_PIN)
        {
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine("Error. Wrong PIN");
            Console.ResetColor();
            return;
        }

        if (TWO_FA)
        {
            Console.WriteLine("Enter 2FA code: ");
            string code = Console.ReadLine();

            if (code != AUTH_CODE)
            {
                Console.BackgroundColor = ConsoleColor.Red;
                Console.WriteLine("Error. Wrong 2FA");
                Console.ResetColor();
                return;
            }
        }

        Console.WriteLine("Coin: ");
        string coin = Console.ReadLine().ToUpper();

        Console.WriteLine("Amount: ");
        decimal amount = decimal.Parse(Console.ReadLine());

        Console.WriteLine("Address: ");
        string toAddress = Console.ReadLine();

        bool addressOk = false;

        if (coin == "BTC" && toAddress == BTC_ADDRESS) addressOk = true;
        else if (coin == "ETH" && toAddress == ETH_ADDRESS) addressOk = true;
        else if (coin == "SOL" && toAddress == SOL_ADDRESS) addressOk = true;
        else if (coin == "BNB" && toAddress == BNB_ADDRESS) addressOk = true;
        else if (coin == "XRP" && toAddress == XRP_ADDRESS) addressOk = true;

        if (!addressOk || amount <= 0)
        {
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine("Error. Invalid address or amount");
            Console.ResetColor();
        }
        else
        {
            decimal bal = 0m;

            if (coin == "BTC") bal = BTC_BAL;
            else if (coin == "ETH") bal = ETH_BAL;
            else if (coin == "SOL") bal = SOL_BAL;
            else if (coin == "BNB") bal = BNB_BAL;
            else if (coin == "XRP") bal = XRP_BAL;

            if (amount > bal)
            {
                Console.BackgroundColor = ConsoleColor.Red;
                Console.WriteLine("Error. Not enough balance");
                Console.ResetColor();
            }
            else
            {
                if (coin == "BTC") BTC_BAL -= amount;
                else if (coin == "ETH") ETH_BAL -= amount;
                else if (coin == "SOL") SOL_BAL -= amount;
                else if (coin == "BNB") BNB_BAL -= amount;
                else if (coin == "XRP") XRP_BAL -= amount;

                Console.BackgroundColor = ConsoleColor.Green;
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine($"Sent {amount} {coin} to {toAddress}");
                Console.ResetColor();
            }
        }
    }
    else if (menuChoice == "25")
    {
        Console.Clear();
        Console.WriteLine("Old password: ");
        string oldP = Console.ReadLine();
        Console.WriteLine("New password: ");
        string newP = Console.ReadLine();
        Console.WriteLine("Confirm: ");
        string confirmP = Console.ReadLine();

        if (oldP != TRADER_PASS)
        {
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine("Error. Wrong old password");
            Console.ResetColor();
        }
        else if (newP.Length < 8)
        {
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine("Error. Password too short");
            Console.ResetColor();
        }
        else if (newP != confirmP)
        {
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine("Error. Passwords do not match");
            Console.ResetColor();
        }
        else
        {
            TRADER_PASS = newP;
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Password changed successfully");
            Console.ResetColor();
        }
    }
    else if (menuChoice == "26")
    {
        Console.Clear();
        Console.WriteLine("Enter PIN: ");
        string pin = Console.ReadLine();

        if (pin != TRADER_PIN)
        {
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine("Error. Wrong PIN");
            Console.ResetColor();
        }
        else
        {
            if (TWO_FA) TWO_FA = false;
            else TWO_FA = true;

            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.White;
            if (TWO_FA) Console.WriteLine("2FA is now ON");
            else Console.WriteLine("2FA is now OFF");
            Console.ResetColor();
        }
    }
    else if (menuChoice == "27")
    {
        Console.Clear();
        Console.BackgroundColor = ConsoleColor.Green;
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("Security Log:");
        Console.ResetColor();
        Console.WriteLine("2026-05-13 09:42 | 192.168.1.10 | Success");
        Console.WriteLine("2026-05-12 21:15 | 192.168.1.10 | Success");
        Console.WriteLine("2026-05-12 14:33 | 85.114.32.99 | Failed");
    }
    else if (menuChoice == "28")
    {
        Console.Clear();
        Console.WriteLine("Coin to stake (ETH/SOL/BNB): ");
        string coin = Console.ReadLine();
        Console.WriteLine("Amount: ");
        decimal amount = decimal.Parse(Console.ReadLine());

        decimal bal = 0m;
        if (coin == "ETH") bal = ETH_BAL;
        else if (coin == "SOL") bal = SOL_BAL;
        else if (coin == "BNB") bal = BNB_BAL;

        if (amount <= 0 || amount > bal || bal == 0)
        {
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine("Error. Invalid amount or coin not stakeable");
            Console.ResetColor();
        }
        else
        {
            decimal yearly = amount * 0.08m;
            decimal monthly = yearly / 12m;
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"Staked {amount} {coin} @ 8% APY");
            Console.ResetColor();
            Console.WriteLine($"Yearly return: {yearly} {coin}");
            Console.WriteLine($"Monthly return: {monthly} {coin}");
        }
    }
    else if (menuChoice == "29")
    {
        Console.Clear();
        Console.BackgroundColor = ConsoleColor.Green;
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("Referral Program:");
        Console.ResetColor();
        Console.WriteLine("Your code: LASHA-PRO-2025");
        Console.WriteLine("Friends invited: 4");
        Console.WriteLine($"Earned bonus: 125.50 {CURRENCY}");
        Console.WriteLine("Per referral: $25 + 10% trading fee");
    }
    else if (menuChoice == "30")
    {
        Console.Clear();
        if (IS_VIP)
        {
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("You are already VIP");
            Console.ResetColor();
        }
        else if (KYC_LEVEL != 'C')
        {
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine($"Error. VIP requires KYC Level C. Yours is {KYC_LEVEL}");
            Console.ResetColor();
        }
        else
        {
            Console.WriteLine("Enter PIN: ");
            string pin = Console.ReadLine();
            decimal vipFee = 500m;

            if (pin != TRADER_PIN)
            {
                Console.BackgroundColor = ConsoleColor.Red;
                Console.WriteLine("Error. Wrong PIN");
                Console.ResetColor();
            }
            else if (USDT_BAL < vipFee)
            {
                Console.BackgroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error. VIP fee is {vipFee} {CURRENCY}. Not enough USDT.");
                Console.ResetColor();
            }
            else
            {
                USDT_BAL = USDT_BAL - vipFee;
                IS_VIP = true;
                TRADING_FEE = 0.001m;
                Console.BackgroundColor = ConsoleColor.Green;
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("VIP activated! New fee: 0.1%");
                Console.ResetColor();
            }
        }
    }
    else
    {
        Console.BackgroundColor = ConsoleColor.Red;
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("Error. Wrong action");
        Console.ResetColor();
    }
}
else
{
    Console.ForegroundColor = ConsoleColor.White;
    Console.BackgroundColor = ConsoleColor.Red;
    Console.WriteLine("Error. Wrong credentials");
    Console.ResetColor();
}