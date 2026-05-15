using System;

namespace Coins.Models
{
    public class Category
    {
        public int Id { get; set; }

        public Guid UserId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? IconGlyph { get; set; }

        public string? ColorHex { get; set; }

        public bool IsBuiltIn { get; set; }

        public bool IsActive { get; set; } = true;

        public User? User { get; set; }
    }
}