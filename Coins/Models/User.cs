using System;
using System.Collections.Generic;
using System.Text;

namespace Coins.Models
{
    public class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string? FirstName { get; set; } // Добавили знак вопроса
        public string? LastName { get; set; }
        public string Email { get; set; } = string.Empty; // Или инициализируй пустой строкой
        public string PasswordHash { get; set; } = string.Empty;
        public List<Wallet> Wallets { get; set; } = [];
        public List<Category> Categories { get; set; } = new();
        public List<Transaction> Transactions { get; set; } = new();
    }
}