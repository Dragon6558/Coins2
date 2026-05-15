using System;

namespace Coins.Helpers
{
    public static class GreetingService
    {
        public static string GetTimeBasedGreeting()
        {
            return DateTime.Now.Hour switch
            {
                >= 5 and < 12 => "Доброе утро",
                >= 12 and < 18 => "Добрый день",
                >= 18 and < 23 => "Добрый вечер",
                _ => "Доброй ночи"
            };
        }
    }
}