# Spotora — Архитектура и паттерны проектирования

## Оглавление

1. [Обзор архитектуры](#1-обзор-архитектуры)
2. [Backend: паттерны проектирования](#2-backend-паттерны-проектирования)
3. [Frontend: паттерны проектирования](#3-frontend-паттерны-проектирования)
4. [Принципы SOLID в проекте](#4-принципы-solid-в-проекте)
5. [Осознанные отказы от паттернов](#5-осознанные-отказы-от-паттернов)
6. [Карта паттернов по файлам](#6-карта-паттернов-по-файлам)

---

## 1. Обзор архитектуры

Spotora построен как **клиент-серверное приложение** с чётким разделением на два слоя:

| Слой | Технологии | Роль |
|------|------------|------|
| **Backend API** | ASP.NET Core 9, EF Core, PostgreSQL, JWT | REST API, бизнес-логика, данные |
| **Frontend SPA** | React 19, TypeScript, Vite, React Router | UI, навигация, вызовы API |

**Архитектурный стиль**: Layered Architecture (слоистая архитектура) без избыточных абстракций.

```
Frontend (React SPA)
    │
    ▼  HTTP / JSON
Backend (ASP.NET Core Web API)
    ├── Controllers        ← HTTP-адаптеры (тонкие)
    ├── Services           ← Бизнес-логика
    ├── DTOs / Mappings    ← Преобразование данных
    ├── Middleware          ← Сквозная функциональность
    └── Data / EF Core     ← Доступ к БД
```

---

## 2. Backend: паттерны проектирования

### 2.1. Dependency Injection (Внедрение зависимостей)

**Категория**: Порождающий паттерн / Архитектурный принцип  
**Проблема**: Жёсткая связанность между классами, невозможность подмены реализаций  
**Решение**: Все зависимости объявлены через интерфейсы и внедряются через конструктор

**Где применяется**:
- `ServiceCollectionExtensions.AddApplicationServices()` — централизованная регистрация
- Каждый контроллер и сервис получает зависимости через конструктор

```
Регистрация (ServiceCollectionExtensions.cs):
  services.AddScoped<IAuthService, AuthService>();
  services.AddScoped<IPlaceService, PlaceService>();
  services.AddScoped<IFavoriteService, FavoriteService>();
  services.AddSingleton<IPasswordHasher, PasswordHasher>();
  services.AddSingleton<IDateTimeProvider, DateTimeProvider>();

Использование (AuthService.cs):
  public AuthService(
      AppDbContext db,
      IJwtTokenService jwtTokenService,
      IPasswordHasher passwordHasher,
      IDateTimeProvider dateTime) { ... }
```

**SOLID**: Dependency Inversion (D), Open/Closed (O)  
**Практическая польза**: Можно подменить `IPasswordHasher` на мок в тестах; можно заменить `IDateTimeProvider` на фиксированное время для детерминированных тестов.

---

### 2.2. Options Pattern (Паттерн опций)

**Категория**: Конфигурационный паттерн (.NET)  
**Проблема**: Разбросанное чтение `IConfiguration` по всему коду  
**Решение**: Конфигурация привязывается к типизированному объекту `JwtSettings` и внедряется через `IOptions<T>`

**Где применяется**:
- `ServiceCollectionExtensions.AddJwtAuthentication()` — `services.Configure<JwtSettings>(jwtSection)`
- `JwtTokenService(IOptions<JwtSettings> jwt, ...)` — потребляет настройки

**SOLID**: Single Responsibility (S), Dependency Inversion (D)  
**Практическая польза**: Сервис токенов не знает о `IConfiguration`; настройки меняются в одном месте (`appsettings.json`).

---

### 2.3. Middleware / Chain of Responsibility (Цепочка обязанностей)

**Категория**: Поведенческий паттерн  
**Проблема**: Дублирование `try/catch` в каждом контроллере  
**Решение**: Единый `ExceptionHandlingMiddleware` в pipeline ASP.NET Core

**Где применяется**:
- `ExceptionHandlingMiddleware.InvokeAsync()` — оборачивает `await _next(context)` в try/catch
- `Program.cs` — `app.UseMiddleware<ExceptionHandlingMiddleware>()`

```
Маппинг исключений → HTTP-статусы:
  UnauthorizedAccessException  → 401
  KeyNotFoundException         → 404
  InvalidOperationException    → 400 / 409
  ArgumentException            → 400
  Все остальные                → 500
```

**SOLID**: Single Responsibility (S), Open/Closed (O)  
**Практическая польза**: Контроллеры не содержат try/catch; новые типы исключений добавляются в один switch.

---

### 2.4. Service Layer (Слой сервисов)

**Категория**: Архитектурный паттерн (Enterprise)  
**Проблема**: Бизнес-логика в контроллерах делает их толстыми и нетестируемыми  
**Решение**: Каждая предметная область имеет интерфейс + реализацию сервиса

**Где применяется**:

| Интерфейс | Реализация | Ответственность |
|-----------|------------|-----------------|
| `IAuthService` | `AuthService` | Регистрация, вход, генерация токенов |
| `IPlaceService` | `PlaceService` | CRUD мест, фильтрация, пагинация |
| `ILocalProductService` | `LocalProductService` | Товары местных продавцов |
| `IFavoriteService` | `FavoriteService` | Избранное пользователя |
| `IReviewService` | `ReviewService` | Создание и получение отзывов |
| `IStayService` | `StayService` | Жильё и бронирование |
| `ILeadService` | `LeadService` | Лиды и контактные запросы |

**SOLID**: Single Responsibility (S), Dependency Inversion (D), Interface Segregation (I)  
**Практическая польза**: Контроллер — тонкий HTTP-адаптер (3–5 строк на метод); логику можно тестировать без HTTP.

---

### 2.5. Thin Controller / Adapter (Тонкий контроллер)

**Категория**: Архитектурный паттерн  
**Проблема**: Контроллер становится "god object" с бизнес-логикой  
**Решение**: Контроллер только принимает HTTP-запрос, делегирует сервису и оборачивает результат

**Где применяется**:
- `PlacesController` — делегирует `IPlaceService`, возвращает `ApiResponse<T>`
- `AuthController` — делегирует `IAuthService`
- `FavoritesController` — делегирует `IFavoriteService`

```csharp
// Типичный метод контроллера — 3 строки логики:
[HttpGet]
public async Task<IActionResult> GetByCitySlug([FromRoute] string citySlug, ...)
{
    var result = await _placeService.GetAllAsync(citySlug, queryParams);
    return Ok(ApiResponse<PagedResult<PlaceDto>>.Ok(result));
}
```

**SOLID**: Single Responsibility (S)

---

### 2.6. DTO + Mapping Extensions (Объекты передачи данных)

**Категория**: Структурный паттерн (Enterprise)  
**Проблема**: Утечка внутренней структуры БД в API; лишние данные в ответах  
**Решение**: Отдельные DTO-классы + extension-методы маппинга

**Где применяется**:
- `DTOs/PlaceDtos.cs` — `PlaceDto`, `PlaceDetailDto`, `PlaceQueryParams`
- `Mappings/MappingExtensions.cs` — `ToDto()`, `ToDetailDto()` как extension-методы

```csharp
// Маппинг через extension-метод:
public static PlaceDto ToDto(this Place place) =>
    new PlaceDto { Id = place.Id, Name = place.Name, ... };

// Использование в сервисе:
var dto = places.Select(p => p.ToDto()).ToList();
```

**SOLID**: Single Responsibility (S), Open/Closed (O)  
**Практическая польза**: API-контракт стабилен при изменении БД-схемы; extension-методы не засоряют entity-классы.

---

### 2.7. Infrastructure Abstraction (Абстракция инфраструктуры)

**Категория**: Dependency Inversion на уровне инфраструктуры  
**Проблема**: Прямая зависимость от BCrypt, системных часов, HttpContext делает код нетестируемым  
**Решение**: Маленькие интерфейсы-обёртки над инфраструктурой

| Интерфейс | Реализация | Что абстрагирует |
|-----------|------------|------------------|
| `IPasswordHasher` | `PasswordHasher` | BCrypt хеширование |
| `IDateTimeProvider` | `DateTimeProvider` | `DateTime.UtcNow` |
| `IJwtTokenService` | `JwtTokenService` | Генерация JWT |
| `ICurrentUserService` | `CurrentUserService` | Чтение claims из `HttpContext` |

**SOLID**: Interface Segregation (I), Dependency Inversion (D)  
**Практическая польза**: В тестах `IDateTimeProvider` возвращает фиксированную дату — тесты детерминированы. `ICurrentUserService` подменяется моком без `HttpContext`.

---

### 2.8. EF Core Fluent Configuration (Конфигурация моделей)

**Категория**: Архитектурный приём EF Core  
**Проблема**: Один огромный `OnModelCreating` с конфигурацией всех таблиц  
**Решение**: `IEntityTypeConfiguration<T>` — по одному классу на entity

**Где применяется**:
- `Configurations/PlaceConfiguration.cs` — маппинг `Place` → таблица
- `AppDbContext.OnModelCreating` — `ApplyConfigurationsFromAssembly(...)`

**SOLID**: Single Responsibility (S), Open/Closed (O)  
**Практическая польза**: Новая таблица = новый файл конфигурации, без изменения `AppDbContext`.

---

### 2.9. Standardized API Response (Стандартизированный ответ)

**Категория**: Архитектурное соглашение  
**Проблема**: Разный формат ответов от разных эндпоинтов усложняет frontend  
**Решение**: Единый `ApiResponse<T>` для всех ответов

```json
{
  "success": true,
  "data": { ... },
  "message": null,
  "errors": []
}
```

**Где применяется**: Все контроллеры возвращают `ApiResponse<T>.Ok(data)` или `ApiResponse<T>.Fail(message)`

**Практическая польза**: Frontend парсит один формат; обработка ошибок единообразна.

---

### 2.10. Seed Data с фабричными хелперами

**Категория**: Вспомогательный фабричный метод  
**Проблема**: Дублирование кода при создании тестовых данных  
**Решение**: Приватные статические методы `NewPlace()`, `NewListing()` в `SeedData`

**Где применяется**: `Data/SeedData.cs`  
**Практическая польза**: DRY при создании десятков сущностей; единообразные значения по умолчанию.

---

### 2.11. FluentValidation Pipeline

**Категория**: Паттерн валидации через pipeline  
**Проблема**: Разбросанная валидация в контроллерах / сервисах  
**Решение**: Автоматическая валидация входных моделей через FluentValidation middleware

**Где применяется**: `Program.cs` — `AddFluentValidationAutoValidation()`, `AddValidatorsFromAssemblyContaining<Program>()`

**SOLID**: Single Responsibility (S), Open/Closed (O)  
**Практическая польза**: Правила валидации объявлены в отдельных классах; контроллеры не содержат if-проверок на входные данные.

---

## 3. Frontend: паттерны проектирования

### 3.1. Provider Pattern (Паттерн провайдера)

**Категория**: Архитектурный паттерн React  
**Проблема**: Prop drilling — прокидывание данных через 5–10 уровней компонентов  
**Решение**: React Context + Provider оборачивает дерево компонентов

**Где применяется**:
- `AuthContext.tsx` — `AuthProvider` хранит токен, email, роль
- `CityContext.tsx` — `CityProvider` хранит список городов, выбранный город
- `App.tsx` — вложенная композиция: `<AuthProvider>` → `<CityProvider>` → `<RouterProvider>`

```tsx
// App.tsx — порядок провайдеров определяет зависимости:
<AuthProvider>
  <CityProvider>
    <RouterProvider router={router} />
  </CityProvider>
</AuthProvider>
```

**Практическая польза**: Любой компонент получает auth/city состояние через `useAuth()` / `useCity()` без цепочки props.

---

### 3.2. Custom Hook + Facade (Пользовательский хук как фасад)

**Категория**: Поведенческий паттерн  
**Проблема**: Прямой `useContext` может вернуть `null` если компонент вне Provider  
**Решение**: Обёрточный хук с защитной проверкой

**Где применяется**:
- `useAuth()` в `AuthContext.tsx` — бросает ошибку при вызове вне `AuthProvider`
- `useCity()` в `CityContext.tsx` — аналогично

```tsx
export function useAuth(): AuthContextValue {
  const ctx = useContext(AuthContext);
  if (!ctx) throw new Error('useAuth must be used within AuthProvider');
  return ctx;
}
```

---

### 3.3. Generic Data Fetching Hook (Обобщённый хук загрузки)

**Категория**: Parameterized Behavior / Dependency Injection через аргумент  
**Проблема**: Дублирование loading/error/data логики на каждой странице  
**Решение**: Единый `useApiData<T>()` принимает `fetcher`-функцию и deps

**Где применяется**: `hooks/useApiData.ts`

```tsx
const { data: places, loading, error, refetch } =
  useApiData(() => placeService.getByCitySlug(citySlug), [citySlug]);
```

**Практическая польза**: Каждая страница использует один хук; логика retry / refetch централизована.

---

### 3.4. Service Layer (Сервисный слой API)

**Категория**: Архитектурный паттерн  
**Проблема**: Компоненты не должны знать о URL, заголовках, формате ответа  
**Решение**: Объекты-сервисы с методами по предметной области

**Где применяется**:

| Сервис | Файл | Операции |
|--------|------|----------|
| `placeService` | `api/placeService.ts` | `getByCitySlug`, `getById` |
| `localProductService` | `api/localProductService.ts` | `getByCitySlug`, `getById` |
| `favoriteService` | `api/favoriteService.ts` | `getAll`, `create`, `remove` |
| `reviewService` | `api/reviewService.ts` | `create` |
| `authService` | `api/authService.ts` | `login`, `register` |

**Практическая польза**: Смена URL или формата ответа — правка в одном файле; компоненты не знают об Axios.

---

### 3.5. Singleton HTTP Client + Interceptors

**Категория**: Singleton (упрощённый) + Chain of Responsibility  
**Проблема**: Повторение заголовков авторизации и обработки 401 в каждом запросе  
**Решение**: Единый экземпляр Axios с interceptors

**Где применяется**: `api/client.ts`

```tsx
// Request interceptor — добавляет JWT:
client.interceptors.request.use((config) => {
  const token = localStorage.getItem('auth_token');
  if (token) config.headers.Authorization = `Bearer ${token}`;
  return config;
});

// Response interceptor — обрабатывает 401:
client.interceptors.response.use(
  (r) => r,
  (err) => {
    if (err.response?.status === 401) localStorage.removeItem('auth_token');
    return Promise.reject(err);
  }
);
```

---

### 3.6. Response Normalization / Adapter (Нормализация ответа)

**Категория**: Структурный паттерн (Adapter)  
**Проблема**: Backend возвращает `PagedResult<T>` (объект с `items`), а компоненты ожидают массив  
**Решение**: Сервисы развёртывают `.data.items` в `.data`

**Где применяется**: `placeService.ts`, `stayService.ts`, `localProductService.ts`

```tsx
getByCitySlug: (slug, params) =>
  client.get(`/api/places/${slug}`, { params })
    .then((r) => ({ ...r.data, data: r.data.data.items }))
```

**Практическая польза**: Компоненты работают с массивами; при изменении API — правка в одном месте.

---

### 3.7. Composition (Композиция компонентов)

**Категория**: Фундаментальный принцип React  
**Проблема**: Наследование компонентов приводит к хрупкому коду  
**Решение**: Маленькие примитивы компонуются в сложные

```
Иерархия композиции:

SoftCard (примитив, принимает children)
  └── PlaceCard (доменный компонент, использует SoftCard)
       ├── RatingBadge
       ├── FavoriteButton
       └── FilterChips

SoftButton (примитив, варианты через props)
  └── Используется в формах, карточках, панелях

MainLayout (layout, использует Outlet)
  ├── Sidebar
  ├── TopBar
  └── <Outlet /> (дочерние роуты)
```

**Практическая польза**: Каждый компонент < 150 строк; легко переиспользовать и тестировать.

---

### 3.8. Design Tokens (Токены дизайна)

**Категория**: Паттерн дизайн-системы  
**Проблема**: Magic numbers в стилях, несогласованный UI  
**Решение**: CSS Custom Properties как единый источник правды

**Где применяется**:
- `styles/tokens.css` — переменные: цвета, тени, отступы, типографика
- `styles/neumorphic.css` — переиспользуемые CSS-классы на базе токенов
- Компоненты `SoftCard`, `SoftButton` — применяют классы

```css
/* tokens.css */
--color-primary: #6C63FF;
--shadow-neu-raised: 6px 6px 14px var(--shadow-dark), -6px -6px 14px var(--shadow-light);
--radius-lg: 20px;

/* neumorphic.css */
.neu-card {
  background: var(--bg-card);
  border-radius: var(--radius-lg);
  box-shadow: var(--shadow-neu-raised);
}
```

**Практическая польза**: Смена темы = изменение переменных в одном файле; все компоненты обновятся.

---

### 3.9. Declarative Routing + Nested Layouts

**Категория**: Архитектурный паттерн навигации  
**Проблема**: Императивная навигация и дублирование layout-обёрток  
**Решение**: React Router `createBrowserRouter` с вложенными роутами

**Где применяется**: `router/index.tsx`

```
/                           → CityRedirect (guard)
/cities/:citySlug           → MainLayout
  /dashboard                → DashboardPage
  /discover                 → DiscoverPage
  /stay                     → StayPage
  /buy-local                → BuyLocalPage
  /places/:placeId          → PlaceDetailPage
  /buy-local/:productId     → LocalProductDetailPage
  /favorites                → FavoritesPage
/login                      → AuthLayout → LoginPage
/register                   → AuthLayout → RegisterPage
```

---

### 3.10. Barrel Exports (Модульная организация)

**Категория**: Module pattern (ES Modules)  
**Проблема**: Длинные пути импорта, нестабильная структура  
**Решение**: `index.ts` файлы реэкспортируют содержимое папки

**Где применяется**: `api/index.ts`, `hooks/index.ts`, `types/index.ts`

```tsx
// Вместо:
import { placeService } from '../api/placeService';
import { favoriteService } from '../api/favoriteService';

// Используем:
import { placeService, favoriteService } from '../api';
```

---

### 3.11. Callback Props / Inversion of Control

**Категория**: Поведенческий паттерн  
**Проблема**: Компонент-карточка не должен знать о бизнес-логике родителя  
**Решение**: Опциональные callback props — родитель определяет поведение

**Где применяется**: `LocalProductCard.tsx` — `onRequestDetails`, `onReservePickup`, `onUnlockContact`

**Практическая польза**: Одна и та же карточка используется в разных контекстах с разным поведением.

---

### 3.12. State UI Components (Компоненты состояния)

**Категория**: Presentational Component pattern  
**Проблема**: Дублирование UI для loading / empty / error на каждой странице  
**Решение**: Три переиспользуемых компонента, управляемых через props

| Компонент | Назначение |
|-----------|------------|
| `LoadingState` | Индикатор загрузки |
| `EmptyState` | Пустой результат с иконкой и текстом |
| `ErrorState` | Ошибка с кнопкой повтора |

**Практическая польза**: Единообразный UX; `data-testid` для автотестов на каждом состоянии.

---

## 4. Принципы SOLID в проекте

### Single Responsibility (S) — Принцип единственной ответственности

| Пример | Как соблюдается |
|--------|-----------------|
| Контроллеры | Только HTTP: приём запроса → делегация → ответ |
| Сервисы | Только бизнес-логика одной предметной области |
| Middleware | Только обработка исключений |
| DTO + Mapping | Только преобразование данных |
| `IEntityTypeConfiguration` | Только конфигурация одной таблицы |
| React-компоненты | Один визуальный блок / одна зона ответственности |

### Open/Closed (O) — Принцип открытости/закрытости

| Пример | Как соблюдается |
|--------|-----------------|
| Middleware pipeline | Добавление middleware без изменения существующих |
| Exception mapping switch | Добавление нового case без изменения логики |
| FluentValidation | Новый валидатор = новый класс, без правки контроллера |
| DI-регистрация | Новый сервис = новая строка в `AddApplicationServices()` |
| CSS токены | Новая тема = новые значения переменных |

### Liskov Substitution (L) — Принцип подстановки Барбары Лисков

| Пример | Как соблюдается |
|--------|-----------------|
| `IPasswordHasher` | `PasswordHasher` (BCrypt) можно заменить на любую реализацию |
| `IDateTimeProvider` | Подмена на фиксированное время в тестах |
| Все сервисные интерфейсы | Реализации соблюдают контракт интерфейса |

### Interface Segregation (I) — Принцип разделения интерфейсов

| Пример | Как соблюдается |
|--------|-----------------|
| `IPasswordHasher` | 2 метода: `Hash`, `Verify` |
| `IDateTimeProvider` | 1 свойство: `UtcNow` |
| `ICurrentUserService` | 2 свойства: `UserId`, `IsAuthenticated` |
| Сервисные интерфейсы | Каждый покрывает одну предметную область |

### Dependency Inversion (D) — Принцип инверсии зависимостей

| Пример | Как соблюдается |
|--------|-----------------|
| Контроллеры → интерфейсы сервисов | Не зависят от реализации |
| Сервисы → `IPasswordHasher`, `IDateTimeProvider` | Не зависят от BCrypt / System.DateTime |
| Frontend: компоненты → сервисы API | Не зависят от Axios напрямую |
| Frontend: `useApiData` → fetcher-функция | Не привязан к конкретному сервису |

---

## 5. Осознанные отказы от паттернов

Не менее важно, какие паттерны мы **не** использовали и почему:

| Паттерн | Почему отказались | Что используем вместо |
|---------|-------------------|-----------------------|
| **Repository** (`IRepository<T>`) | Проект MVP; EF Core `DbContext` уже является Unit of Work + Repository | Сервисы работают с `AppDbContext` напрямую |
| **CQRS** | Нет разницы между read/write моделями на текущем этапе | Единые сервисы для чтения и записи |
| **MediatR / Mediator** | Контроллеры вызывают сервисы напрямую; нет сложной маршрутизации команд | Прямые вызовы `IService` из контроллеров |
| **Redux / MobX** | Два контекста (Auth, City) покрывают глобальное состояние | React Context + `useState` |
| **Abstract Factory** | Нет семейств взаимосвязанных объектов | Простые фабричные хелперы для seed data |
| **Observer (явный)** | React уже реализует реактивность через hooks | `useState`, `useEffect`, Context |
| **Strategy (классический)** | Нет нужды подменять алгоритмы в runtime | Switch/map для простого маппинга enum → label |
| **Component Library** (Material UI и т.д.) | Neumorphic дизайн требует кастомных стилей | Собственные CSS-токены + примитивы |

**Принцип**: Паттерн оправдан, только если решает реальную проблему в текущем коде. Для MVP-стадии простой код предпочтительнее абстрактного.

---

## 6. Карта паттернов по файлам

### Backend

| Файл | Паттерн(ы) |
|------|------------|
| `Program.cs` | Composition Root, Middleware Pipeline |
| `Extensions/ServiceCollectionExtensions.cs` | DI Registration, Options Pattern |
| `Middleware/ExceptionHandlingMiddleware.cs` | Chain of Responsibility, Exception Mapping |
| `Controllers/*Controller.cs` | Thin Controller / Adapter |
| `Interfaces/I*.cs` | Interface Segregation, DI Contracts |
| `Services/AuthService.cs` | Service Layer, Constructor Injection |
| `Services/PlaceService.cs` | Service Layer, Constructor Injection |
| `Services/PasswordHasher.cs` | Infrastructure Abstraction |
| `Services/DateTimeProvider.cs` | Infrastructure Abstraction |
| `Services/CurrentUserService.cs` | Infrastructure Abstraction, Request-Scoped |
| `Services/JwtTokenService.cs` | Options Pattern, Infrastructure Abstraction |
| `DTOs/*.cs` | DTO Pattern |
| `Mappings/MappingExtensions.cs` | Extension Mapper |
| `Configurations/*Configuration.cs` | EF Fluent Configuration (SRP) |
| `Data/AppDbContext.cs` | Unit of Work (EF Core built-in) |
| `Data/SeedData.cs` | Factory Helper Methods |

### Frontend

| Файл | Паттерн(ы) |
|------|------------|
| `App.tsx` | Provider Composition |
| `context/AuthContext.tsx` | Provider Pattern, Custom Hook Facade |
| `context/CityContext.tsx` | Provider Pattern, Custom Hook Facade |
| `hooks/useApiData.ts` | Generic Hook, DI via Function Arg |
| `api/client.ts` | Singleton Client, Interceptors (Chain) |
| `api/*Service.ts` | Service Layer, Response Adapter |
| `api/index.ts`, `types/index.ts` | Barrel Exports |
| `components/SoftCard.tsx` | Composition Primitive |
| `components/PlaceCard.tsx` | Composition (domain component) |
| `components/FavoriteButton.tsx` | Controlled Component, API Integration |
| `components/ReviewForm.tsx` | Controlled Form Component |
| `components/EmptyState.tsx` | Presentational State Component |
| `layouts/MainLayout.tsx` | Nested Layout, Outlet |
| `layouts/Sidebar.tsx` | Data-Driven Navigation |
| `router/index.tsx` | Declarative Routing |
| `router/CityRedirect.tsx` | Redirect Guard |
| `styles/tokens.css` | Design Tokens |
| `styles/neumorphic.css` | CSS Primitives (Design System) |
| `utils/format.ts` | Lookup-Table Mapping |

---

## Итоги

Проект Spotora использует **15+ паттернов проектирования** на backend и **12+ на frontend**, при этом сознательно избегая 8 распространённых паттернов, которые были бы избыточны на MVP-стадии.

**Ключевая философия**: Каждый паттерн решает конкретную проблему в текущем коде. Мы не добавляем абстракции "на будущее" — мы добавляем их когда они нужны.
