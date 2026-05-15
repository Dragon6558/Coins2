using Coins.Converters;
using Coins.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Coins.Data
{
    public static class CategorySeeder
    {
        public static void EnsureDefaultCategories(AppDbContext db, Guid userId)
        {
            bool alreadyHasBuiltIn = db.Categories.Any(c => c.UserId == userId && c.IsBuiltIn);

            if (alreadyHasBuiltIn)
                return;

            var icons = CategoryResources.Icons;
            var colors = CategoryResources.Colors;

            var defaults = new List<Category>
            {
                new Category
                {
                    UserId = userId,
                    Name = "Счета",
                    IconGlyph = icons.First(x => x.Title == "Счета").Glyph,
                    ColorHex = colors.First(x => x.Title == "Синий").Hex,
                    IsBuiltIn = true,
                    IsActive = true
                },
                new Category
                {
                    UserId = userId,
                    Name = "Транспорт",
                    IconGlyph = icons.First(x => x.Title == "Транспорт").Glyph,
                    ColorHex = colors.First(x => x.Title == "Бирюзовый").Hex,
                    IsBuiltIn = true,
                    IsActive = true
                },
                new Category
                {
                    UserId = userId,
                    Name = "Продукты",
                    IconGlyph = icons.First(x => x.Title == "Продукты").Glyph,
                    ColorHex = colors.First(x => x.Title == "Красный").Hex,
                    IsBuiltIn = true,
                    IsActive = true
                },
                new Category
                {
                    UserId = userId,
                    Name = "Жилье",
                    IconGlyph = icons.First(x => x.Title == "Жилье").Glyph,
                    ColorHex = colors.First(x => x.Title == "Фиолетовый").Hex,
                    IsBuiltIn = true,
                    IsActive = true
                },
                new Category
                {
                    UserId = userId,
                    Name = "Развлечения",
                    IconGlyph = icons.First(x => x.Title == "Развлечения").Glyph,
                    ColorHex = colors.First(x => x.Title == "Оранжевый").Hex,
                    IsBuiltIn = true,
                    IsActive = true
                },
                new Category
                {
                    UserId = userId,
                    Name = "Здоровье",
                    IconGlyph = icons.First(x => x.Title == "Здоровье").Glyph,
                    ColorHex = colors.First(x => x.Title == "Зеленый").Hex,
                    IsBuiltIn = true,
                    IsActive = true
                },
                new Category
                {
                    UserId = userId,
                    Name = "Подписки",
                    IconGlyph = icons.First(x => x.Title == "Подписки").Glyph,
                    ColorHex = colors.First(x => x.Title == "Розовый").Hex,
                    IsBuiltIn = true,
                    IsActive = true
                },
                new Category
                {
                    UserId = userId,
                    Name = "Другое",
                    IconGlyph = icons.First(x => x.Title == "Другое").Glyph,
                    ColorHex = colors.First(x => x.Title == "Серый").Hex,
                    IsBuiltIn = true,
                    IsActive = true
                }
            };

            db.Categories.AddRange(defaults);
            db.SaveChanges();
        }
    }
}