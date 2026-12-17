# 🌿 Эко-магазин (упрощённая версия)

Онлайн-платформа для продажи экологически чистых товаров. Blazor Web App (интерактивный серверный режим), .NET 8, EF Core + SQL Server LocalDB.

## Запуск

Откройте `hits.blazor.ecoshop.svaykinve.slnx` в Visual Studio и нажмите F5.
База `EcoShopSimple` и начальные товары создаются автоматически при первом запуске, ничего вводить в консоль не нужно.

## Соответствие ТЗ

| Требование | Где реализовано |
|---|---|
| Классы товаров, категорий и заказов | `Models/`: `Product`, `Category`, `Order`, `OrderItem` (+ `Review`, `CartItem`, базовый `BaseEntity`) |
| Интерфейс каталога | `Components/Pages/Home.razor` (поиск, фильтр по категориям), `ProductDetails.razor` |
| Оформление заказов | `Cart.razor` (корзина), `Checkout.razor` (форма заказа), `Orders.razor` (список заказов) |
| Отзывы и рейтинг | `Review`, форма отзыва в `ProductDetails.razor`, компонент `RatingStars.razor` |
| Blazor | `Components/` — интерактивные компоненты, `EditForm` с валидацией, общий layout |

## Структура

```
Models/       Category, Product, Review, Order, OrderItem, CartItem, BaseEntity
Data/         AppDbContext (таблицы), DbInitializer (создание БД и начальные данные)
Services/     IShopService + ShopService (работа с БД), CartService (корзина в памяти)
Components/
  Layout/     MainLayout, NavMenu
  Pages/      Home, ProductDetails, Cart, Checkout, Orders
  RatingStars.razor
```

## Как всё работает

1. `DbInitializer` при старте создаёт базу и 4 категории с 11 товарами.
2. `ShopService` читает каталог, сохраняет отзывы и заказы.
3. `CartService` хранит корзину в памяти (один экземпляр на пользователя). Меню подписано на его событие `Changed` и обновляет счётчик.
4. Средний рейтинг — свойство `Product.AverageRating`, считается по списку отзывов.
5. При оформлении цена и название товара копируются в `OrderItem`, поэтому заказ не изменится, если товар потом поменяют.

## Что намеренно упрощено

- Нет регистрации и входа: заказ оформляется по имени, телефону и адресу.
- Нет админ-панели: товары добавляются в `DbInitializer.cs`.
- Корзина хранится в памяти, после обновления страницы (F5) она очищается.
- Вместо миграций используется `EnsureCreated`.
