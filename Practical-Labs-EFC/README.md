# Лабораторна №5 — Entity Framework Core (Practice 4 EFC)

[Умова викладача](https://github.com/ChNU-Classes/Practical-Labs-EFC). C#, ASP.NET Core MVC, EF Core 10, Razor, .NET 10.

## Запуск

Встановіть .NET 10 SDK, відкрийте TaskEFC.csproj у Visual Studio або у папці Practical-Labs-EFC виконайте:

```bash
dotnet run --project TaskEFC.csproj
```

Відкрийте http://localhost:5004. SQLite створює shopping.db автоматично при першому запуску та заповнює демонстраційними даними. Дані зберігаються після перезапуску.

## SQL Server (вимога завдання)

На Windows з установленим SQL Server Express LocalDB виберіть профіль SQL Server LocalDB у Visual Studio або виконайте:

```bash
dotnet run --launch-profile "SQL Server LocalDB"
```

У SQL Server Object Explorer підключіться до (localdb)\MSSQLLocalDB; база TaskEFCShopping буде створена автоматично. Connection strings та вибір провайдера — appsettings.json; AddDbContext — Startup.cs. Для звичайного SQL Server змініть connection string.

## Реалізація

- П'ять таблиць за схемою: Products, Customers, Supermarkets, Orders, OrderDetails. PK/FK, навігаційні властивості, ShoppingContext, SampleData.
- CRUD товарів, клієнтів, супермаркетів, замовлень і рядків замовлення (кількість 0 видаляє рядок; додатна — додає або редагує).
- Сортування Customers за прізвищем та адресою, пошук за підрядком імені/прізвища.
- Пагінація Supermarkets по 3 записи.
- Orders відображає імена клієнтів, магазини, деталі товарів, кількість, ціну та суму. У формі — назви товарів і магазинів, а не числові FK.
- Залежні від замовлень клієнти, магазини та товари не видаляються, доки замовлення існують.
- Загальна сума розраховується за поточними цінами товарів, без автоматичного застосування знижки, оскільки схема не містить історичної ціни, а умова не визначає правила знижок.
- EnsureCreated використано для початкового створення БД. Якщо схема змінюється, потрібні міграції або нова навчальна БД.
