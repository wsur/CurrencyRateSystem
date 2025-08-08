# Инструкции по настройке и запуску Currency Rate System

## Предварительные требования

1. **.NET 8 SDK** - скачайте и установите с [официального сайта](https://dotnet.microsoft.com/download/dotnet/8.0)
2. **PostgreSQL** - установите PostgreSQL 12+ с [официального сайта](https://www.postgresql.org/download/)
3. **Visual Studio 2022** или **VS Code** с расширением C#

## Настройка базы данных

1. Запустите PostgreSQL
2. Создайте базу данных:
   ```sql
   CREATE DATABASE "CurrencyRateSystem";
   ```
3. Создайте пользователя (опционально):
   ```sql
   CREATE USER currency_user WITH PASSWORD 'your_password';
   GRANT ALL PRIVILEGES ON DATABASE "CurrencyRateSystem" TO currency_user;
   ```

## Настройка строк подключения

Обновите строки подключения в следующих файлах:

### src/MigrationSvc/appsettings.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=CurrencyRateSystem;Username=postgres;Password=your_password"
  }
}
```

### src/UserSvc/appsettings.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=CurrencyRateSystem;Username=postgres;Password=your_password"
  },
  "JwtSettings": {
    "SecretKey": "your-super-secret-key-with-at-least-32-characters",
    "Issuer": "CurrencyRateSystem",
    "Audience": "CurrencyRateSystem"
  }
}
```

### src/FinanceSvc/appsettings.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=CurrencyRateSystem;Username=postgres;Password=your_password"
  },
  "JwtSettings": {
    "SecretKey": "your-super-secret-key-with-at-least-32-characters",
    "Issuer": "CurrencyRateSystem",
    "Audience": "CurrencyRateSystem"
  }
}
```

### src/BackgroundSvc/appsettings.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=CurrencyRateSystem;Username=postgres;Password=your_password"
  }
}
```

## Запуск системы

### 1. Выполнение миграций

Откройте терминал в корневой папке проекта и выполните:

```bash
cd src/MigrationSvc
dotnet run
```

Вы должны увидеть сообщение: "Database migration completed successfully!"

### 2. Запуск фонового сервиса (обновление курсов валют)

В новом терминале:

```bash
cd src/BackgroundSvc
dotnet run
```

Сервис будет обновлять курсы валют каждые 10 минут с ЦБ РФ.

### 3. Запуск микросервисов

#### UserSvc (порт 5001)
В новом терминале:
```bash
cd src/UserSvc
dotnet run
```

#### FinanceSvc (порт 5002)
В новом терминале:
```bash
cd src/FinanceSvc
dotnet run
```

#### Gateway (порт 5000)
В новом терминале:
```bash
cd src/Gateway
dotnet run
```

### 4. Проверка работы

Откройте браузер и перейдите по адресам:

- **Swagger UI UserSvc**: http://localhost:5001/swagger
- **Swagger UI FinanceSvc**: http://localhost:5002/swagger
- **Gateway**: http://localhost:5000

## Тестирование API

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

### Получение избранных валют (требует JWT токен)
```bash
curl -X GET http://localhost:5000/finance/api/finance/user-currencies \
  -H "Authorization: Bearer YOUR_JWT_TOKEN"
```

### Получение всех валют
```bash
curl -X GET http://localhost:5000/finance/api/finance/currencies
```

## Запуск тестов

```bash
# Все тесты (13 тестов)
dotnet test

# Только тесты UserSvc (9 тестов)
cd tests/UserSvc.Tests
dotnet test

# Только тесты FinanceSvc (4 теста)
cd tests/FinanceSvc.Tests
dotnet test
```

### Особенности тестов:
- **Изолированность** - каждый тест использует уникальную in-memory БД
- **Автоматическая очистка** - данные очищаются после каждого теста
- **Современные подходы** - использование pattern matching и ArgumentNullException.ThrowIfNull()

## Структура проекта

```
CurrencyRateSystem/
├── src/
│   ├── Common/                 # Общие модели и сервисы
│   ├── MigrationSvc/           # Миграции БД
│   ├── UserSvc/               # API пользователей
│   ├── FinanceSvc/            # API валют (с gRPC)
│   ├── BackgroundSvc/         # Фоновый сервис
│   └── Gateway/               # API Gateway
├── tests/
│   ├── UserSvc.Tests/         # Тесты UserSvc (9 тестов)
│   └── FinanceSvc.Tests/      # Тесты FinanceSvc (4 теста)
├── README.md
└── SETUP.md
```

## Технологии и версии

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

## Особенности реализации

1. **Clean Architecture** - четкое разделение слоев
2. **JWT Authentication** - безопасная аутентификация с валидацией токенов
3. **Many-to-Many связь** - пользователи и избранные валюты
4. **Фоновое обновление** - автоматическое обновление курсов с ЦБ РФ каждые 10 минут
5. **API Gateway** - единая точка входа для всех сервисов
6. **gRPC** - высокопроизводительное межсервисное взаимодействие с JWT валидацией
7. **Unit тесты** - полное покрытие тестами с изолированными БД
8. **Современный C#** - использование последних возможностей языка (pattern matching, ArgumentNullException.ThrowIfNull())
9. **Безопасность** - BCrypt хеширование, JWT токены, валидация входных данных

## Покрытие тестами

### UserSvc (9 тестов):
- Регистрация пользователя
- Регистрация существующего пользователя (ошибка)
- Вход с валидными данными
- Вход с невалидными данными (ошибка)
- Добавление избранной валюты
- Удаление избранной валюты
- Получение пользователя по ID
- Получение несуществующего пользователя
- Валидация JWT токенов

### FinanceSvc (4 теста):
- Получение валют пользователя
- Получение валют несуществующего пользователя
- Получение всех валют
- Получение пустого списка валют

## Устранение неполадок

### Ошибка подключения к БД
- Проверьте, что PostgreSQL запущен
- Проверьте правильность строки подключения
- Убедитесь, что база данных создана

### Ошибка JWT
- Убедитесь, что SecretKey содержит минимум 32 символа
- Проверьте, что Issuer и Audience совпадают во всех сервисах

### Ошибка портов
- Убедитесь, что порты 5000, 5001, 5002 не заняты другими приложениями
- Измените порты в конфигурации при необходимости

### Ошибки сборки
- Убедитесь, что установлен .NET 8 SDK
- Выполните `dotnet restore` для восстановления пакетов
- Проверьте, что все пакеты совместимы с .NET 8

### Ошибки тестов
- Тесты используют in-memory БД, поэтому не требуют настройки PostgreSQL
- Каждый тест изолирован и не влияет на другие
- Если тесты падают, проверьте логи для деталей ошибки 