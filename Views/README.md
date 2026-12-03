# Лабораторна робота №2 — Views

ASP.NET Core MVC, C#, Razor, .NET 10. Завдання: [ChNU-Classes/Views](https://github.com/ChNU-Classes/Views).

## Запуск

Встановіть .NET 10 SDK. Відкрийте ViewTask.csproj у Visual Studio з підтримкою .NET 10 і натисніть F5, або виконайте в папці Views:

```sh
dotnet run --project ViewTask.csproj
```

Відкрийте http://localhost:5001.

## Реалізовані завдання

1. Index: змінений заголовок вкладки, посилання на власний GitHub, пункт Sprint Tasks.
2. SprintTasks: навігація до всіх п'яти сторінок.
3. Greetings: змінні, DateTime, розгалуження для привітання, поточний час України.
4. ProductInfo: клас Product (Name, Price), список у Razor-представленні, цикл foreach.
5. SuperMarkets: список та кількість через ViewBag.
6. ShoppingList: словник Dictionary<string, int> із контролера та часткове представлення TimeToBuy.
7. TimeToBuy: ITimeService, SimpleTimeService, реєстрація залежності у Startup.ConfigureServices(), @inject, дата на завтра.
8. ShoppingCart: HTML helpers для текстових полів, списків, радіокнопок та форми; GET і POST; підтвердження замовлення та перевірка даних.

Дані та англомовні підписи відповідають прикладам викладача. Дати доставки — сьогодні, завтра і післязавтра. Замовлення не зберігаються в базі даних.
