# Spotora — Бизнес-документация для отдела тестирования

**Проект:** Spotora (внутреннее имя репозитория: LocalSpot/LocalFlow)
**Версия:** MVP 1.0
**Дата:** 15.04.2026
**Назначение:** Документ описывает функциональные требования, бизнес-правила и пользовательские сценарии платформы Spotora для составления тест-кейсов.

---

## 1. Общее описание продукта

Spotora — мультигородская платформа для туристов в Греции. Позволяет:
- Находить места (рестораны, пляжи, достопримечательности)
- Находить жильё (отели, апартаменты)
- Покупать местные товары (оливковое масло, мёд, ремесленные изделия)
- Взаимодействовать с продавцами через контролируемые действия платформы

**Ключевое архитектурное правило:** Все данные привязаны к городу. Города загружаются динамически из базы данных. Логика не привязана к конкретному городу.

---

## 2. Роли пользователей

| Роль | Описание | Возможности |
|------|----------|-------------|
| **Гость (неавторизованный)** | Не вошёл в систему | Просмотр городов, мест, жилья, товаров. Не может добавлять в избранное, оставлять отзывы. |
| **Visitor** | Зарегистрированный пользователь | Всё что может гость + избранное, отзывы, запросы деталей, бронирование, разблокировка контактов |
| **BusinessOwner** | Владелец бизнеса | Зарезервировано на будущее |
| **Admin** | Администратор | Полный доступ |

---

## 3. Тестовые данные (Seed Data)

### 3.1 Пользователи

| Email | Пароль | Роль |
|-------|--------|------|
| `admin@localflow.dev` | `Admin123!` | Admin |

### 3.2 Города

| Город | Slug | Страна | Активен |
|-------|------|--------|---------|
| Loutraki | `loutraki` | Greece | Да |
| Kavala | `kavala` | Greece | Да |

### 3.3 Категории мест

Food & Dining, Beaches, Spa & Wellness, Sightseeing, Nightlife

### 3.4 Категории товаров

Olive Oil, Honey, Bakery, Wine & Spirits, Handmade Crafts, Fresh Seafood

### 3.5 Места

- **Loutraki:** 6 мест (Thermal Spa, Casino Loutraki, Poseidon Resort, Vouliagmeni Lake, Sunset Beach Bar, Pefkaki Beach)
- **Kavala:** 4 места (Imaret, Panagia Old Town, Psarotaverna tou Nikola, Rapida Beach)

### 3.6 Жильё (StayInfo)

- Poseidon Resort Hotel (Loutraki, Hotel, €80–€200)
- Sunrise Apartments (Loutraki, Apartment)
- Imaret (Kavala, Hotel, €200–€500)

### 3.7 Локальные товары

- **Loutraki:** 5 товаров (разные типы продавцов и монетизации)
- **Kavala:** 3 товара

### 3.8 Планы продавцов

| План | Verified Badge | Featured | Max Photos |
|------|---------------|----------|------------|
| Free | Нет | Нет | 3 |
| Pro | Да | Да | 10 |
| Premium | Да | Да | 25 |

### 3.9 Прочее

- 1 партнёрское предложение (Casino Loutraki VIP Package)
- 2 промоакции (Thermal Spa — спонсированная, Poseidon — early bird)
- Часы работы для Thermal Spa (Пн–Сб 8:00–20:00, Вс 9:00–14:00)

---

## 4. Функциональные модули

### 4.1 Аутентификация

#### BR-AUTH-01: Регистрация
- **Вход:** email, password
- **Валидация:** email обязателен + формат email; password обязателен + минимум 6 символов
- **Результат:** создаётся пользователь с ролью Visitor, возвращается JWT-токен
- **Ошибка:** если email уже существует → HTTP 409

#### BR-AUTH-02: Вход
- **Вход:** email, password
- **Валидация:** email и password обязательны
- **Результат:** возвращается JWT-токен
- **Ошибка:** неверные данные → HTTP 401

#### BR-AUTH-03: Хранение токена
- JWT-токен сохраняется в `localStorage` (`auth_token`, `auth_email`, `auth_role`)
- При получении HTTP 401 от любого запроса — токен удаляется из `localStorage`
- Logout очищает все три ключа

