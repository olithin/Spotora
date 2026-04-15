# Тесты Spotora — кратко и по делу

Эта папка содержит **автотесты** приложения Spotora: сценарии в браузере (UI) и проверки API. Код на **TypeScript** — это JavaScript + **типы** (чтобы редактор подсказывал ошибки до запуска теста).

Общие настройки проекта, переменные окружения и установка описаны в корне: [`../README.md`](../README.md).

---

## 1. Что здесь лежит

| Папка / файл | Назначение |
|--------------|------------|
| `auth/auth.setup.ts` | Один раз логинится в UI и сохраняет сессию в `playwright/.auth/user.json` — чтобы остальные UI-тесты не вводили пароль каждый раз |
| `ui/` | Сценарии в браузере: логин, города, Discover, Stay, избранное и т.д. |
| `api/` | Запросы к бэкенду **без браузера** — только HTTP |

Исходный код **страниц, компонентов, API-клиентов** лежит не здесь, а в `../src/` — тесты их **импортируют** и вызывают.

---

## 2. TypeScript для тестов — минимум, который нужен

### 2.1. Это всё ещё JavaScript

Логика такая же: `async/await`, `if`, массивы, объекты. TypeScript **добавляет подписи типов**, чтобы:

- подсказки в VS Code / Cursor работали лучше;
- опечатки в полях объекта ловились до запуска.

### 2.2. Импорты

```ts
import { test, expect } from '../../../src/fixtures';
import { CitySlugs } from '../../../src/constants/cities';
```

- **`import { A, B } from '...'`** — подключить именованные сущности из файла.  
- Путь `'../../../src/fixtures'` — относительно **текущего** `.spec.ts` файла: подняться на уровни вверх и зайти в `src`.

### 2.3. Типы в объявлениях (по желанию смотреть)

Иногда пишут так:

```ts
const body = await parseJson<ApiEnvelope<CityDto[]>>(response);
```

`<ApiEnvelope<CityDto[]>>` — это **generic**: «здесь `body` имеет форму ответа API с данными-массивом городов». Для запуска тестов можно не углубляться: главное — что дальше используются поля вроде `body.data`, `body.success`.

### 2.4. `async` и тест

Тест почти всегда **асинхронная функция**: внутри ждём страницу, клики, ответ API через `await`.

```ts
test('Пример', async ({ page, loginPage }) => {
  await loginPage.goto();
  await expect(page).toHaveURL(/login/);
});
```

`async ({ page, loginPage })` — **деструктуризация**: Playwright передаёт в тест готовые объекты (`page`, наши фикстуры вроде `loginPage`).

---

## 3. Как устроен один UI-тест (Playwright)

1. **`test.describe('...', () => { ... })`** — группа сценариев (как «папка» в отчёте).  
2. **`test('название', async (...) => { ... })`** — один сценарий.  
3. **`await test.step('Шаг', async () => { ... })`** — подписи шагов в отчёте и в trace.  
4. **`expect(...)`** — проверка: URL, видимость текста, статус ответа.

**Page Object** (`../src/pages/login.page.ts` и др.) — класс с методами вроде `goto()`, `signInWithCredentials()`. В тесте мы вызываем действия; **утверждения (`expect`) оставляем в тесте**, а не прячем внутрь страницы — так проще читать и отлаживать.

Теги в названии (`@smoke`, `@ui`) — обычный текст; по ним можно фильтровать запуск, например только смоук: см. скрипты в `package.json`.

---

## 4. Фикстуры — что это простыми словами

**Фикстура** — то, что Playwright **сам создаёт** перед тестом и **убирает** после.

В проекте расширен стандартный `test` (файл `../src/fixtures/app.fixtures.ts`):

- **`loginPage`, `sidebar`, `discoverPage`, …** — не пишете `new LoginPage(page)` в каждом тесте, а берёте готовый объект в аргументах.  
- **`authorizedApiContext`** — отдельный HTTP-клиент **уже с токеном** для API-тестов, которым нужна авторизация.

Это не «магия»: в списке параметров теста видно, **откуда** всё берётся.

Статические данные (например, slug города **`loutraki`**) не спрятаны в фикстуры — их импортируют из `../src/constants/cities.ts` как **`CitySlugs`**.

---

## 5. Проекты Playwright (зачем несколько «проектов»)

В `playwright.config.ts` задано несколько **projects**:

| Проект | Зачем |
|--------|--------|
| **setup** | Только `auth.setup.ts` — сохранить `storageState` |
| **chromium** | Основные UI-тесты в Chrome с уже сохранённой сессией |
| **firefox-smoke** / **webkit-smoke** | Урезанный набор `@smoke` в других браузерах |
| **api** | Только `tests/api/**` без браузера |

Команда **`npm run test:ui`** запускает UI с учётом `setup` + `chromium` (см. корневой README).

---

## 6. Первый запуск — по шагам

1. Установить зависимости и браузеры (из корня `qa-playwright-ts`):

   ```bash
   npm install
   npx playwright install chromium
   ```

2. Скопировать `.env.example` → `.env`, указать `BASE_URL`, `API_BASE_URL`, `TEST_EMAIL`, `TEST_PASSWORD`.

3. Запустить **API** и **фронт** Spotora (как в основном README репозитория).

4. Запустить тесты, например только UI в Chromium:

   ```bash
   npm run test:chromium
   ```

   Или один файл:

   ```bash
   npx playwright test tests/ui/auth/login.spec.ts --project=chromium
   ```

5. Отчёт HTML после прогона:

   ```bash
   npm run test:report
   ```

---

## 7. Куда смотреть, когда что-то непонятно

| Вопрос | Где смотреть |
|--------|----------------|
| Как открыть страницу / кликнуть по `data-testid` | `../src/pages/*.page.ts`, `../src/components/*.component.ts` |
| Какие есть маршруты UI | `../src/constants/routes.ts` |
| Пути REST API | `../src/constants/apiPaths.ts` |
| Форма JSON ответа API | `../src/types/*.ts` |
| Как собрать тело запроса | `../src/data/*.builder.ts` |
| Как устроены фикстуры и `createApiClients` | `../src/fixtures/app.fixtures.ts` |

---

## 8. Типичные трудности (если вы новичок в TS)

| Симптом | Что проверить |
|---------|----------------|
| Красные подчёркивания в импорте | Путь к файлу: от `tests/.../файл.spec.ts` до `src/` нужно правильное число `../` |
| `Cannot find module` | Запуск из папки `qa-playwright-ts`, установлен ли `npm install` |
| Падает `setup` | `.env`, учётные данные, доступен ли `BASE_URL` |
| Падают API-тесты | Запущен ли API на `API_BASE_URL` |

---

## 9. Полезные команды (повтор)

| Команда | Смысл |
|---------|--------|
| `npm run test:chromium` | UI в Chrome (+ setup) |
| `npm run test:api` | только API |
| `npm run test:smoke` | смоук: setup + chromium + api с тегом `@smoke` |
| `npm run test:headed` | браузер видимый |
| `npm run test:ui-mode` | интерактивный режим Playwright |

---

Если захотите **углубиться в TypeScript** уже вне тестов: официальный [TypeScript Handbook](https://www.typescriptlang.org/docs/handbook/intro.html) — разделы *Everyday Types* и *Modules* достаточно для чтения такого кода.

Вопросы по конкретному файлу в `tests/` — откройте его рядом с соответствующим page object в `../src/pages/` и пройдите сценарий сверху вниз: это самый быстрый способ «въехать» в проект.
