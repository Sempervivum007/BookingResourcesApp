Сервіс бронювання ресурсів компанії 


Реалізовано
- ASP.NET Core Web API (.NET 8)
- PostgreSQL + Entity Framework Core
- CRUD для ресурсів
- створення, скасування та перенесення бронювань
- фільтрація бронювань за ресурсом, датою та статусом
- структурована відповідь `409 Conflict` при конфлікті бронювань
- захист від одночасного бронювання одного ресурсу
- інтеграційний concurrency-тест з реальним PostgreSQL через Testcontainers
- Swagger/OpenAPI

Архітектура 
Рішення розділено на проєкти:

BookingResourcesApp  — ASP.NET Core API, Controllers, Exception Handling
Application          — DTO, інтерфейси сервісів, application exceptions
Domain               — доменні сутності та enum
Infrastructure       — EF Core, AppDbContext, migrations, реалізація сервісів
Tests                — інтеграційні та concurrency-тести


Забезпечення атомарності бронювання:
Для конкурентного доступу використовується PostgreSQL
pg_advisory_xact_lock на рівні конкретного ресурсу.
На відміну від lock або SemaphoreSlim, такий підхід не прив'язаний до одного екземпляра API та працює на рівні БД.
Також на рівні PostgreSQL встановлено EXCLUDE USING gist constraint, який забороняє існування двох Confirmed-бронювань одного ресурсу з часовими діапазонами, що перетинаються.
При конфлікті API повертає `409 Conflict` та інформацію про бронювання, з яким виник конфлікт.


ТЕСТ
Реалізовано інтеграційний тест, який паралельно відправляє 50 запитів
на бронювання одного ресурсу на один часовий слот.

Очікуваний результат:

1  - 201 Created
49 - 409 Conflict

Після виконання тест додатково перевіряє БД і підтверджує, що існує рівно одне `Confirmed` бронювання.
Для тесту використовується реальний PostgreSQL, який автоматично створюється через Testcontainers.



Запуск проекту
Для запуску необхідно:

- .NET 8 SDK
- Docker Desktop
- Docker Engine має бути запущений
- dotnet-ef версії 8.x

У корені репозиторію знаходиться файл docker-compose.yml
Він містить конфігурацію PostgreSQL, необхідного для роботи API.

1. Запустити PostgreSQL - з кореня репозиторію виконати у PowerShell:
docker compose up -d

2. Застосувати міграції
dotnet ef database update --project .\Infrastructure --startup-project .\BookingResourcesApp

3. Запустити API
Запустити API у Visual Studio, перевірити через Swagger.

4. Запустити тести
Docker Desktop має бути запущений.

dotnet test .\Tests

Testcontainers самостійно створить окремий PostgreSQL container,
застосує міграції та видалить container після завершення тестів.



Через обмежений час виконання основний фокус був зроблений на backend,
коректності конкурентного бронювання та інтеграційному тестуванні.

Не завершено:

- React frontend;
- Kanban / drag&drop UI;
- waiting queue;
- повну контейнеризацію backend/frontend.

На поточному етапі через Docker Compose запускається PostgreSQL,
API запускається окремо.