#### BR-AUTH-04: Frontend — форма регистрации
- Поле «Confirm Password» — клиентская проверка совпадения паролей
- После успешной регистрации — редирект на `/` (→ дэшборд города)

---

### 4.2 Города

#### BR-CITY-01: Список городов
- **Эндпоинт:** `GET /api/cities`
- Возвращаются только активные города (`IsActive = true`)
- Формат: массив `CityDto`

#### BR-CITY-02: Детали города
- **Эндпоинт:** `GET /api/cities/{slug}`
- Возвращается город с активными местами и товарами
- Если город не найден → HTTP 404

#### BR-CITY-03: Выбор города (Frontend)
- При первом входе загружаются все города
- Если в `localStorage` есть сохранённый `selected_city_slug` — выбирается он
- Если нет — выбирается первый город из списка
- Переключение города сохраняет slug в `localStorage`
- `/` всегда редиректит на `/cities/{selectedCitySlug}`

#### BR-CITY-04: Изоляция контента по городу
- Все списки (места, жильё, товары) фильтруются по выбранному городу
- Контент одного города не должен появляться в другом

---

### 4.3 Места (Discover)

#### BR-PLACE-01: Список мест
- **Эндпоинт:** `GET /api/places?citySlug={slug}`
- Возвращаются только активные места
- Формат: `PagedResult<PlaceDto>` (поля: `items`, `totalCount`, `page`, `pageSize`, `hasMore`)
- Сортировка: featured первые, затем по имени

#### BR-PLACE-02: Детали места
- **Эндпоинт:** `GET /api/places/{id}`
- Включает: категории, часы работы, активные промоакции, отзывы, информацию о проживании
- Если место не найдено или неактивно → HTTP 404

#### BR-PLACE-03: Фильтрация (Frontend)
- **По категории:** динамические чипы из данных (Food & Dining, Beaches, и т.д.)
- **По цене:** Budget, Moderate, Expensive, Luxury
- **По рейтингу:** 3+, 4+, 4.5+
- **Поиск:** по имени места (клиентская фильтрация, регистронезависимая)
- Фильтры комбинируются (AND-логика)
- Пустой результат → состояние «No places found»

#### BR-PLACE-04: Промоакции
- Промоакции имеют `startDate` и `endDate`
- Просроченные промоакции не должны отображаться как активные
- Спонсированные промоакции помечаются бейджем «Sponsored»

---

### 4.4 Жильё (Stay)

#### BR-STAY-01: Список жилья
- **Эндпоинт:** `GET /api/stays?citySlug={slug}`
- Возвращается только жильё с активным местом
- Формат: `PagedResult<StayDto>`
- Сортировка: по `PriceFrom` по возрастанию

#### BR-STAY-02: Карточка жилья
- Отображает: название места, тип (Hotel/Apartment/Villa/Hostel/Guesthouse), ценовой диапазон, рейтинг, адрес
- Кнопка «Book Now» — открывает `bookingUrl` в новой вкладке (показывается только если URL есть)
- Кнопка «Check Availability» — показывается если `hasAvailabilityInfo = true`

---

### 4.5 Локальные товары (Buy Local)

#### BR-LP-01: Список товаров
- **Эндпоинт:** `GET /api/local-products?citySlug={slug}`
- Возвращаются только активные товары
- Формат: `PagedResult<LocalProductDto>`
- Сортировка: verified первые, затем по дате создания (новые первые)

#### BR-LP-02: Типы продавцов
- **VerifiedBusiness** — отображается зелёный бейдж «✓ Verified», левая зелёная полоса на карточке
- **LocalSeller** — серый бейдж «● Local»
- **CommunityRecommendation** — фиолетовый бейдж «♦ Community»

#### BR-LP-03: Видимость локации
- **Exact** — `isLocationExact = true`, точные координаты
- **Approximate** — `isLocationExact = false`, показывается текст «(approximate)»
- **Hidden** — координаты не передаются

