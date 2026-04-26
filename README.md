# Система технического обслуживания медицинского оборудования

Веб-приложение для учета медоборудования, контроля технического обслуживания, управления складом запчастей и аудита действий пользователей.

## Технологический стек

- **Backend:** ASP.NET Core Web API
- **Frontend:** HTML + CSS + Vanilla JavaScript
- **База данных:** SQL Server
- **ORM:** Entity Framework Core
- **Аутентификация:** JWT Bearer
- **Логирование:** Serilog
- **Экспорт PDF:** QuestPDF

## Функциональные возможности

### Авторизация и безопасность API

- JWT-аутентификация (login/register)
- Ролевая модель: `Admin`, `Viewer`
- Policy-based доступ:
  - `CanViewData` — доступ к просмотру данных
  - `CanManageAssets` — изменение активов (equipment/maintenance/spare parts)
  - `CanViewAudit` — аудит и админ-функции
- Централизованная обработка ошибок через middleware
- Централизованные ответы по ошибкам валидации

### Модуль оборудования

- Список оборудования с фильтрацией
- Создание оборудования (Admin)
- Привязка к отделению и поставщику
- Авторасчет статуса (`Active / Warning / Critical`)

### Модуль технического обслуживания (Maintenance)

- Полный список ТО и фильтры
- Отдельные выборки `planned` и `overdue`
- Завершение ТО (Admin)
- Уведомления о ближайших и просроченных ТО
- Календарь обслуживания:
  - режим **месяц**
  - режим **неделя**
  - навигация по периодам

### Фоновые уведомления (Job Scheduler)

- `MaintenanceReminderService` запускается в фоне
- Каждые 2 минуты проверяет ближайшие/просроченные ТО
- Формирует системные reminder-события в `EventLog`

### Модуль запчастей (Spare Parts)

- Склад запчастей
- Создание позиции (Admin)
- Пополнение / списание (Admin)
- Контроль минимального остатка
- Выборка low stock

### Журнал событий (EventLog)

- Аудит действий пользователей и системы
- Фильтрация журнала по действию, сущности, пользователю, датам
- Просмотр журнала (Admin)
- **Экспорт журнала в PDF** (Admin)

### Админ-панель

- Просмотр пользователей
- Изменение ролей `Viewer/Admin` из UI

### UI/UX

- Полная русификация интерфейса
- Светлая/темная тема + анимированный тумблер
- Анимации появления блоков и страниц
- Empty states для таблиц
- Sticky topbar

## Структура репозитория

- `WebAppDiplomchick/` — основной ASP.NET Core проект
- `WebAppDiplomchick.Tests/` — интеграционные тесты
- `WebAppDiplomchick.slnx` — solution

## Требования

- .NET SDK 10+
- SQL Server (LocalDB/Express/Developer/Production)
- Настроенная строка подключения в `WebAppDiplomchick/appsettings.json`

## Запуск проекта

### 1. Восстановить зависимости

```bash
dotnet restore WebAppDiplomchick.slnx
```

### 2. Применить миграции

```bash
dotnet ef database update --project WebAppDiplomchick/WebAppDiplomchick.csproj
```

### 3. Запустить приложение

```bash
dotnet run --project WebAppDiplomchick/WebAppDiplomchick.csproj
```

### 4. Открыть в браузере

- Приложение: `http://localhost:5000` (редирект на `login.html`)
- Swagger: `http://localhost:5000/swagger`

## Демо-доступ

- Логин: `admin`
- Пароль: `admin123`

При старте автоматически выполняется сидирование демо-данных (пользователи, справочники, оборудование, ТО, запчасти).

## Тесты

Интеграционные тесты находятся в `WebAppDiplomchick.Tests`.

Запуск:

```bash
dotnet test WebAppDiplomchick.slnx --filter "FullyQualifiedName~ApiIntegrationTests"
```

Покрытые критичные сценарии:

- успешный вход и получение JWT
- запрет доступа без токена (`401`)
- создание оборудования администратором
- запрет создания оборудования для Viewer (`403`)

## Рекомендации перед деплоем

- вынести `Jwt:Key` в секреты окружения
- использовать HTTPS и reverse proxy
- подключить CI (build + test)
- включить резервное копирование SQL Server
