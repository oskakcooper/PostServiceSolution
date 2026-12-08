# PostService — облік поштових відправлень

Навчальний проєкт з дисципліни «Компоненти програмної інженерії» (ПР-36 … ПР-51).
Автор: Скаковський Олександр, група ІТ-42.

Рішення складається з REST API сервісу на ASP.NET Core Minimal API та двох клієнтів:
настільного (Windows Forms) і вебзастосунку.

## Структура рішення

| Проєкт | Призначення | Практичні |
|---|---|---|
| `PostService.CommonTypes` | Перелік `DeliveryType`, правила перевірки `PostingRules` | ПР-40 |
| `PostService.Models` | Модель бізнес-логіки `Posting` | ПР-37, ПР-40 |
| `PostService.DataAccess` | Репозиторій SQLite (ADO.NET): `IPostingRepository`, `PostingRepository` | ПР-41 |
| `PostService.BusinessLogic` | Сервіс бізнес-логіки `IPostingService`, `PostingService`, валідація | ПР-39, ПР-40 |
| `PostService.Dtos` | Дата-контракт: `PostingPostDto`, `PostingPutDto`, `PostingGetDto` | ПР-39 |
| `PostService` | Веб-API: ендпойнти `/postings`, мапер, Swagger, файл запитів `http-requests.rest` | ПР-36 – ПР-39, ПР-51 |
| `PostService.App` | Клієнт Windows Forms: список відправлень і діалог створення/редагування | ПР-42, ПР-47, ПР-48 |
| `PostService.WebApp` | Вебклієнт: головна, «Про програму», список, форма створення/редагування | ПР-49, ПР-50 |

## REST API

| Метод | Шлях | Опис |
|---|---|---|
| GET | `/` | Перевірка: «Це API поштового клієнта» |
| GET | `/postings` | Список відправлень |
| GET | `/postings/{id}` | Відправлення за Id (404, якщо немає) |
| POST | `/postings` | Створення (201; 400 ValidationProblem при помилках) |
| PUT | `/postings/{id}` | Редагування (200; 400; 404) |
| DELETE | `/postings/{id}` | Видалення (204; 404) |

Документація Swagger: http://localhost:5211/swagger

## Запуск

Потрібно: .NET 10 SDK, Node.js (для вебклієнта).

```powershell
# 1. Сервер (http://localhost:5211)
dotnet run --project PostService

# 2. Клієнт Windows Forms
dotnet run --project PostService.App

# 3. Вебклієнт (http://localhost:3000)
cd PostService.WebApp
npm start
```

Дані зберігаються у файлі SQLite `PostingDb.db` у папці, з якої запущено сервер;
таблиця створюється автоматично під час старту.