#### BR-LP-04: Видимость контактов
- `isContactAvailable = true` — контактная информация доступна сразу
- `isContactAvailable = false` — отображается кнопка «Unlock Contact»
- `requiresLeadRequest = true` — отображается кнопка «Request Details» (только в детальном просмотре)

#### BR-LP-05: Фильтрация (Frontend)
- **Поиск:** по названию товара (клиентская фильтрация)
- **По типу продавца:** Verified / Local Seller / Community

#### BR-LP-06: Детали товара
- **Эндпоинт:** `GET /api/local-products/{id}`
- Показывает: фото-галерею, описание, категорию, цену, область, контакты (если доступны), доступность
- Навигация: клик по карточке товара в списке → страница деталей

---

### 4.6 Действия по лидам (Lead Flow)

#### BR-LEAD-01: Запрос деталей
- **Эндпоинт:** `POST /api/leads`
- **Тело:** `localProductListingId` (обязательно), `contactMethod` (обязательно, макс 100), `notes` (макс 1000)
- Листинг должен существовать и быть активным, иначе → HTTP 404
- Создаётся запись с `status = New`
- **Frontend:** если пользователь не авторизован — показывается `alert` с просьбой войти

#### BR-LEAD-02: Разблокировка контактов
- **Эндпоинт:** `POST /api/contact-reveals`
- **Тело:** `localProductListingId` (обязательно), `revealType` (обязательно, макс 50)
- Листинг должен существовать и быть активным → HTTP 404
- Создаётся запись с `status = Revealed`
- **Frontend:** аналогично — `alert` если не авторизован

#### BR-LEAD-03: Бронирование самовывоза
- **Эндпоинт:** `POST /api/reservation-requests`
- **Тело:** `localProductListingId` (обязательно), `requestedQuantity` (> 0), `requestedDate`, `notes` (макс 1000)
- Листинг должен существовать и быть активным → HTTP 404
- Создаётся запись с `status = Pending`

---

### 4.7 Избранное

#### BR-FAV-01: Добавление в избранное
- **Эндпоинт:** `POST /api/favorites`
- **Требует авторизацию** (JWT)
- **Тело:** `placeId` (обязательно, не пустой GUID)
- Место должно существовать → HTTP 404
- Дубликат (тот же пользователь + место) → HTTP 409

#### BR-FAV-02: Просмотр избранного
- **Эндпоинт:** `GET /api/me/favorites`
- **Требует авторизацию**
- Возвращает список `FavoriteDto` с вложенным `PlaceDto`

#### BR-FAV-03: Frontend
- Кнопка ♡ на карточке места — только для авторизованных пользователей
- После нажатия — меняется на ♥ (без возможности удаления в текущей версии)
- Страница `/favorites` — если не авторизован, показывается пустое состояние «Sign in to see your favorites»

---

### 4.8 Отзывы

#### BR-REV-01: Создание отзыва
- **Эндпоинт:** `POST /api/reviews`
- **Требует авторизацию**
- **Тело:** `placeId` (обязательно), `rating` (1–5), `comment` (макс 2000)
- Место должно существовать → HTTP 404
- Один отзыв на пользователя на место → HTTP 409
- После создания — пересчитывается `AverageRating` места (среднее всех отзывов, 2 знака)

#### BR-REV-02: Frontend — форма отзыва
- 5 звёзд с hover-эффектом
- Текстовое поле для комментария
- Валидация: обязательный рейтинг, обязательный комментарий
- После успешной отправки — форма заменяется сообщением «✓ Thank you for your review!»
- Показывается только авторизованным пользователям на странице деталей места

---

### 4.9 Партнёрские предложения

#### BR-AFF-01: Список предложений
- **Эндпоинт:** `GET /api/affiliate-offers?citySlug={slug}`
- Только активные предложения
- Формат: `PagedResult<AffiliateOfferDto>`
- *Примечание: в текущем UI не отображаются (сервис создан, страница не реализована)*

---

### 4.10 Отслеживание кликов

