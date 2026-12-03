# Лабораторна робота №3 — Routing

C#, ASP.NET Core MVC, Razor, .NET 10. Умова: [ChNU-Classes/Routing](https://github.com/ChNU-Classes/Routing).

## Запуск

Встановити .NET 10 SDK, відкрити ProductsWithRouting.csproj у Visual Studio та натиснути F5 або виконати в папці Routing:

```bash
dotnet run --project ProductsWithRouting.csproj
```

Відкрити http://localhost:5002.

## Маршрути та перевірка

| URL | Дія |
|---|---|
| /products, /products/index, /items, /items/index | Список товарів |
| /products/1 | Деталі товару |
| /products/edit/1 | Редагування GET/POST |
| /products/create, /products/new | Створення GET/POST |
| /products/delete/1 | Підтвердження видалення GET, видалення POST |
| /products?filterId=1&filtername=Product2 | Фільтр за ID і назвою |
| /products/999 | Перенаправлення на /products/not-found (HTTP 404) |
| /users/index | GET без доступу — 401 |
| /users/index | POST з параметром id у тілі форми — список користувачів при правильному значенні |

Для перевірки останнього завдання використайте форму Admin на головній сторінці й введіть значення з умови викладача. Параметр не передається через URL. Це навчальна перевірка доступу, а не повноцінна система авторизації.

Дані товарів зберігаються в пам'яті, як у початковому проєкті; після перезапуску відновлюється початковий список. Видалення підтверджується POST-запитом, щоб GET-запит не змінював дані. Початкові приклади користувачів мають демонстраційні адреси example.com.
