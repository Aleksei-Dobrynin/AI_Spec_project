# ArchiCRM Docker Infrastructure

## Структура Docker-объектов

```
┌─────────────────────────────────────────────────────────────────────────────┐
│                            Docker Compose Stack                              │
├─────────────────────────────────────────────────────────────────────────────┤
│                                                                             │
│  ┌─────────────┐    ┌─────────────┐    ┌─────────────┐                     │
│  │  frontend   │───▶│   backend   │───▶│  postgres   │                     │
│  │  (nginx)    │    │  (.NET 9)   │    │   (pg16)    │                     │
│  │   :3001     │    │   :5000     │    │   :5433     │                     │
│  │  Profile:   │    │  Profile:   │    │  Profile:   │                     │
│  │  dev, prod  │    │  dev, prod  │    │  dev, prod  │                     │
│  └─────────────┘    └─────────────┘    └─────────────┘                     │
│         │                  │                  │                             │
│         │                  │                  │                             │
│         ▼                  ▼                  ▼                             │
│  ┌─────────────────────────────────────────────────────────────────┐       │
│  │                    archicrm-network (bridge)                     │       │
│  └─────────────────────────────────────────────────────────────────┘       │
│                                │                                            │
│       ┌────────────────────────┼────────────────────────┐                  │
│       ▼                        ▼                        ▼                  │
│  ┌─────────────┐    ┌─────────────┐    ┌─────────────┐                     │
│  │   grafana   │    │    loki     │    │ prometheus  │                     │
│  │   :3000     │    │   :3100     │    │   :9090     │                     │
│  │  Profile:   │    │  Profile:   │    │  Profile:   │                     │
│  │observability│    │observability│    │observability│                     │
│  └─────────────┘    └─────────────┘    └─────────────┘                     │
│                                                                             │
└─────────────────────────────────────────────────────────────────────────────┘
```

## Сервисы

| Сервис | Образ | Порт (внешний) | Порт (внутренний) | Профиль | Описание |
|--------|-------|----------------|-------------------|---------|----------|
| **frontend** | nginx:1.27-alpine | 3001 | 80 | dev, prod | React SPA + nginx reverse proxy |
| **backend** | dotnet/aspnet:9.0 | 5000 | 8080 | dev, prod | .NET 9 Web API |
| **postgres** | postgres:16-alpine | 5433 | 5432 | dev, prod | PostgreSQL 16 база данных |
| **grafana** | grafana/grafana:11.4.0 | 3000 | 3000 | observability | Дашборды и визуализация |
| **loki** | grafana/loki:3.3.2 | 3100 | 3100 | observability | Агрегация логов |
| **prometheus** | prom/prometheus:v3.1.0 | 9090 | 9090 | observability | Сбор метрик |

## Тома (Volumes)

| Том | Назначение | Персистентность |
|-----|------------|-----------------|
| `postgres-data` | Данные PostgreSQL | Сохраняется между перезапусками |
| `grafana-data` | Настройки и дашборды Grafana | Сохраняется между перезапусками |
| `loki-data` | Логи Loki | Сохраняется между перезапусками |
| `prometheus-data` | Метрики Prometheus | Сохраняется между перезапусками |

## Файлы конфигурации

```
ai_speck_driven_dev/
├── docker-compose.yml              # Главный compose файл
├── .env.dev                        # Переменные для dev-окружения
├── .env.example                    # Шаблон переменных окружения
├── .dockerignore                   # Исключения для Docker build context
│
├── docker/
│   ├── frontend/
│   │   ├── Dockerfile              # Multi-stage сборка frontend
│   │   └── nginx.conf              # Конфиг nginx (SPA + API proxy)
│   │
│   ├── backend/
│   │   └── Dockerfile              # Multi-stage сборка backend
│   │
│   ├── postgres/
│   │   └── init/
│   │       └── 01-init-schema.sh   # Скрипт инициализации БД
│   │
│   └── observability/
│       ├── prometheus/
│       │   └── prometheus.yml      # Конфиг сбора метрик
│       ├── loki/
│       │   └── loki-config.yml     # Конфиг хранения логов
│       └── grafana/
│           └── provisioning/
│               └── datasources/
│                   └── datasources.yml  # Авто-настройка источников данных
│
└── docs/specs/DB_Migration/
    ├── archCRM_migration_0000.sql  # Схема БД (89 таблиц)
    ├── archCRM_migration_0001.sql  # Refresh токены
    ├── archCRM_migration_0002_seed.sql  # Seed данные
    └── archCRM_migration_0003.sql  # Триггеры updated_at
```