#### BR-TRACK-01: Запись клика
- **Эндпоинт:** `POST /api/outbound-clicks`
- **Тело:** `cityId` (обязательно), `clickType` (обязательно, макс 50), `targetUrl` (обязательно, макс 500)
- `clickType` должен парситься в enum `ClickType` → иначе HTTP 400
- Допустимые значения: `AffiliateLink`, `BookingLink`, `PhoneReveal`, `WhatsAppClick`, `ExternalLink`
- *Примечание: в текущем UI не интегрировано*

---

### 4.11 Сообщество

#### BR-COMM-01: Предложение нового листинга
- **Эндпоинт:** `POST /api/listing-suggestions`
- **Тело:** `cityId` (обязательно), `sellerName` (обязательно, макс 200), `productType` (макс 100), `contactInfo` (макс 200), `notes` (макс 1000)
- Город должен существовать и быть активным → HTTP 404
- Создаётся с `status = New`

#### BR-COMM-02: Жалоба на листинг
- **Эндпоинт:** `POST /api/listing-reports`
- **Тело:** `localProductListingId` (обязательно), `reason` (обязательно, макс 1000)
- Листинг должен существовать → HTTP 404

---

## 5. Навигация и UI

### 5.1 Макет

| Экран | Структура |
|-------|-----------|
| Desktop | Боковая панель (sidebar) слева + основной контент справа с верхней панелью |
| Mobile (≤768px) | Sidebar скрыт, открывается по кнопке ☰, закрывается при клике на overlay или смене маршрута |

### 5.2 Навигация (Sidebar)

| Пункт | Маршрут | test-id |
|-------|---------|---------|
| Dashboard | `/cities/{slug}` | `nav-dashboard` |
| Discover | `/cities/{slug}/discover` | `nav-discover` |
| Stay | `/cities/{slug}/stay` | `nav-stay` |
| Buy Local | `/cities/{slug}/buy-local` | `nav-buy-local` |
| Business | `/business` | `nav-business` |
| Favorites | `/favorites` | `nav-favorites` (только авторизованным) |
| Sign In / Logout | `/login` или действие logout | `nav-login` |

### 5.3 Верхняя панель (TopBar)

- Переключатель городов (`city-switcher`)
- Поле поиска (`search-input`)
- Метка текущего города с флагом 📍

### 5.4 Переключатель городов

- Выпадающий список всех активных городов
- При смене — обновляет `selectedCity`, сохраняет в `localStorage`
- Контент страницы обновляется для нового города

---

## 6. Состояния UI

### 6.1 Загрузка (Loading)
- Спиннер + текст «Loading...»
- `data-testid="loading-state"`

### 6.2 Пустое состояние (Empty)
- Иконка + заголовок + описание
- `data-testid="empty-state"`
- Варианты: «No places found», «No stays found», «No local products found», «No favorites yet»

### 6.3 Ошибка (Error)
- Сообщение об ошибке + кнопка «Try Again»
- `data-testid="error-state"`

---

## 7. Валидация (Backend)

| Эндпоинт | Поле | Правило |
|----------|------|---------|
| Register | email | Обязательно, формат email |
| Register | password | Обязательно, минимум 6 символов |
| Login | email, password | Обязательны |
| Create Favorite | placeId | Не пустой GUID |
| Create Review | placeId | Не пустой GUID |
| Create Review | rating | 1–5 |
| Create Review | comment | Максимум 2000 символов |
| Create Lead | localProductListingId | Не пустой GUID |
| Create Lead | contactMethod | Обязательно, макс 100 |
| Create Lead | notes | Макс 1000 |
| Contact Reveal | localProductListingId | Не пустой GUID |
| Contact Reveal | revealType | Обязательно, макс 50 |
| Reservation | localProductListingId | Не пустой GUID |
| Reservation | requestedQuantity | > 0 |
| Reservation | notes | Макс 1000 |
| Outbound Click | cityId | Не пустой GUID |
| Outbound Click | clickType | Обязательно, макс 50, валидный enum |
| Outbound Click | targetUrl | Обязательно, макс 500 |
| Listing Suggestion | cityId | Не пустой GUID |
| Listing Suggestion | sellerName | Обязательно, макс 200 |
| Listing Report | localProductListingId | Не пустой GUID |
| Listing Report | reason | Обязательно, макс 1000 |

---

## 8. Коды ответов (HTTP)

