# ТЕХНИЧЕСКОЕ ЗАДАНИЕ
## Real Estate CRM — Продажа, Покупка, Аренда
**Квартиры · Дома (DomApartment) · Дворы (Ҳавлӣ)**

> **Стек:** ASP.NET Core 10 · PostgreSQL 16 · Clean Architecture · Версия 3.0 · 2025

---

## Содержание

1. [Общее описание](#1-общее-описание)
2. [Роли и матрица прав](#2-роли-и-матрица-прав)
3. [Архитектура](#3-архитектура)
4. [Структура Solution](#4-структура-solution)
5. [Модели данных (Entities)](#5-модели-данных-entities)
6. [DTO и ручной маппинг](#6-dto-и-ручной-маппинг)
7. [Аутентификация и авторизация](#7-аутентификация-и-авторизация)
8. [Контроллеры и эндпоинты](#8-контроллеры-и-эндпоинты)
9. [Бизнес-логика: Продажа и Покупка](#9-бизнес-логика-продажа-и-покупка)
10. [Фильтрация и пагинация](#10-фильтрация-и-пагинация)
11. [Кеширование](#11-кеширование)
12. [Middleware](#12-middleware)
13. [Background Services](#13-background-services)
14. [NuGet пакеты](#14-nuget-пакеты)
15. [Пошаговое создание проекта](#15-пошаговое-создание-проекта)
16. [Конфигурация appsettings.json](#16-конфигурация-appsettingsjson)
17. [Нефункциональные требования](#17-нефункциональные-требования)

---

## 1. Общее описание

REST API платформа для управления недвижимостью на базе **ASP.NET Core 10** с **Clean Architecture**.  
Три типа объектов: **Квартиры для аренды**, **Дома (DomApartment)**, **Дворы (Ҳавлӣ)**.  
Операции: продажа, покупка, аренда.

**Ключевые технологии:**

| Компонент | Технология | Версия |
|---|---|---|
| Платформа | ASP.NET Core | **10.0** |
| Язык | C# | **14.0** |
| База данных | PostgreSQL | 16+ |
| ORM | Entity Framework Core | **10.x** |
| Аутентификация | ASP.NET Core Identity + JWT Bearer | — |
| Кеширование | IMemoryCache | встроен |
| Маппинг | **Ручной маппинг (без AutoMapper)** | — |
| Документация | Swashbuckle (Swagger) | 7.x |
| Архитектура | Clean Architecture | 4 слоя |
| Фоновые задачи | BackgroundService | встроен |

> **AutoMapper удалён.** Маппинг между Entity и DTO выполняется вручную через статические методы расширения (`ToDto()`, `ToEntity()`). Это даёт полный контроль над преобразованием данных без магии и скрытых зависимостей.

---

## 2. Роли и матрица прав

### Описание ролей

| Роль | Описание |
|---|---|
| **Admin** | Полный доступ: управление пользователями, объявлениями, сделками |
| **Seller (Продавец)** | Создаёт и редактирует собственные объявления о продаже/аренде |
| **Buyer (Покупатель)** | Просматривает объявления, инициирует покупку и запросы аренды |

### Матрица авторизации

| Операция | Публично | Buyer | Seller | Admin |
|---|:---:|:---:|:---:|:---:|
| Просмотр списков | ✅ | ✅ | ✅ | ✅ |
| Просмотр детали объекта | ✅ | ✅ | ✅ | ✅ |
| Создать объявление | ❌ | ❌ | ✅ | ✅ |
| Редактировать своё объявление | ❌ | ❌ | ✅ | ✅ |
| Удалить своё объявление | ❌ | ❌ | ✅ | ✅ |
| Удалить любое объявление | ❌ | ❌ | ❌ | ✅ |
| Инициировать покупку (создать Sale) | ❌ | ✅ | ❌ | ✅ |
| Завершить / отменить продажу | ❌ | ❌ | ✅ | ✅ |
| Создать аренду | ❌ | ✅ | ❌ | ✅ |
| Завершить аренду | ❌ | ❌ | ✅ | ✅ |
| Admin Dashboard | ❌ | ❌ | ❌ | ✅ |
| Управление пользователями | ❌ | ❌ | ❌ | ✅ |

---

## 3. Архитектура

```
Solution: RealEstate.sln
│
├── src/
│   ├── RealEstate.Domain/          ← Entities, Enums, Interfaces (нет зависимостей)
│   ├── RealEstate.Application/     ← Services, DTOs, Interfaces, ручной маппинг
│   ├── RealEstate.Infrastructure/  ← EF Core, Repositories, JWT, Cache, Background
│   └── RealEstate.API/             ← Controllers, Middleware, Program.cs, Swagger
│
└── tests/
    ├── RealEstate.UnitTests/
    └── RealEstate.IntegrationTests/
```

### Принципы

- **Domain** — ядро, без зависимостей
- **Application** зависит только от Domain
- **Infrastructure** зависит от Application и Domain
- **API** зависит от всех слоёв
- Контроллер вызывает **только интерфейс сервиса** — никогда напрямую репозиторий

---

## 4. Структура Solution

```
src/
│
├── RealEstate.Domain/
│   ├── Entities/
│   │   ├── BaseEntity.cs                  ← Id (Guid), CreatedAt, UpdatedAt
│   │   ├── Property/
│   │   │   ├── Property.cs                ← Абстрактный базовый класс
│   │   │   ├── Havli.cs                   ← Двор / Частный дом (Ҳавлӣ)
│   │   │   ├── DomApartment.cs            ← Квартира в многоэтажном доме
│   │   │   └── Apartment.cs               ← Только аренда
│   │   ├── Sale.cs                        ← Сделка продажи
│   │   ├── Rental.cs                      ← Сделка аренды
│   │   ├── Price.cs                       ← История цен
│   │   └── User/
│   │       └── AppUser.cs                 ← : IdentityUser
│   ├── Enums/
│   │   ├── PropertyType.cs                ← Havli | DomApartment | Apartment
│   │   ├── PropertyStatus.cs              ← Available | Sold | Rented | Inactive
│   │   ├── ListingType.cs                 ← ForSale | ForRent
│   │   ├── SaleStatus.cs                  ← Pending | Completed | Cancelled
│   │   └── UserRole.cs                    ← Admin | Seller | Buyer
│   ├── Interfaces/
│   │   ├── Repositories/
│   │   │   ├── IGenericRepository.cs
│   │   │   ├── IHavliRepository.cs
│   │   │   ├── IDomApartmentRepository.cs
│   │   │   ├── IApartmentRepository.cs
│   │   │   ├── ISaleRepository.cs
│   │   │   └── IRentalRepository.cs
│   │   └── Services/
│   │       ├── IHavliService.cs
│   │       ├── IDomApartmentService.cs
│   │       ├── IApartmentService.cs
│   │       ├── ISaleService.cs
│   │       ├── IRentalService.cs
│   │       ├── IPriceService.cs
│   │       ├── IAuthService.cs
│   │       └── IAdminService.cs
│   └── Common/
│       ├── GenericResponse.cs             ← IsSuccess, Data, Message, Errors, StatusCode
│       └── PagedResult.cs                 ← Items, TotalCount, PageNumber, TotalPages
│
├── RealEstate.Application/
│   ├── DTOs/
│   │   ├── Auth/
│   │   │   ├── RegisterDto.cs
│   │   │   ├── LoginDto.cs
│   │   │   ├── TokenResponseDto.cs
│   │   │   ├── UpdateProfileDto.cs
│   │   │   └── ChangePasswordDto.cs
│   │   ├── Property/
│   │   │   ├── HavliDto.cs
│   │   │   ├── HavliCreateDto.cs
│   │   │   ├── HavliUpdateDto.cs
│   │   │   ├── DomApartmentDto.cs
│   │   │   ├── DomApartmentCreateDto.cs
│   │   │   ├── DomApartmentUpdateDto.cs
│   │   │   ├── ApartmentDto.cs
│   │   │   ├── ApartmentCreateDto.cs
│   │   │   └── ApartmentUpdateDto.cs
│   │   ├── Filter/
│   │   │   ├── HavliFilterDto.cs
│   │   │   ├── DomFilterDto.cs
│   │   │   └── RentalFilterDto.cs
│   │   ├── Sale/
│   │   │   ├── SaleDto.cs
│   │   │   └── SaleCreateDto.cs
│   │   ├── Rental/
│   │   │   ├── RentalDto.cs
│   │   │   └── RentalCreateDto.cs
│   │   ├── Price/
│   │   │   ├── PriceDto.cs
│   │   │   └── PriceCreateDto.cs
│   │   └── Admin/
│   │       ├── AdminDashboardDto.cs
│   │       └── UserManageDto.cs
│   ├── Mappings/                          ← РУЧНОЙ маппинг (без AutoMapper)
│   │   ├── HavliMappings.cs              ← ToDto(), ToEntity() методы расширения
│   │   ├── DomApartmentMappings.cs
│   │   ├── ApartmentMappings.cs
│   │   ├── SaleMappings.cs
│   │   └── RentalMappings.cs
│   ├── Services/
│   │   ├── HavliService.cs
│   │   ├── DomApartmentService.cs
│   │   ├── ApartmentService.cs
│   │   ├── SaleService.cs
│   │   ├── RentalService.cs
│   │   ├── PriceService.cs
│   │   ├── AuthService.cs
│   │   └── AdminService.cs
│   └── Validators/
│       ├── HavliCreateValidator.cs
│       ├── DomApartmentCreateValidator.cs
│       ├── ApartmentCreateValidator.cs
│       ├── SaleCreateValidator.cs
│       └── RentalCreateValidator.cs
│
├── RealEstate.Infrastructure/
│   ├── Data/
│   │   ├── AppDbContext.cs
│   │   ├── Configurations/               ← IEntityTypeConfiguration<T>
│   │   └── Migrations/
│   ├── Repositories/
│   │   ├── GenericRepository.cs
│   │   ├── HavliRepository.cs
│   │   ├── DomApartmentRepository.cs
│   │   ├── ApartmentRepository.cs
│   │   ├── SaleRepository.cs
│   │   └── RentalRepository.cs
│   ├── Identity/
│   │   └── IdentitySeeder.cs
│   ├── JWT/
│   │   ├── JwtSettings.cs
│   │   └── JwtTokenGenerator.cs
│   ├── Cache/
│   │   ├── CacheService.cs
│   │   └── CacheKeys.cs                  ← Статические константы ключей
│   ├── BackgroundServices/
│   │   ├── RentalExpirationService.cs
│   │   └── PropertyStatusUpdaterService.cs
│   └── DependencyInjection/
│       └── InfrastructureServiceExtensions.cs
│
└── RealEstate.API/
    ├── Controllers/
    │   ├── AuthController.cs
    │   ├── HavliController.cs
    │   ├── DomApartmentController.cs
    │   ├── ApartmentController.cs
    │   ├── SalesController.cs
    │   ├── RentalsController.cs
    │   ├── PricesController.cs
    │   └── AdminController.cs
    ├── Middleware/
    │   ├── ExceptionHandlingMiddleware.cs
    │   └── RequestLoggingMiddleware.cs
    ├── Extensions/
    │   ├── SwaggerExtensions.cs
    │   ├── AuthExtensions.cs
    │   └── CorsExtensions.cs
    ├── Program.cs
    ├── appsettings.json
    └── appsettings.Development.json
```

---

## 5. Модели данных (Entities)

### 5.1 BaseEntity

```csharp
public abstract class BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
```

### 5.2 Property — абстрактный базовый класс

| Поле | Тип | Описание |
|---|---|---|
| Title | string | Заголовок объявления |
| Description | string | Описание объекта |
| Address | string | Улица, дом |
| District | string | Район |
| Region | string | Область / вилоят |
| City | string | Город |
| Area | double | Площадь объекта (м²) |
| Rooms | int | Количество комнат |
| HasBathroom | bool | Ванная есть/нет |
| HasToilet | bool | Отдельный санузел |
| ImageUrls | List\<string\> | URL фотографий |
| Price | decimal | Цена продажи (0 для аренды) |
| Status | PropertyStatus | Available / Sold / Rented / Inactive |
| Type | PropertyType | Havli / DomApartment / Apartment |
| ListingType | ListingType | ForSale / ForRent |
| SellerId | string | FK → AppUser |
| Seller | AppUser | Navigation property |

### 5.3 Havli — Двор / Частный дом (Ҳавлӣ)

> Наследует **Property**. Только **ForSale**.

| Поле | Тип | Описание |
|---|---|---|
| LandArea | double | Площадь участка (сотка / м²) |
| HasGarage | bool | Гараж |
| HasPool | bool | Бассейн |
| HasBasement | bool | Подвал |
| FenceType | string | Тип ограждения (кирпич, металл, дерево) |

### 5.4 DomApartment — Квартира в многоэтажном доме

> Наследует **Property**. Может быть **ForSale** или **ForRent**.

| Поле | Тип | Описание |
|---|---|---|
| Floor | int | Этаж квартиры |
| TotalFloors | int | Всего этажей в здании |
| Entrance | string | Подъезд: A, B, C, D |
| HasElevator | bool | Лифт |
| HasBalcony | bool | Балкон / лоджия |

### 5.5 Apartment — Квартира только для аренды

> Наследует **Property**. **ListingType всегда ForRent** — принудительно на уровне сущности.

| Поле | Тип | Описание |
|---|---|---|
| Floor | int | Этаж |
| TotalFloors | int | Всего этажей |
| Entrance | string | Подъезд: A, B, C, D |
| HasElevator | bool | Лифт |
| HasBalcony | bool | Балкон |
| MonthlyRent | decimal | Ежемесячная арендная плата |
| UtilitiesIncluded | bool | Коммунальные включены |
| MinRentalMonths | int | Минимальный срок (месяцев) |

### 5.6 Sale — Сделка продажи

| Поле | Тип | Описание |
|---|---|---|
| PropertyId | Guid | FK → Havli или DomApartment |
| SellerId | string | FK → AppUser (продавец) |
| BuyerId | string | FK → AppUser (покупатель) |
| AgreePrice | decimal | Согласованная цена |
| Status | SaleStatus | Pending / Completed / Cancelled |
| SaleDate | DateTime? | Дата завершения (null = не завершена) |
| Notes | string? | Примечания |

### 5.7 Rental — Сделка аренды

| Поле | Тип | Описание |
|---|---|---|
| PropertyId | Guid | FK → любой тип объекта |
| LandlordId | string | FK → AppUser (арендодатель) |
| TenantId | string | FK → AppUser (арендатор) |
| MonthlyPrice | decimal | Ежемесячная оплата |
| StartDate | DateTime | Начало аренды |
| EndDate | DateTime? | Конец аренды (null = бессрочно) |
| IsActive | bool | Активна ли аренда |
| UtilitiesIncluded | bool | Коммунальные включены |

### 5.8 Price — История цен

| Поле | Тип | Описание |
|---|---|---|
| PropertyId | Guid | FK → объект недвижимости |
| Amount | decimal | Сумма |
| Currency | string | TJS / USD / RUB |
| ListingType | ListingType | Sale / Rent |
| RecordedAt | DateTime | Дата фиксации |

### 5.9 AppUser

```csharp
public class AppUser : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName  { get; set; } = string.Empty;
    public bool   IsActive  { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
```

---

## 6. DTO и ручной маппинг

> **AutoMapper удалён полностью.** Вместо него используются статические методы расширения в папке `Application/Mappings/`.

### 6.1 Пример — HavliMappings.cs

```csharp
// Application/Mappings/HavliMappings.cs
public static class HavliMappings
{
    // Entity → DTO
    public static HavliDto ToDto(this Havli entity) => new()
    {
        Id          = entity.Id,
        Title       = entity.Title,
        Description = entity.Description,
        Address     = entity.Address,
        District    = entity.District,
        Region      = entity.Region,
        City        = entity.City,
        Area        = entity.Area,
        LandArea    = entity.LandArea,
        Rooms       = entity.Rooms,
        Price       = entity.Price,
        HasGarage   = entity.HasGarage,
        HasPool     = entity.HasPool,
        HasBasement = entity.HasBasement,
        FenceType   = entity.FenceType,
        HasBathroom = entity.HasBathroom,
        Status      = entity.Status,
        ListingType = entity.ListingType,
        ImageUrls   = entity.ImageUrls,
        SellerId    = entity.SellerId,
        CreatedAt   = entity.CreatedAt,
        UpdatedAt   = entity.UpdatedAt,
    };

    // CreateDto → Entity
    public static Havli ToEntity(this HavliCreateDto dto, string sellerId) => new()
    {
        Title       = dto.Title,
        Description = dto.Description,
        Address     = dto.Address,
        District    = dto.District,
        Region      = dto.Region,
        City        = dto.City,
        Area        = dto.Area,
        LandArea    = dto.LandArea,
        Rooms       = dto.Rooms,
        Price       = dto.Price,
        HasGarage   = dto.HasGarage,
        HasPool     = dto.HasPool,
        HasBasement = dto.HasBasement,
        FenceType   = dto.FenceType,
        HasBathroom = dto.HasBathroom,
        ImageUrls   = dto.ImageUrls ?? [],
        Status      = PropertyStatus.Available,
        ListingType = ListingType.ForSale,
        Type        = PropertyType.Havli,
        SellerId    = sellerId,
    };

    // UpdateDto → применить к Entity
    public static void ApplyUpdate(this Havli entity, HavliUpdateDto dto)
    {
        entity.Title       = dto.Title;
        entity.Description = dto.Description;
        entity.Price       = dto.Price;
        entity.Area        = dto.Area;
        entity.LandArea    = dto.LandArea;
        entity.HasGarage   = dto.HasGarage;
        entity.HasPool     = dto.HasPool;
        entity.HasBasement = dto.HasBasement;
        entity.FenceType   = dto.FenceType;
        entity.ImageUrls   = dto.ImageUrls ?? entity.ImageUrls;
        entity.UpdatedAt   = DateTime.UtcNow;
    }

    // List<Entity> → List<DTO>
    public static List<HavliDto> ToDtoList(this IEnumerable<Havli> list)
        => list.Select(x => x.ToDto()).ToList();
}
```

### 6.2 Использование в сервисе

```csharp
// Application/Services/HavliService.cs
public async Task<GenericResponse<HavliDto>> GetByIdAsync(Guid id)
{
    var entity = await _repository.GetByIdAsync(id);
    if (entity is null)
        return GenericResponse<HavliDto>.NotFound("Объект не найден");

    return GenericResponse<HavliDto>.Success(entity.ToDto());  // ← ручной маппинг
}

public async Task<GenericResponse<HavliDto>> CreateAsync(HavliCreateDto dto, string sellerId)
{
    var entity = dto.ToEntity(sellerId);  // ← CreateDto → Entity
    await _repository.AddAsync(entity);
    return GenericResponse<HavliDto>.Success(entity.ToDto(), 201);
}
```

### 6.3 Список DTO-файлов

| DTO | Назначение |
|---|---|
| `HavliDto` | Ответ с данными двора |
| `HavliCreateDto` | Создание объявления (от Seller) |
| `HavliUpdateDto` | Обновление объявления |
| `HavliFilterDto` | Параметры фильтрации (query string) |
| `DomApartmentDto` | Ответ с данными квартиры в доме |
| `DomApartmentCreateDto` | Создание квартиры в доме |
| `DomApartmentUpdateDto` | Обновление квартиры |
| `DomFilterDto` | Фильтрация квартир в доме |
| `ApartmentDto` | Ответ с арендной квартирой |
| `ApartmentCreateDto` | Создание (ForRent принудительно) |
| `ApartmentUpdateDto` | Обновление арендной квартиры |
| `RentalFilterDto` | Фильтрация аренды |
| `SaleDto` | Детали сделки продажи |
| `SaleCreateDto` | Инициировать покупку (от Buyer) |
| `RentalDto` | Детали сделки аренды |
| `RentalCreateDto` | Запрос аренды (от Buyer) |
| `PriceDto` | Запись истории цен |
| `PriceCreateDto` | Добавить новую цену |
| `RegisterDto` | Регистрация пользователя |
| `LoginDto` | Вход |
| `TokenResponseDto` | AccessToken + RefreshToken |
| `UpdateProfileDto` | Обновление профиля |
| `ChangePasswordDto` | Смена пароля |
| `AdminDashboardDto` | Статистика для Admin |
| `UserManageDto` | Управление пользователем (Admin) |

---

## 7. Аутентификация и авторизация

### 7.1 ASP.NET Core Identity

```csharp
// Program.cs
builder.Services
    .AddIdentity<AppUser, IdentityRole>(options =>
    {
        options.Password.RequiredLength         = 8;
        options.Password.RequireDigit           = true;
        options.Password.RequireUppercase       = false;
        options.Password.RequireNonAlphanumeric = false;
        options.User.RequireUniqueEmail         = true;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();
```

### 7.2 JWT — JSON Web Token

| Параметр | Значение |
|---|---|
| Алгоритм | HMACSHA256 (HS256) |
| Access Token TTL | 60 минут |
| Refresh Token TTL | 7 дней |
| Заголовок | `Authorization: Bearer {token}` |
| Claims | `sub`, `email`, `role`, `jti`, `firstName` |

### 7.3 Поток аутентификации

```
1. POST /api/auth/register
   → Identity создаёт AppUser, хеширует пароль (bcrypt), назначает роль

2. POST /api/auth/login
   → UserManager.CheckPasswordAsync()
   → JwtTokenGenerator.GenerateTokenAsync()
   → Возвращает: { accessToken, refreshToken, expiresIn }

3. Каждый запрос:
   → Клиент: Authorization: Bearer <accessToken>
   → UseAuthentication() декодирует JWT, заполняет User.Claims
   → UseAuthorization() проверяет [Authorize] и [Authorize(Roles="...")]

4. POST /api/auth/refresh
   → Проверяет RefreshToken в БД
   → Генерирует новый AccessToken

5. POST /api/auth/logout
   → Инвалидирует RefreshToken в БД
```

### 7.4 JwtTokenGenerator

```csharp
// Infrastructure/JWT/JwtTokenGenerator.cs
public interface IJwtTokenGenerator
{
    Task<TokenResponseDto> GenerateTokenAsync(AppUser user);
    string GenerateRefreshToken();
    ClaimsPrincipal? ValidateToken(string token);
}
```

---

## 8. Контроллеры и эндпоинты

### 8.1 AuthController — `/api/auth`

| Метод | Маршрут | Действие | Авторизация |
|---|---|---|---|
| POST | `/register` | Регистрация | Публично |
| POST | `/login` | Вход, получение JWT | Публично |
| POST | `/refresh` | Обновление Access Token | Публично |
| POST | `/logout` | Инвалидация Refresh Token | Авторизован |
| GET | `/me` | Данные текущего пользователя | Авторизован |
| PUT | `/me` | Обновление профиля | Авторизован |
| PUT | `/change-password` | Смена пароля | Авторизован |

### 8.2 HavliController — `/api/havli` (Двор / Ҳавлӣ)

| Метод | Маршрут | Действие | Авторизация |
|---|---|---|---|
| GET | `/` | Список дворов (фильтр + пагинация) | Публично |
| GET | `/{id}` | Детали двора | Публично |
| POST | `/` | Создать объявление | Seller / Admin |
| PUT | `/{id}` | Обновить (только владелец) | Seller / Admin |
| DELETE | `/{id}` | Удалить | Seller (свой) / Admin |
| GET | `/my-listings` | Мои объявления | Seller |

### 8.3 DomApartmentController — `/api/dom`

| Метод | Маршрут | Действие | Авторизация |
|---|---|---|---|
| GET | `/` | Список (фильтр + пагинация) | Публично |
| GET | `/{id}` | Детали квартиры | Публично |
| POST | `/` | Создать (ForSale или ForRent) | Seller / Admin |
| PUT | `/{id}` | Обновить | Seller / Admin |
| DELETE | `/{id}` | Удалить | Seller (свой) / Admin |
| GET | `/my-listings` | Мои объявления | Seller |

### 8.4 ApartmentController — `/api/apartments` (только аренда)

| Метод | Маршрут | Действие | Авторизация |
|---|---|---|---|
| GET | `/` | Список арендных квартир | Публично |
| GET | `/{id}` | Детали | Публично |
| POST | `/` | Создать объявление (ForRent) | Seller / Admin |
| PUT | `/{id}` | Обновить | Seller / Admin |
| DELETE | `/{id}` | Удалить | Seller (свой) / Admin |
| GET | `/my-listings` | Мои объявления | Seller |

### 8.5 SalesController — `/api/sales` (Продажа)

| Метод | Маршрут | Действие | Авторизация |
|---|---|---|---|
| GET | `/` | Все сделки | Admin |
| GET | `/{id}` | Детали сделки | Участник / Admin |
| POST | `/` | Инициировать покупку | **Buyer** / Admin |
| PUT | `/{id}/complete` | Завершить (продать) | **Seller** / Admin |
| PUT | `/{id}/cancel` | Отменить | Seller / Buyer / Admin |
| GET | `/my-purchases` | Мои покупки | Buyer |
| GET | `/my-sales` | Мои продажи | Seller |

### 8.6 RentalsController — `/api/rentals` (Аренда)

| Метод | Маршрут | Действие | Авторизация |
|---|---|---|---|
| GET | `/` | Все аренды | Admin |
| GET | `/{id}` | Детали | Участник / Admin |
| POST | `/` | Запросить аренду | **Buyer** / Admin |
| PUT | `/{id}/end` | Завершить аренду | **Seller** / Admin |
| GET | `/my-tenancies` | Мои аренды (как Tenant) | Buyer |
| GET | `/my-landlord` | Мои сданные объекты | Seller |

### 8.7 PricesController — `/api/prices`

| Метод | Маршрут | Действие | Авторизация |
|---|---|---|---|
| GET | `/{propertyId}` | История цен объекта | Публично |
| POST | `/` | Добавить запись цены | Seller (владелец) / Admin |

### 8.8 AdminController — `/api/admin`

> Весь контроллер: `[Authorize(Roles = "Admin")]`

| Метод | Маршрут | Действие |
|---|---|---|
| GET | `/dashboard` | Статистика: объявления, сделки, пользователи |
| GET | `/properties` | Все объявления всех типов |
| PUT | `/properties/{id}/status` | Принудительно сменить статус |
| DELETE | `/properties/{id}` | Удалить любое объявление |
| GET | `/users` | Все пользователи |
| PUT | `/users/{id}/block` | Заблокировать пользователя |
| DELETE | `/users/{id}` | Удалить пользователя |
| GET | `/sales` | Все сделки продажи |
| GET | `/rentals` | Все сделки аренды |

---

## 9. Бизнес-логика: Продажа и Покупка

### 9.1 Жизненный цикл продажи

```
Seller: POST /api/havli           → объект создан, Status = Available, ListingType = ForSale
   ↓
Buyer:  POST /api/sales           → SaleService проверяет доступность
   ↓                                 создаётся Sale { Status = Pending }
Seller: GET /api/sales/my-sales   → видит заявку
   ↓
Seller: PUT /api/sales/{id}/complete
   ↓       → Sale.Status = Completed
            → Property.Status = Sold
            → кеш инвалидируется

    ИЛИ

   PUT /api/sales/{id}/cancel
       → Sale.Status = Cancelled
       → Property.Status = Available (возврат)
```

### 9.2 Правила SaleService

- Нельзя продать объект с `ListingType = ForRent`
- Нельзя создать две `Pending`-сделки на один объект
- `BuyerId != SellerId` — нельзя купить собственный объект
- `AgreePrice` фиксируется из `Property.Price` на момент создания Sale
- После `Completed` — объект переходит в `Sold`, новые заявки невозможны
- После `Cancelled` — объект возвращается в `Available`

### 9.3 Жизненный цикл аренды

```
Seller: POST /api/apartments      → объект создан, ForRent, Status = Available
   ↓
Buyer:  POST /api/rentals         → RentalService проверяет доступность
   ↓                                 Rental { IsActive = true }
                                     Property.Status = Rented
   ↓
BackgroundService                 → при EndDate < DateTime.Now:
                                     IsActive = false, Status = Available

    ИЛИ

Seller: PUT /api/rentals/{id}/end → досрочное завершение
```

### 9.4 Правила RentalService

- `Apartment` — всегда `ForRent` на уровне сущности, принудительно
- Нельзя арендовать объект со статусом `Sold` или `Rented`
- Нельзя создать две активные аренды одного объекта
- Арендатор не может арендовать собственный объект

---

## 10. Фильтрация и пагинация

Все GET-списки возвращают `PagedResult<T>`.

### 10.1 Фильтр Havli

| Параметр | Тип | Пример |
|---|---|---|
| minPrice / maxPrice | decimal? | `?minPrice=50000` |
| minArea / maxArea | double? | `?minArea=80` (площадь дома) |
| minLandArea / maxLandArea | double? | `?minLandArea=5` (участок) |
| minRooms / maxRooms | int? | `?minRooms=3` |
| hasGarage | bool? | `?hasGarage=true` |
| hasPool | bool? | `?hasPool=false` |
| region / district | string? | `?region=Согд` |
| status | PropertyStatus? | `?status=Available` |
| sortBy | string? | `price_asc \| price_desc \| newest \| oldest` |
| pageNumber / pageSize | int? | `?pageNumber=1&pageSize=10` (макс. 50) |

### 10.2 Фильтр DomApartment

| Параметр | Тип | Пример |
|---|---|---|
| listingType | ListingType? | `?listingType=ForSale` |
| minPrice / maxPrice | decimal? | `?minPrice=20000` |
| minArea / maxArea | double? | `?minArea=40` |
| minRooms / maxRooms | int? | `?minRooms=2` |
| minFloor / maxFloor | int? | `?minFloor=2` |
| entrance | string? | `?entrance=B` |
| hasBalcony / hasElevator | bool? | `?hasBalcony=true` |
| region / district | string? | `?region=Хатлон` |
| sortBy / pageNumber / pageSize | — | — |

### 10.3 Фильтр Apartment (аренда)

| Параметр | Тип | Пример |
|---|---|---|
| minMonthlyRent / maxMonthlyRent | decimal? | `?minMonthlyRent=200` |
| minArea / maxArea | double? | `?minArea=30` |
| minRooms / maxRooms | int? | `?minRooms=1` |
| minFloor / maxFloor | int? | `?minFloor=1` |
| utilitiesIncluded | bool? | `?utilitiesIncluded=true` |
| region / district | string? | `?district=Исфара` |
| sortBy / pageNumber / pageSize | — | — |

---

## 11. Кеширование

Используется `IMemoryCache` (встроен в ASP.NET Core). Стратегия **Cache-Aside**.

| Ключ кеша | Данные | TTL | Инвалидация |
|---|---|---|---|
| `havli:list:{hash}` | Список дворов с фильтром | 10 мин | POST/PUT/DELETE Havli |
| `havli:{id}` | Детали двора | 30 мин | PUT/DELETE этого объекта |
| `dom:list:{hash}` | Список квартир в доме | 10 мин | Изменение DomApartment |
| `dom:{id}` | Детали квартиры | 30 мин | Обновление записи |
| `apt:list:{hash}` | Список арендных квартир | 10 мин | Изменение Apartment |
| `apt:{id}` | Детали арендной квартиры | 30 мин | Обновление |
| `prices:{propertyId}` | История цен | 15 мин | Добавление цены |
| `sales:my:{userId}` | Сделки пользователя | 5 мин | Изменение Sale |
| `rentals:active` | Активные аренды | 5 мин | Создание/завершение |

**Ключи хранятся в статическом классе `CacheKeys`** — исключает опечатки:

```csharp
public static class CacheKeys
{
    public static string HavliById(Guid id)      => $"havli:{id}";
    public static string HavliList(string hash)  => $"havli:list:{hash}";
    public static string DomById(Guid id)        => $"dom:{id}";
    public static string DomList(string hash)    => $"dom:list:{hash}";
    public static string AptById(Guid id)        => $"apt:{id}";
    public static string AptList(string hash)    => $"apt:list:{hash}";
    public static string Prices(Guid propertyId) => $"prices:{propertyId}";
    public static string MySales(string userId)  => $"sales:my:{userId}";
}
```

---

## 12. Middleware

> Порядок регистрации в `Program.cs` критически важен.

| # | Middleware | Назначение |
|---|---|---|
| 1 | `ExceptionHandlingMiddleware` | Перехватывает все исключения → `GenericResponse` с 4xx/5xx |
| 2 | `RequestLoggingMiddleware` | Логирует метод, путь, статус-код, время, UserId |
| 3 | `UseHttpsRedirection()` | Перенаправление на HTTPS |
| 4 | `UseCors()` | CORS-политика |
| 5 | `UseAuthentication()` | Извлекает и валидирует JWT |
| 6 | `UseAuthorization()` | Проверяет `[Authorize]` и роли |
| 7 | `UseSwagger()` | Документация (только Development) |
| 8 | `MapControllers()` | Маршрутизация |

### ExceptionHandlingMiddleware — коды ошибок

| Исключение | HTTP код |
|---|---|
| `NotFoundException` | 404 |
| `ValidationException` | 422 |
| `UnauthorizedException` | 401 |
| `ForbiddenException` | 403 |
| Все остальные | 500 |

---

## 13. Background Services

| Сервис | Назначение | Интервал |
|---|---|---|
| `RentalExpirationService` | Аренды с `EndDate < DateTime.Now` → `IsActive = false`, объект = `Available` | 24 часа |
| `PropertyStatusUpdaterService` | Объявления без активности более 30 дней → `Inactive` | 24 часа |

---

## 14. NuGet пакеты

### RealEstate.Domain
```
Пакеты не нужны — только стандартные типы .NET 10
```

### RealEstate.Application
```
FluentValidation                                   → 11.9.2
FluentValidation.DependencyInjectionExtensions     → 11.9.2
Microsoft.Extensions.Logging.Abstractions          → 10.0.0
```
> **AutoMapper не устанавливается** — маппинг ручной.

### RealEstate.Infrastructure
```
Microsoft.EntityFrameworkCore                      → 10.0.0
Microsoft.EntityFrameworkCore.Tools               → 10.0.0
Npgsql.EntityFrameworkCore.PostgreSQL             → 10.0.0
Microsoft.AspNetCore.Identity.EntityFrameworkCore → 10.0.0
Microsoft.AspNetCore.Authentication.JwtBearer     → 10.0.0
System.IdentityModel.Tokens.Jwt                   → 8.x
Microsoft.Extensions.Caching.Memory              → 10.0.0
Microsoft.Extensions.Configuration.Abstractions   → 10.0.0
```

### RealEstate.API
```
Microsoft.AspNetCore.OpenApi                      → 10.0.0
Swashbuckle.AspNetCore                           → 7.x
Swashbuckle.AspNetCore.Filters                   → 8.x
Microsoft.AspNetCore.Authentication.JwtBearer     → 10.0.0
Serilog.AspNetCore                               → 8.x
Serilog.Sinks.Console                            → 6.x
```

### Установка

```bash
# Application
cd src/RealEstate.Application
dotnet add package FluentValidation --version 11.9.2
dotnet add package FluentValidation.DependencyInjectionExtensions --version 11.9.2
dotnet add package Microsoft.Extensions.Logging.Abstractions --version 10.0.0

# Infrastructure
cd ../RealEstate.Infrastructure
dotnet add package Microsoft.EntityFrameworkCore --version 10.0.0
dotnet add package Microsoft.EntityFrameworkCore.Tools --version 10.0.0
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL --version 10.0.0
dotnet add package Microsoft.AspNetCore.Identity.EntityFrameworkCore --version 10.0.0
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer --version 10.0.0
dotnet add package System.IdentityModel.Tokens.Jwt --version 8.3.0
dotnet add package Microsoft.Extensions.Caching.Memory --version 10.0.0

# API
cd ../RealEstate.API
dotnet add package Swashbuckle.AspNetCore --version 7.2.0
dotnet add package Swashbuckle.AspNetCore.Filters --version 8.0.2
dotnet add package Serilog.AspNetCore --version 8.0.3
dotnet add package Serilog.Sinks.Console --version 6.0.0
```

---

## 15. Пошаговое создание проекта

### Шаг 1 — Solution и проекты

```bash
mkdir RealEstate && cd RealEstate
dotnet new sln -n RealEstate

dotnet new classlib -n RealEstate.Domain         -o src/RealEstate.Domain
dotnet new classlib -n RealEstate.Application    -o src/RealEstate.Application
dotnet new classlib -n RealEstate.Infrastructure -o src/RealEstate.Infrastructure
dotnet new webapi   -n RealEstate.API            -o src/RealEstate.API

dotnet sln add src/RealEstate.Domain
dotnet sln add src/RealEstate.Application
dotnet sln add src/RealEstate.Infrastructure
dotnet sln add src/RealEstate.API
```

### Шаг 2 — Ссылки между проектами

```bash
dotnet add src/RealEstate.Application   reference src/RealEstate.Domain
dotnet add src/RealEstate.Infrastructure reference src/RealEstate.Application
dotnet add src/RealEstate.Infrastructure reference src/RealEstate.Domain
dotnet add src/RealEstate.API            reference src/RealEstate.Application
dotnet add src/RealEstate.API            reference src/RealEstate.Infrastructure
dotnet add src/RealEstate.API            reference src/RealEstate.Domain
```

### Шаг 3 — Domain Layer

1. Создать перечисления: `PropertyType`, `PropertyStatus`, `ListingType`, `SaleStatus`, `UserRole`
2. Создать `BaseEntity`: `Id (Guid)`, `CreatedAt`, `UpdatedAt`
3. Создать абстрактный `Property : BaseEntity` со всеми общими полями
4. Создать `Havli : Property` — поля двора (`LandArea`, `HasGarage`, `HasPool`, `FenceType`...)
5. Создать `DomApartment : Property` — поля квартиры (`Floor`, `Entrance`, `HasElevator`...)
6. Создать `Apartment : Property` — только аренда (`MonthlyRent`, `UtilitiesIncluded`...) + принудительный `ForRent`
7. Создать `Sale`, `Rental`, `Price`
8. Создать `AppUser : IdentityUser`
9. Создать интерфейсы репозиториев (`IGenericRepository<T>` и специфичные)
10. Создать `GenericResponse<T>` и `PagedResult<T>`

### Шаг 4 — Application Layer (DTO + ручной маппинг + сервисы)

1. Установить FluentValidation
2. Создать все DTO-файлы (см. раздел 6.3)
3. Создать папку `Mappings/` с файлами `HavliMappings.cs`, `DomApartmentMappings.cs`, `ApartmentMappings.cs`, `SaleMappings.cs`, `RentalMappings.cs` — **статические методы `ToDto()`, `ToEntity()`, `ApplyUpdate()`**
4. Создать интерфейсы сервисов
5. Создать FluentValidation-валидаторы для всех `CreateDto`
6. Реализовать `AuthService` (Register, Login, Refresh, Logout)
7. Реализовать `HavliService` — CRUD + кеш через `ICacheService`
8. Реализовать `DomApartmentService` аналогично
9. Реализовать `ApartmentService` (только ForRent)
10. Реализовать `SaleService` — Create/Complete/Cancel с проверками
11. Реализовать `RentalService` — Create/End с проверками
12. Реализовать `PriceService`, `AdminService`

### Шаг 5 — Infrastructure Layer

1. Установить все пакеты (EF Core, Npgsql, Identity, JWT, Cache)
2. Создать `AppDbContext : IdentityDbContext<AppUser>` с `DbSet<Havli>`, `DbSet<DomApartment>`, `DbSet<Apartment>`, `DbSet<Sale>`, `DbSet<Rental>`, `DbSet<Price>`
3. Настроить наследование (TPT или TPH) для `Property`
4. Создать `GenericRepository<T>` и специфичные репозитории с `FilterAsync`
5. Создать `JwtTokenGenerator`
6. Создать `CacheService` + `CacheKeys`
7. Создать `IdentitySeeder`
8. Создать `RentalExpirationService`, `PropertyStatusUpdaterService`
9. Зарегистрировать в `InfrastructureServiceExtensions`

### Шаг 6 — Миграции

```bash
cd src/RealEstate.API

dotnet ef migrations add InitialCreate \
  --project ../RealEstate.Infrastructure \
  --startup-project . \
  --output-dir Data/Migrations

dotnet ef database update \
  --project ../RealEstate.Infrastructure \
  --startup-project .
```

### Шаг 7 — API Layer

1. Создать все контроллеры (раздел 8)
2. Создать `ExceptionHandlingMiddleware`, `RequestLoggingMiddleware`

### Шаг 8 — Program.cs (порядок регистрации)

```csharp
// 1. DbContext
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Identity
builder.Services.AddIdentity<AppUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// 3. JWT Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => { /* TokenValidationParameters */ });

// 4. Authorization
builder.Services.AddAuthorization();

// 5. FluentValidation
builder.Services.AddValidatorsFromAssembly(typeof(Application.AssemblyMarker).Assembly);

// 6. Memory Cache
builder.Services.AddMemoryCache();

// 7. Repositories (Scoped)
// 8. Services (Scoped)
// 9. Singleton CacheService
// 10. Background Services
builder.Services.AddHostedService<RentalExpirationService>();
builder.Services.AddHostedService<PropertyStatusUpdaterService>();

// 11. Swagger с JWT Authorize
// 12. CORS
// 13. Serilog

var app = builder.Build();

// Middleware pipeline
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseHttpsRedirection();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();

// Seed roles + Admin
await IdentitySeeder.SeedAsync(app.Services);

app.Run();
```

### Шаг 9 — Проверка

```bash
dotnet run --project src/RealEstate.API

# Swagger UI:
# https://localhost:5001/swagger

# Тест цикла продажи:
# 1. POST /api/auth/register (Seller)
# 2. POST /api/auth/register (Buyer)
# 3. POST /api/auth/login (Seller) → получить токен
# 4. POST /api/havli (создать двор)
# 5. POST /api/auth/login (Buyer) → получить токен
# 6. POST /api/sales (инициировать покупку)
# 7. Seller: PUT /api/sales/{id}/complete
# 8. Проверить: GET /api/havli/{id} → Status = Sold
```

---

## 16. Конфигурация appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=RealEstateDb;Username=postgres;Password=yourpassword"
  },
  "JwtSettings": {
    "SecretKey": "your-very-long-secret-key-minimum-256-bits-here",
    "Issuer": "RealEstateAPI",
    "Audience": "RealEstateClient",
    "ExpiryMinutes": 60,
    "RefreshTokenExpiryDays": 7
  },
  "CacheSettings": {
    "DefaultExpirationMinutes": 10
  },
  "BackgroundService": {
    "PropertyCheckIntervalHours": 24,
    "ListingExpiryDays": 30
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "Microsoft.EntityFrameworkCore.Database.Command": "Warning"
    }
  }
}
```

---

## 17. Нефункциональные требования

| Требование | Описание |
|---|---|
| **Производительность** | GET с кешем — до 100ms; с запросом в БД — до 500ms |
| **Безопасность** | Пароли: bcrypt (Identity). JWT: HS256. Refresh Token хранится в БД. |
| **Авторизация** | Все мутирующие операции требуют JWT. Чужие объявления недоступны для изменения. |
| **Масштабируемость** | Замена PostgreSQL на другую БД — только смена провайдера EF Core |
| **Валидация** | Все DTO проверяются FluentValidation. Ошибки → HTTP 422 |
| **Маппинг** | Ручной маппинг через `ToDto()` / `ToEntity()` — явный, без магии, легко отлаживается |
| **Логирование** | Serilog: Info, Warning, Error, Critical |
| **Документация** | Swagger UI на `/swagger` с кнопкой JWT Authorize |
| **Миграции** | Только через EF Core. Ручные изменения схемы запрещены. |
| **Фоновые задачи** | Аренды и устаревшие объявления обновляются автоматически |

---

*Версия 3.0 · .NET 10 · PostgreSQL 16 · Clean Architecture · Ручной маппинг (без AutoMapper)*