---

## Инструкции по запуску

### Предварительные требования

- Docker Desktop >= 4.0
- Docker Compose V2
- Минимум 4 ГБ RAM для Docker

### Быстрый старт (все сервисы)

```bash
# 1. Скопировать и настроить переменные окружения
cp .env.example .env.dev
# Отредактировать .env.dev при необходимости

# 2. Запустить все сервисы (core + observability)
docker compose --env-file .env.dev --profile dev --profile observability up -d

# 3. Проверить статус
docker compose ps
```

### Запуск только основных сервисов (без мониторинга)

```bash
docker compose --env-file .env.dev --profile dev up -d
```

### Запуск production-профиля

```bash
docker compose --env-file .env.prod --profile prod up -d
```

---

## Запуск отдельных контейнеров

### Frontend

```bash
# Только frontend (требует backend для API)
docker compose --env-file .env.dev --profile dev up -d frontend

# Пересборка frontend
docker compose --env-file .env.dev build frontend
docker compose --env-file .env.dev --profile dev up -d frontend
```

**URL:** http://localhost:3001

### Backend

```bash
# Только backend (требует postgres)
docker compose --env-file .env.dev --profile dev up -d backend

# Пересборка backend
docker compose --env-file .env.dev build backend
docker compose --env-file .env.dev --profile dev up -d backend
```

**URL:** http://localhost:5000
**Swagger:** http://localhost:5000/swagger
**Health:** http://localhost:5000/health

### PostgreSQL

```bash
# Только postgres
docker compose --env-file .env.dev --profile dev up -d postgres

# Подключение к БД
docker exec -it archicrm-postgres psql -U arch -d archcrm
```

**Внешний порт:** 5433
**Креденшалы:** см. `.env.dev` (POSTGRES_USER, POSTGRES_PASSWORD)

### Grafana

```bash
# Только Grafana (требует loki, prometheus)
docker compose --env-file .env.dev --profile observability up -d grafana
```

**URL:** http://localhost:3000
**Логин:** admin / admin_dev_2024

### Loki

```bash
docker compose --env-file .env.dev --profile observability up -d loki
```

**URL:** http://localhost:3100

### Prometheus

```bash
docker compose --env-file .env.dev --profile observability up -d prometheus
```

**URL:** http://localhost:9090

---

## Обновление образов при разработке

### Пересборка одного сервиса

```bash
# Frontend
docker compose --env-file .env.dev build --no-cache frontend
docker compose --env-file .env.dev --profile dev up -d frontend

# Backend
docker compose --env-file .env.dev build --no-cache backend
docker compose --env-file .env.dev --profile dev up -d backend
```

### Пересборка всех сервисов

```bash
docker compose --env-file .env.dev build --no-cache
docker compose --env-file .env.dev --profile dev --profile observability up -d
```

### Быстрая пересборка (с кэшем)

```bash
# С использованием кэша слоёв (быстрее)
docker compose --env-file .env.dev build frontend backend
docker compose --env-file .env.dev --profile dev up -d
```

### Пересборка и перезапуск одной командой

```bash
# Frontend
docker compose --env-file .env.dev up -d --build frontend

# Backend
docker compose --env-file .env.dev up -d --build backend

# Все
docker compose --env-file .env.dev --profile dev up -d --build
```

### Просмотр логов при разработке

```bash
# Все сервисы
docker compose logs -f

# Конкретный сервис
docker compose logs -f backend
docker compose logs -f frontend

# Последние 100 строк
docker compose logs --tail=100 backend
```

### Перезапуск без пересборки

```bash
# Один сервис
docker compose --env-file .env.dev restart backend

# Все сервисы
docker compose --env-file .env.dev --profile dev restart
```

---

## Работа с базой данных

### Подключение к PostgreSQL

```bash
# Через docker exec
docker exec -it archicrm-postgres psql -U arch -d archcrm

# Через внешний клиент (DBeaver, pgAdmin, etc.)
# Host: localhost
# Port: 5433
# Database: archcrm
# User: arch
# Password: arch_dev_pass_2024
```

### Применение миграций вручную

