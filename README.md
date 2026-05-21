# RealEstate API

Короткое руководство по проекту и запуску локально.

## О проекте
Это Web API для управления недвижимостью (квартиры, продажи, аренда и т.д.).

Ключевые проекты:
- [src/RealEstate.API](src/RealEstate.API/Program.cs#L1-L40) — точка входа, контроллеры и конфигурация.
- [src/RealEstate.Application](src/RealEstate.Application/RealEstate.Application.csproj) — бизнес-слой, DTO и валидация.
- [src/RealEstate.Infrastructure](src/RealEstate.Infrastructure/RealEstate.Infrastructure.csproj) — DbContext, репозитории, Identity, JWT и миграции.

## Требования
- .NET 10 SDK
- PostgreSQL (по умолчанию) или настройте другой провайдер БД
- dotnet-ef (для применения миграций)

## Конфигурация
Основные настройки находятся в src/RealEstate.API/appsettings.json:
- ConnectionStrings: `DefaultConnection` — строка подключения к PostgreSQL.
- Jwt: `Key`, `Issuer`, `Audience`, `DurationInMinutes`.

Пример строки подключения по умолчанию:
```
Host=localhost;Port=5432;Database=lesson1SQL_RealEstate;Username=postgres;Password=4004jj01
```

Если вы не используете PostgreSQL, можно заменить провайдер в src/RealEstate.API/Extensions/InfrastructureServiceExtensions.cs.

## Миграции и сидинг данных
При старте приложение выполняет сидинг Identity и начальных данных (см. src/RealEstate.API/Program.cs).
Однако необходимо применить миграции к базе перед запуском или дать приложению доступ для создания схемы.

Пример команд (в Windows PowerShell, из корня репозитория):

```powershell
dotnet restore
dotnet build

# установить инструмент, если нужно
dotnet tool install --global dotnet-ef

dotnet ef database update --project src\RealEstate.Infrastructure\RealEstate.Infrastructure.csproj --startup-project src\RealEstate.API\RealEstate.API.csproj

cd src\RealEstate.API
dotnet run
```

## Эндпойнты
Контроллеры находятся в src/RealEstate.API/Controllers и покрывают:
- `AuthController` — регистрация/логин, выдача JWT
- `ApartmentController`, `DomApartmentController`, `HavliController` — управление объектами недвижимости
- `SalesController`, `RentalsController` — операции продажи/аренды
- `PriceController` — цены и история
- `AdminController` — админские операции

Swagger доступен в режиме разработки; откройте `https://localhost:{порт}/swagger` после запуска.

## Быстрый тест без PostgreSQL (опция)
Для быстрого локального теста можно переключиться на SQLite:
1. В `src/RealEstate.API/Extensions/InfrastructureServiceExtensions.cs` заменить `UseNpgsql(...)` на `UseSqlite("Data Source=local.db")`.
2. Применить миграции/обновить БД аналогично (или позволить EF создать файл).

## Советы для продакшн
- Замените `Jwt:Key` на секрет из безопасного хранилища.
- Не храните пароли БД в `appsettings.json` в открытом виде, используйте секреты среды или Key Vault.
- Настройте HTTPS и политики CORS.

Если нужно, могу: применить миграции локально, переключить на SQLite для быстрого теста или обновить README с подробным описанием эндпойнтов.
