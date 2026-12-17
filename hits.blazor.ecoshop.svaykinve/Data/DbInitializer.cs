using hits.blazor.ecoshop.svaykinve.Models;
using Microsoft.EntityFrameworkCore;

namespace hits.blazor.ecoshop.svaykinve.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(AppDbContext db)
    {
        await db.Database.EnsureCreatedAsync();

        if (await db.Categories.AnyAsync())
        {
            return;
        }

        var food = new Category { Name = "Продукты питания", Icon = "🥕" };
        var home = new Category { Name = "Эко-химия", Icon = "🧴" };
        var care = new Category { Name = "Косметика", Icon = "🧼" };
        var life = new Category { Name = "Товары для дома", Icon = "♻️" };

        var products = new List<Product>
        {
            new() { Name = "Яблоки органические, 1 кг", Description = "Яблоки из фермерского сада без пестицидов. Сладкие и хрустящие.", Price = 189, Icon = "🍎", Category = food },
            new() { Name = "Гречневая крупа эко, 800 г", Description = "Крупа из экологически чистых районов, без ГМО и удобрений.", Price = 159, Icon = "🌾", Category = food },
            new() { Name = "Мёд цветочный, 500 г", Description = "Натуральный фермерский мёд с небольшой пасеки.", Price = 520, Icon = "🍯", Category = food },
            new() { Name = "Чай травяной «Лесной», 50 г", Description = "Сбор иван-чая, мяты и душицы ручной сушки.", Price = 245, Icon = "🍵", Category = food },

            new() { Name = "Средство для мытья посуды, 500 мл", Description = "Биоразлагаемая формула на растительной основе, без хлора.", Price = 259, Icon = "🍽️", Category = home },
            new() { Name = "Стиральный порошок без фосфатов, 1,5 кг", Description = "Концентрированный порошок, подходит для детской одежды.", Price = 449, Icon = "🧺", Category = home },

            new() { Name = "Натуральное мыло ручной работы", Description = "Мыло на оливковом масле с лавандой, без сульфатов и красителей.", Price = 190, Icon = "🧼", Category = care },
            new() { Name = "Твёрдый шампунь с крапивой", Description = "Заменяет пару бутылок обычного шампуня, упаковка из картона.", Price = 380, Icon = "🌿", Category = care },

            new() { Name = "Бамбуковые зубные щётки, 4 шт.", Description = "Набор щёток с биоразлагаемой ручкой из бамбука.", Price = 349, Icon = "🪥", Category = life },
            new() { Name = "Сумка-шоппер из хлопка", Description = "Прочная многоразовая сумка вместо пластиковых пакетов.", Price = 420, Icon = "👜", Category = life },
            new() { Name = "Стеклянная бутылка для воды, 600 мл", Description = "Бутылка из боросиликатного стекла в силиконовом чехле.", Price = 690, Icon = "🍶", Category = life }
        };

        db.Categories.AddRange(food, home, care, life);
        db.Products.AddRange(products);
        await db.SaveChangesAsync();

        db.Reviews.AddRange(
            new Review { ProductId = products[0].Id, Author = "Анна", Rating = 5, Text = "Очень вкусные, пахнут настоящим садом!" },
            new Review { ProductId = products[0].Id, Author = "Игорь", Rating = 4, Text = "Хорошие яблоки, хотелось бы чуть крупнее." },
            new Review { ProductId = products[2].Id, Author = "Мария", Rating = 5, Text = "Настоящий мёд, густой и ароматный." },
            new Review { ProductId = products[8].Id, Author = "Олег", Rating = 5, Text = "Отличная замена пластиковым щёткам." },
            new Review { ProductId = products[7].Id, Author = "Анна", Rating = 3, Text = "Нормально, но нужно привыкнуть." });

        await db.SaveChangesAsync();
    }
}
