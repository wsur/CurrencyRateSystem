# Currency Rate System

Микросервисная система для работы с курсами валют, построенная на Clean Architecture с использованием .NET 8.

## Архитектура

Проект реализован в соответствии с Clean Architecture и включает следующие компоненты:

### Микросервисы:
- **MigrationSvc** - консольное приложение для миграций БД
- **UserSvc** - Web API для управления пользователями (регистрация, логин, избранные валюты)
- **FinanceSvc** - Web API для работы с валютами (получение курсов по пользователю)
- **BackgroundSvc** - фоновый сервис для обновления курсов валют с ЦБ РФ
- **Gateway** - API Gateway на базе Ocelot для маршрутизации запросов

### Общие компоненты:
- **Common** - общие модели, DTO, интерфейсы и сервисы

### Тесты:
- **UserSvc.Tests** - unit-тесты для UserSvc (9 тестов)
- **FinanceSvc.Tests** - unit-тесты для FinanceSvc (4 теста)

## Технологии

- **.NET 8** - основная платформа
- **Entity Framework Core 8.0.0** - ORM для работы с БД
- **PostgreSQL** - основная база данных
- **JWT Authentication** - безопасная аутентификация
- **BCrypt.Net-Next 4.0.3** - хеширование паролей
- **Ocelot 24.0.1** - API Gateway
- **gRPC 2.71.0** - высокопроизводительное межсервисное взаимодействие
- **xUnit 2.6.6** - фреймворк для тестирования
- **Moq 4.20.72** - мокирование для тестов
- **Swashbuckle 6.5.0** - документация API

## Особенности кода

- **Современный C#** - использование pattern matching (`is null`, `is not null`)
- **ArgumentNullException.ThrowIfNull()** - современная проверка null
- **Изолированные тесты** - каждый тест использует уникальную in-memory БД
- **Автоматическая очистка** - тесты не влияют друг на друга
- **Полное покрытие** - тестирование всех основных сценариев

## Требования

- .NET 8 SDK
- PostgreSQL
- Visual Studio 2022 или VS Code

## Настройка базы данных

1. Установите PostgreSQL
2. Создайте базу данных `CurrencyRateSystem`
3. Обновите строки подключения в `appsettings.json` файлах всех сервисов

## Запуск проекта

### 1. Миграции БД
```bash
cd src/MigrationSvc
dotnet run
```

### 2. Фоновый сервис (обновление курсов валют)
```bash
cd src/BackgroundSvc
dotnet run
```

### 3. Микросервисы
```bash
# UserSvc (порт 5001)
cd src/UserSvc
dotnet run

# FinanceSvc (порт 5002)
cd src/FinanceSvc
dotnet run

# Gateway (порт 5000)
cd src/Gateway
dotnet run
```

### 4. Запуск тестов
```bash
# Все тесты
dotnet test

# Отдельные тесты
cd tests/UserSvc.Tests
dotnet test

cd tests/FinanceSvc.Tests
dotnet test
```

## API Endpoints

### UserSvc (через Gateway: http://localhost:5000/users/api/user)

- `POST /register` - регистрация пользователя
- `POST /login` - вход пользователя
- `GET /profile` - получение профиля (требует JWT)
- `POST /favorites/{currencyName}` - добавление валюты в избранное (требует JWT)
- `DELETE /favorites/{currencyName}` - удаление валюты из избранного (требует JWT)

### FinanceSvc (через Gateway: http://localhost:5000/finance/api/finance)

- `GET /user-currencies` - получение избранных валют пользователя (требует JWT)
- `GET /currencies` - получение всех валют

### gRPC (FinanceSvc: http://localhost:5002)

- `GetUserCurrencies` - получение избранных валют пользователя через gRPC
- `GetAllCurrencies` - получение всех валют через gRPC

## Примеры использования

### Регистрация пользователя
```bash
curl -X POST http://localhost:5000/users/api/user/register \
  -H "Content-Type: application/json" \
  -d '{"name": "testuser", "password": "password123"}'
```

### Вход пользователя
```bash
curl -X POST http://localhost:5000/users/api/user/login \
  -H "Content-Type: application/json" \
  -d '{"name": "testuser", "password": "password123"}'
```

### Получение избранных валют
```bash
curl -X GET http://localhost:5000/finance/api/finance/user-currencies \
  -H "Authorization: Bearer YOUR_JWT_TOKEN"
```

## Особенности реализации

1. **Clean Architecture** - четкое разделение слоев
2. **JWT Authentication** - безопасная аутентификация с валидацией токенов
3. **Many-to-Many связь** - пользователи и избранные валюты
4. **Фоновое обновление** - автоматическое обновление курсов с ЦБ РФ каждые 10 минут
5. **API Gateway** - единая точка входа для всех сервисов
6. **gRPC** - высокопроизводительное межсервисное взаимодействие с JWT валидацией
7. **Unit тесты** - полное покрытие тестами с изолированными БД
8. **Современный C#** - использование последних возможностей языка
9. **Безопасность** - BCrypt хеширование, JWT токены, валидация входных данных

## Структура базы данных

### Таблица `Users`
- `Id` (int, PK)
- `Name` (string, unique, max 100 chars)
- `PasswordHash` (string)

### Таблица `Currencies`
- `Id` (int, PK)
- `Name` (string, unique, max 10 chars)
- `Rate` (decimal)

### Таблица `UserFavorites` (many-to-many)
- `UserId` (FK)
- `CurrencyId` (FK)

## Тестирование

### Покрытие тестами:

**UserSvc (9 тестов):**
- Регистрация пользователя
- Регистрация существующего пользователя (ошибка)
- Вход с валидными данными
- Вход с невалидными данными (ошибка)
- Добавление избранной валюты
- Удаление избранной валюты
- Получение пользователя по ID
- Получение несуществующего пользователя
- Валидация JWT токенов

**FinanceSvc (4 теста):**
- Получение валют пользователя
- Получение валют несуществующего пользователя
- Получение всех валют
- Получение пустого списка валют

### Особенности тестов:
- **Изолированность** - каждый тест использует уникальную in-memory БД
- **Автоматическая очистка** - данные очищаются после каждого теста
- **Современные подходы** - использование pattern matching и ArgumentNullException.ThrowIfNull()

## Безопасность

- **JWT токены** - безопасная аутентификация
- **BCrypt хеширование** - защита паролей
- **Валидация входных данных** - проверка всех параметров
- **CORS настройки** - безопасные cross-origin запросы
- **Нет уязвимостей** - все пакеты обновлены до безопасных версий

## Производительность

- **gRPC** - высокопроизводительное межсервисное взаимодействие
- **In-Memory тесты** - быстрые unit тесты
- **Оптимизированные запросы** - использование Include для загрузки связанных данных
- **Фоновое обновление** - неблокирующее обновление курсов валют 