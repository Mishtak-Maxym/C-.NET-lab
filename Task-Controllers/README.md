# Лабораторна робота — Task-Controllers

Вебзастосунок ASP.NET Core MVC на C# для обчислень із трикутниками. Реалізовано 11 операцій за умовою [ChNU-Classes/Task-Controllers](https://github.com/ChNU-Classes/Task-Controllers).

## Запуск

Потрібен [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).
У терміналі в папці Task-Controllers:

```sh
dotnet restore Triangles.sln
dotnet run --project TriangleSolution/Triangles.csproj
```

Відкрити http://localhost:5000 — доступні всі операції через форми.
У Visual Studio: відкрити Triangles.sln, вибрати Triangles як Startup Project і натиснути F5. Потрібна версія Visual Studio з підтримкою .NET 10.

## HTTP-запити

| Метод | Приклад / результат |
|---|---|
| Info | /triangle/Info?side1=3&side2=4&side3=5 — відсортовані сторони, нормовані сторони, площа 6.00, периметр 12 |
| Area | /triangle/Area?side1=3&side2=4&side3=5 — 6.0000 |
| Perimeter | /triangle/Perimeter?side1=3&side2=4&side3=5 — 12 |
| IsRightAngled | /triangle/IsRightAngled?side1=3&side2=4&side3=5 — true |
| IsEquilateral | /triangle/IsEquilateral?side1=3&side2=3&side3=3 — true |
| IsIsosceles | /triangle/IsIsosceles?side1=5&side2=5&side3=6 — true |
| AreCongruent | /triangle/AreCongruent?tr1.side1=3&tr1.side2=4&tr1.side3=5&tr2.side1=5&tr2.side2=4&tr2.side3=3 — true |
| AreSimilar | /triangle/AreSimilar?tr1.side1=3&tr1.side2=4&tr1.side3=5&tr2.side1=6&tr2.side2=8&tr2.side3=10 — true |
| GreatesByPerimeter | /triangle/GreatesByPerimeter?tr[0].side1=3&tr[0].side2=4&tr[0].side3=5&tr[1].side1=5&tr[1].side2=6&tr[1].side3=7 — трикутник (5, 6, 7) |
| GreatestByArea | /triangle/GreatestByArea?tr[0].side1=3&tr[0].side2=4&tr[0].side3=5&tr[1].side1=5&tr[1].side2=6&tr[1].side3=7 — трикутник (5, 6, 7) |
| PairwiseNonSimilar | /triangle/PairwiseNonSimilar?tr[0].side1=3&tr[0].side2=4&tr[0].side3=5&tr[1].side1=5&tr[1].side2=6&tr[1].side3=7 — (1, 2) |

Некоректний трикутник, наприклад (10, 20, 100), повертає HTML-сторінку помилки з HTTP 400. Для порівняння використовується відносна похибка 0,001%. Площа в Area округлюється до чотирьох знаків, в Info — до двох. Для (10, 20, 25) математично правильна площа 94.9918, попри неточність в прикладі умови.

## Тестування

```sh
dotnet test Triangles.sln
```

Збережено оригінальні тести викладача. Оскільки частина тестів напряму викликає методи для вироджених трикутників, перевірка існування виконується на рівні MVC-запиту перед виконанням дії. Вебзапити з такими даними відхиляються. Назви маршрутів з умови та назви методів у тестах підтримуються одночасно.
