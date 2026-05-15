using System;
using System.Collections.Generic;
using System.Text;

namespace Coins.Models
{
    public class Wallet
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }
        public string? Description { get; set; }
        public string? Name { get; set; }
        public decimal? Balance { get; set; }
        public string? Currency { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsDefault { get; set; } = false;
        public WalletType Type { get; set; } = WalletType.Карта;
        public User? User { get; set; }
    }
}