| Код | Когда |
|-----|-------|
| 200 | Успешный GET / POST (auth) |
| 201 | Успешное создание ресурса (favorite, review, lead, etc.) |
| 400 | Ошибка валидации / невалидный enum |
| 401 | Неверные учётные данные / отсутствует или невалидный JWT |
| 404 | Ресурс не найден / неактивен |
| 409 | Конфликт (дубликат email, дубликат избранного, повторный отзыв) |
| 500 | Необработанная серверная ошибка |

Все ответы используют единый формат:
```json
{
  "success": true|false,
  "data": <payload>,
  "message": "описание ошибки или null",
  "errors": ["детали"] | null
}
```

---

## 9. Перечисления (Enums)

| Enum | Значения |
|------|----------|
| UserRole | Visitor, BusinessOwner, Admin |
| StayType | Hotel, Apartment, Villa, Hostel, Guesthouse |
| PriceLevel | Budget, Moderate, Premium, Luxury |
| SellerType | VerifiedBusiness, LocalSeller, CommunityRecommendation |
| MonetizationType | None, Affiliate, LeadGen, Sponsored, Subscription |
| PublicLocationLevel | Hidden, Approximate, Exact |
| LeadStatus | New, Contacted, Closed, Expired |
| ContactRevealStatus | Pending, Revealed, Denied |
| ReservationStatus | Pending, Confirmed, Rejected, Cancelled |
| ClickType | AffiliateLink, BookingLink, PhoneReveal, WhatsAppClick, ExternalLink |
| LinkType | Booking, Affiliate, Social, Website |
| SuggestionStatus | New, Reviewed, Approved, Rejected |

---

## 10. Data-testid справочник

| Элемент | data-testid |
|---------|-------------|
| Sidebar | `sidebar` |
| City switcher | `city-switcher` |
| Search input | `search-input` |
| Nav: Dashboard | `nav-dashboard` |
| Nav: Discover | `nav-discover` |
| Nav: Stay | `nav-stay` |
| Nav: Buy Local | `nav-buy-local` |
| Nav: Business | `nav-business` |
| Nav: Favorites | `nav-favorites` |
| Nav: Sign In | `nav-login` |
| Hero: Explore button | `hero-explore-button` |
| Hero: Buy Local button | `hero-buy-local-button` |
| Login: email | `login-email-input` |
| Login: password | `login-password-input` |
| Login: submit | `login-submit-button` |
| Register: email | `register-email-input` |
| Register: password | `register-password-input` |
| Register: confirm | `register-confirm-password-input` |
| Register: submit | `register-submit-button` |
| Place card | `place-card-{id}` |
| Stay card | `stay-card-{id}` |
| Local product card | `local-product-card-{id}` |
| Favorite button | `favorite-btn-{placeId}` |
| Review form | `review-form` |
| Review star N | `review-star-{1..5}` |
| Review comment | `review-comment-input` |
| Review submit | `review-submit-button` |
| Review success | `review-success` |
| Filter: category | `filter-category-{value}` |
| Filter: price | `filter-price-{Budget\|Moderate\|Expensive\|Luxury}` |
| Filter: rating | `filter-rating-{3\|4\|4.5}` |
| Loading state | `loading-state` |
| Empty state | `empty-state` |
| Error state | `error-state` |

---

## 11. Известные ограничения MVP

| # | Ограничение |
|---|------------|
| 1 | Удаление из избранного не реализовано (только добавление) |
| 2 | Партнёрские предложения не отображаются в UI |
| 3 | Отслеживание кликов не интегрировано в UI |
| 4 | Предложения и жалобы сообщества не имеют UI |
| 5 | Страница Business — статический маркетинг, без API |
| 6 | Карта не реализована |
| 7 | Фильтр «Открыто сейчас» не реализован |
| 8 | Нет пагинации в UI (загружается первая страница) |
| 9 | Нет админ-панели |
| 10 | Нет загрузки фото |

---

## 12. URL для тестирования

| Сервис | URL |
|--------|-----|
| Frontend | http://localhost:5173 |
| Backend API | http://localhost:5000 |
| Swagger | http://localhost:5000/swagger |
