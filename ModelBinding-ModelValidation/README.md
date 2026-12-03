# Лабораторна робота №4 — Model Binding and Model Validation

C#, ASP.NET Core MVC, Razor, .NET 10. [Умова викладача](https://github.com/ChNU-Classes/ModelBinding-ModelValidation).

## Запуск

Встановити .NET 10 SDK, відкрити ProductsValidation.csproj у Visual Studio або виконати в цій папці:

```bash
dotnet run --project ProductsValidation.csproj
```

Відкрити http://localhost:5003.

## Перевірка

- /Products/Create — створення товару. Price від 0 до 100000 включно, Name обов'язкове, Description необов'язкове. Якщо опис заданий, він довший за 2 символи, починається з Name і не дорівнює Name. Type — SelectList з чотирма категоріями. Помилки на тій самій сторінці, успішне збереження відкриває Details.
- /Products/Edit/1 — ті самі правила редагування.
- /Products/EditPrices?category=Toy — редагування всіх цін категорії. ID і назва лише для читання. Якщо одна ціна неправильна, жодна не зберігається.
- /Users/Create?id=4&name=Student&email=student%40example.com&role=user — створення користувача. GET і POST прив'язують дані лише з query string через [FromQuery], а поля форми readonly. Save відкриває Details. Для іншого користувача змініть параметри URL (ID має бути унікальним).

Дані демонстраційні, зберігаються у пам'яті і скидаються після перезапуску. Не використовуйте реальні персональні дані в URL.
