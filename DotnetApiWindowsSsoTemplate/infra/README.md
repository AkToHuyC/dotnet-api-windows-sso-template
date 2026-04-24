# infra

Локальный PostgreSQL поднимается из этой папки.

## Файлы

- `.env` - логин, пароль, имя базы и внешний порт
- `docker-compose.yaml` - контейнер PostgreSQL

## Запуск

Из папки `infra/`:

```bash
docker compose --env-file .env -f docker-compose.yaml up -d
```

Из корня `DotnetApiWindowsSsoTemplate/`:

```bash
docker compose --env-file infra/.env -f infra/docker-compose.yaml up -d
```

## Важно

Значения в `.env` должны совпадать со строкой подключения в `src/DotnetApiWindowsSsoTemplate.WebApi/appsettings.Development.json`, если API запускается локально.
