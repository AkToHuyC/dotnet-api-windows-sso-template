> Updated template (Application handlers and Clean Architecture). See [architecture](DotnetApiWindowsSsoTemplate/ARCHITECTURE.md) and [verification notes](DotnetApiWindowsSsoTemplate/MIGRATION_NOTES.md).

# dotnet-api-windows-sso-template

Backend-шаблон для внутренних Windows-приложений на `FastEndpoints`, `PostgreSQL` и `Windows SSO`.

Важно: шаблон не cross-platform. Он завязан на `IIS`, `Negotiate`, `SecurityIdentifier` и `LDAP/Active Directory`.

## Архитектура

- **Domain** — доменные модели `Role`, `AppUser`, `UserMap`.
- **Application** — сценарии авторизации, регистрации, управления пользователями и ролями (`*Handler`), интерфейсы persistence/LDAP и SignalR publisher.
- **Infrastructure** — реализации EF Core / PostgreSQL / LDAP, dev-directory decorator, миграции, seeding и проверка PostgreSQL.
- **WebApi** — FastEndpoints, HTTP request/response, validation, Windows SSO, политики, SignalR hub и composition root.

WebApi endpoints не обращаются непосредственно к репозиториям. Все операции изменения пользователей и ролей проходят через Application handlers. Обновление профиля пользователя из LDAP реализовано инфраструктурным сервисом синхронизации через Application port.

Чтобы избежать оставшихся дубликатов классов после перемещения файлов, **распаковывайте архив в чистую директорию**, а не поверх старого проекта.

## Что внутри

- `DotnetApiWindowsSsoTemplate/src/` - Web API
- `DotnetApiWindowsSsoTemplate/tests/` - unit-тесты
- `DotnetApiWindowsSsoTemplate/infra/` - локальный PostgreSQL

Дальше предполагается, что рабочая директория: `DotnetApiWindowsSsoTemplate/`.

## Что уже есть

- Windows SSO через `Negotiate`
- `DevAuth` и `DevDirectory` для локальной разработки
- PostgreSQL + EF Core migrations
- пользователи, роли и LDAP lookup
- `GET /auth/me`, `GET /users`, `GET /users/lookup`, `GET /roles`
- `GET /docs`, `GET /openapi/v1.json`
- `GET /health/live`, `GET /health/ready`

## Быстрый старт

1. Поднимите PostgreSQL:

```bash
docker compose --env-file infra/.env -f infra/docker-compose.yaml up -d
```

2. Проверьте, что строка подключения в `src/DotnetApiWindowsSsoTemplate.WebApi/appsettings.Development.json` совпадает с `infra/.env`.
3. Заполните `LdapDirectory:SearchBaseDns` в `src/DotnetApiWindowsSsoTemplate.WebApi/appsettings.json`.
4. Для локальной разработки оставьте включёнными `DevAuth` и `DevDirectory` в `appsettings.Development.json`.
5. Запустите API:

```bash
dotnet run --project src/DotnetApiWindowsSsoTemplate.WebApi/DotnetApiWindowsSsoTemplate.WebApi.csproj
```

## Миграции

API стартует без автоматического применения миграций. Применяйте их отдельным запуском:

```bash
dotnet run --project src/DotnetApiWindowsSsoTemplate.WebApi/DotnetApiWindowsSsoTemplate.WebApi.csproj -- --migrate
```

После `publish`:

```powershell
dotnet DotnetApiWindowsSsoTemplate.WebApi.dll --migrate
```

Под IIS обычный runtime должен запускаться без `--migrate`.

## Где что настраивать

- `infra/.env` - локальный PostgreSQL
- `appsettings.json` - общие безопасные значения по умолчанию
- `appsettings.Development.json` - локальная разработка API
- `APP_...` env vars - production/deployment overrides

Перед production замените dev-настройки и заполните реальный LDAP-конфиг.
