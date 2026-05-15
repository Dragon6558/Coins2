using System.Collections.Generic;
using System.Linq;

namespace Coins.Helpers
{
    public class CurrencyInfo
    {
        public string Code { get; set; }   // "RUB"
        public string Symbol { get; set; } // "₽"
        public string Name { get; set; }   // "Рубль"

        public static List<CurrencyInfo> All => new()
        {
            new() { Code = "RUB", Symbol = "₽", Name = "Российский рубль" },
            new() { Code = "USD", Symbol = "$", Name = "Доллар США" },
            new() { Code = "EUR", Symbol = "€", Name = "Евро" }
        };

        public static string GetSymbol(string code) =>
            All.FirstOrDefault(c => c.Code == code)?.Symbol ?? code;
    }
}