```bash
# Применить конкретную миграцию
docker exec -i archicrm-postgres psql -U arch -d archcrm < docs/specs/DB_Migration/archCRM_migration_NNNN.sql

# Применить все миграции
for f in docs/specs/DB_Migration/archCRM_migration_*.sql; do
  echo "Applying: $f"
  docker exec -i archicrm-postgres psql -U arch -d archcrm < "$f"
done
```

### Сброс базы данных

```bash
# Остановить сервисы
docker compose --env-file .env.dev --profile dev down

# Удалить том с данными
docker volume rm ai_speck_driven_dev_postgres-data

# Запустить заново (миграции применятся автоматически)
docker compose --env-file .env.dev --profile dev up -d
```

### Бэкап и восстановление

```bash
# Бэкап
docker exec archicrm-postgres pg_dump -U arch archcrm > backup_$(date +%Y%m%d).sql

# Восстановление
docker exec -i archicrm-postgres psql -U arch -d archcrm < backup_20260317.sql
```

---

## Остановка и очистка

### Остановка сервисов

```bash
# Остановить все
docker compose --env-file .env.dev --profile dev --profile observability down

# Остановить с удалением volumes (ОСТОРОЖНО: удалит данные!)
docker compose --env-file .env.dev --profile dev --profile observability down -v
```

### Очистка неиспользуемых ресурсов

```bash
# Удалить неиспользуемые образы
docker image prune -f

# Удалить всё неиспользуемое (images, containers, networks)
docker system prune -f

# Полная очистка (включая volumes) - ОСТОРОЖНО!
docker system prune -a --volumes
```

---

## Устранение неполадок

### Порт уже занят

```bash
# Проверить, что использует порт
netstat -ano | findstr :5432
# или на Linux/Mac
lsof -i :5432

# Изменить порт в .env.dev
POSTGRES_EXTERNAL_PORT=5434
```

### Контейнер не запускается

```bash
# Проверить логи
docker compose logs backend

# Проверить статус
docker compose ps -a

# Проверить health check
docker inspect --format='{{.State.Health.Status}}' archicrm-backend
```

### Проблемы с build context (Windows)

```bash
# Очистить кэш сборки
docker builder prune -f

# Пересобрать без кэша
docker compose build --no-cache
```

### Windows line endings в скриптах

```bash
# Конвертировать CRLF в LF
sed -i 's/\r$//' docker/postgres/init/01-init-schema.sh
```

---

## Переменные окружения

### Основные переменные (.env.dev)

| Переменная | Описание | Пример |
|------------|----------|--------|
| `TAG` | Тег образов | dev |
| `POSTGRES_DB` | Имя базы данных | archcrm |
| `POSTGRES_USER` | Пользователь БД | arch |
| `POSTGRES_PASSWORD` | Пароль БД | arch_dev_pass_2024 |
| `POSTGRES_EXTERNAL_PORT` | Внешний порт PostgreSQL | 5433 |
| `JWT_SECRET_KEY` | Ключ для JWT токенов | ... |
| `FRONTEND_PORT` | Порт frontend | 3001 |
| `BACKEND_PORT` | Порт backend | 5000 |
| `VITE_API_URL` | URL API для frontend | /api |

### Переменные Grafana

| Переменная | Описание | Пример |
|------------|----------|--------|
| `GRAFANA_ADMIN_USER` | Логин администратора | admin |
| `GRAFANA_ADMIN_PASSWORD` | Пароль администратора | admin_dev_2024 |
| `GRAFANA_PORT` | Внешний порт | 3000 |

---

## Health Checks

| Сервис | Endpoint | Интервал | Timeout |
|--------|----------|----------|---------|
| frontend | http://localhost:80/health | 30s | 3s |
| backend | http://localhost:8080/health | 30s | 3s |
| postgres | pg_isready | 10s | 5s |
| grafana | http://localhost:3000/api/health | 30s | 10s |
| loki | http://localhost:3100/ready | 30s | 10s |
| prometheus | http://localhost:9090/-/healthy | 30s | 10s |

---

## Полезные команды

```bash
# Статус всех контейнеров
docker compose ps

# Использование ресурсов
docker stats

# Войти в контейнер
docker exec -it archicrm-backend /bin/bash
docker exec -it archicrm-frontend /bin/sh

# Просмотр сети
docker network inspect ai_speck_driven_dev_archicrm-network

# Просмотр томов
docker volume ls | grep archicrm
```
