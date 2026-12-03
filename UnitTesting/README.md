# Лабораторна робота №6 — Unit Testing / Moq

Practice 5 UnitTests_Mock. [Умова викладача](https://github.com/ChNU-Classes/UnitTesting/tree/master).
C#, ASP.NET Core MVC, EF Core 10, xUnit, Moq, SQLite, .NET 10.

## Запуск вебзастосунку

Встановіть .NET 10 SDK. Відкрийте ShoppingSystem.sln у Visual Studio, виберіть ShoppingSystemWeb як Startup Project та натисніть F5.
Або з папки UnitTesting:

```bash
dotnet run --project ShoppingSystemWeb/ShoppingSystemWeb.csproj
```

Адреса: http://localhost:5005. База products.db створюється автоматично. Сайт підтримує створення, перегляд, редагування, видалення товарів, пошук за назвою/категорією та пагінацію.

## Запуск тестів

```bash
dotnet test ShoppingSystem.sln
```

У Visual Studio: Test → Test Explorer → Run All Tests.

## Що тестується

| Клас тестів | Об'єкт тестування | Метод |
|---|---|---|
| ProductsControllerTests | Усі дії ProductsController, результати View/Redirect/404, відсутність запису при помилках | xUnit + Moq (Strict mock IProductRepository) |
| ProductRepositoryTests | Створення, читання, оновлення, видалення в реальній реляційній БД, пошук, пагінація | xUnit + SQLite in-memory |
| ProductValidationTests | DataAnnotations: обов'язкові поля, довжина назви, ціна 1–1000 | xUnit |
| GreetingControllerTests | Повернення представлення | xUnit |

Moq підміняє IProductRepository: контролер тестується без реальної БД. Setup задає результат залежності, Verify перевіряє виклики, Times.Never гарантує, що невалідні дані не зберігаються. Помилки ModelState встановлюються вручну в модульних тестах, оскільки прямий виклик контролера не запускає MVC-валідацію.

Для CRUD кожен тест створює власну SQLite БД у пам'яті; з'єднання залишається відкритим до завершення тесту. Повторне читання через інший DbContext підтверджує збереження змін. Тести не використовують та не змінюють products.db вебзастосунку.

Використано SQLite замість SQL Server для простого незалежного запуску, структуру товару з умови збережено.
