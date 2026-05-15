using System.Collections.Generic;
using System.Windows.Media;

namespace Coins.Converters
{
    public class CategoryIconOption
    {
        public string Title { get; }
        public string Glyph { get; }

        public CategoryIconOption(string title, string glyph)
        {
            Title = title;
            Glyph = glyph;
        }
    }

    public class CategoryColorOption
    {
        public string Title { get; }
        public string Hex { get; }
        public SolidColorBrush Brush { get; }

        public CategoryColorOption(string title, string hex)
        {
            Title = title;
            Hex = hex;
            Brush = (SolidColorBrush)new BrushConverter().ConvertFromString(hex)!;
        }
    }

    public static class CategoryResources
    {
        public static List<CategoryIconOption> Icons => new()
        {
            new("Счета", "\uEC5B"), new("Транспорт", "\uE804"), new("Продукты", "\uECAD"),
            new("Жилье", "\uEA8A"), new("Развлечения", "\uE7FC"), new("Здоровье", "\uEB52"),
            new("Подписки", "\uE8F1"), new("Другое", "\uE712"), new("Подарок", "\uF133"),
            new("Еда", "\uED56"), new("Напитки", "\uEC32"), new("Самолет", "\uE725"),
            new("Отель", "\uE709"), new("Спорт", "\uE916"), new("Книга", "\uE736"),
            new("Кино", "\uE714"), new("Музыка", "\uE8D6"), new("Питомцы", "\uEAF9"),
            new("Шоппинг", "\uE719"), new("Работа", "\uE787"), new("Образование", "\uE7BE")
        };

        public static List<CategoryColorOption> Colors => new()
        {
            new("Синий", "#1565C0"),
            new("Зеленый", "#2E7D32"),
            new("Красный", "#D13438"),
            new("Фиолетовый", "#7C4DFF"),
            new("Оранжевый", "#FF8F00"),
            new("Бирюзовый", "#00838F"),
            new("Серый", "#607D8B"),
            new("Розовый", "#C2185B")
        };

    }
}