# 🎖️ Military Charity Platform

Платформа для прозорих благодійних зборів з живим моніторингом прогресу, системою розіграшів та адміністративним панелем.

## 📋 Опис

Military Charity Platform — це веб-додаток для організації та управління благодійними зборами. Платформа забезпечує прозорість зборів, реальний час оновлення прогресу, систему розіграшів призів та повний контроль для адміністраторів.

## ✨ Основні функції

- 🎯 **Управління кампаніями** — створення, редагування та закриття благодійних зборів
- 💰 **Система донатів** — безпечні платежі через LiqPay з підтримкою анонімних донатів
- 📊 **Живий моніторинг** — реальний час оновлення прогресу зборів через SignalR
- 🎁 **Система розіграшів** — автоматичні розіграші призів серед донорів
- 📝 **Звітність** — публікація звітів про використання зібраних коштів
- 👥 **Ролі користувачів** — донори, організатори кампаній, адміністратори
- 🌐 **Багатомовність** — підтримка української та англійської мов
- 🔔 **Сповіщення** — система повідомлень про донати, перемоги в розіграшах та інші події

## 🛠️ Технологічний стек

### Backend
- **.NET 8.0** — основний фреймворк
- **ASP.NET Core Web API** — REST API
- **Entity Framework Core** — ORM для роботи з базою даних
- **SignalR** — real-time комунікація
- **MediatR** — CQRS pattern
- **FluentValidation** — валідація даних
- **JWT Authentication** — автентифікація користувачів
- **Swagger** — документація API

### Frontend
- **Angular 21** — SPA фреймворк
- **TypeScript** — типізована мова програмування
- **Tailwind CSS** — utility-first CSS фреймворк
- **RxJS** — реактивне програмування
- **SignalR Client** — клієнт для real-time оновлень
- **ngx-translate** — інтернаціоналізація

### Інфраструктура
- **Docker** — контейнеризація
- **PostgreSQL/SQL Server** — база даних
- **LiqPay** — платіжна система

## 📁 Структура проєкту

```
├── MilitaryCharity.Api/              # Web API проєкт
│   ├── Controllers/                   # API контролери
│   ├── Services/                      # Сервіси API
│   ├── Hubs/                          # SignalR хаби
│   └── Extensions/                    # Розширення
│
├── MilitaryCharity.Application/       # Бізнес-логіка
│   ├── Auth/                          # Автентифікація
│   ├── Campaigns/                     # Кампанії
│   ├── Donations/                     # Донати
│   ├── Payments/                      # Платежі
│   └── Users/                         # Користувачі
│
├── MilitaryCharity.Domain/            # Доменна модель
│   ├── Entities/                      # Сущності
│   ├── Enums/                         # Перерахування
│   └── Events/                        # Доменні події
│
├── MilitaryCharity.Infrastructure/    # Інфраструктура
│   ├── Persistence/                   # EF Core контекст
│   ├── Services/                      # Інфраструктурні сервіси
│   └── Payments/                      # Інтеграція з платіжками
│
├── MilitaryCharity.Application.Tests/ # Unit тести
│
└── client/                            # Angular frontend
    ├── src/
    │   ├── app/
    │   │   ├── core/                  # Основні сервіси та компоненти
    │   │   ├── features/              # Функціональні модулі
    │   │   └── environments/          # Конфігурація середовищ
    │   └── main.ts
    └── package.json
```

## 🚀 Швидкий старт

### Вимоги

- **.NET 8.0 SDK**
- **Node.js 18+** та **npm**
- **PostgreSQL** або **SQL Server**
- **Docker** (опціонально)

### Встановлення

1. **Клонуйте репозиторій**
   ```bash
   git clone <repository-url>
   cd курсач
   ```

2. **Налаштуйте базу даних**
   
   Оновіть рядок підключення в `MilitaryCharity.Api/appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=localhost;Database=MilitaryCharity;..."
     }
   }
   ```

3. **Запустіть Backend**
   ```bash
   cd MilitaryCharity.Api
   dotnet restore
   dotnet ef database update
   dotnet run
   ```
   
   API буде доступний на `http://localhost:5000` або `https://localhost:5001`
   Swagger UI: `http://localhost:5000/swagger`

4. **Запустіть Frontend**
   ```bash
   cd client
   npm install
   npm start
   ```
   
   Додаток буде доступний на `http://localhost:4200`

### Docker

Запуск через Docker Compose:

```bash
docker-compose up -d
```

## 🔧 Конфігурація

### Backend (appsettings.json)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "your-connection-string"
  },
  "JwtSettings": {
    "SecretKey": "your-secret-key",
    "Issuer": "MilitaryCharity",
    "Audience": "MilitaryCharityUsers",
    "ExpirationMinutes": 60
  },
  "LiqPay": {
    "PublicKey": "your-public-key",
    "PrivateKey": "your-private-key",
    "Sandbox": true
  },
  "ClientApp": {
    "Url": "http://localhost:4200"
  }
}
```

### Frontend (environment.ts)

```typescript
export const environment = {
  production: false,
  apiBaseUrl: 'http://localhost:5000'
};
```

## 📚 API Документація

Після запуску проєкту, Swagger документація доступна за адресою:
- **Development**: `http://localhost:5000/swagger`

## 🧪 Тестування

### Backend тести (ASP.NET)

Запуск усіх тестів:
```bash
cd MilitaryCharity.Application.Tests
dotnet test
```

Запуск тестів з детальним виводом:
```bash
dotnet test --verbosity normal
```

Запуск тестів з покриттям коду:
```bash
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover
```

Запуск конкретного тесту:
```bash
dotnet test --filter "FullyQualifiedName~LoginCommandHandlerTests"
```

Запуск тестів з кореня проєкту:
```bash
dotnet test MilitaryCharity.Application.Tests/MilitaryCharity.Application.Tests.csproj
```

### Frontend тести (Angular)

Запуск усіх тестів:
```bash
cd client
npm test
```

Або через Angular CLI:
```bash
cd client
ng test
```

Запуск тестів у watch режимі (автоматичне перезапуск при змінах):
```bash
cd client
ng test --watch
```

Запуск тестів з покриттям:
```bash
cd client
ng test --code-coverage
```

Результати покриття будуть в `client/coverage/` папці.

**Примітка**: Angular 21 використовує новий test runner. Якщо потрібно запустити через vitest напряму:
```bash
cd client
npx vitest
```

## 👥 Ролі користувачів

- **Donor** — може робити донати та брати участь у розіграшах
- **Creator** — може створювати кампанії та керувати ними
- **Admin** — повний доступ до системи, управління користувачами та кампаніями

## 🔐 Безпека

- JWT токени для автентифікації
- HTTPS в production
- Валідація всіх вхідних даних
- Захист від CSRF атак
- Безпечне зберігання паролів (хешування)

## 📝 Ліцензія

Цей проєкт розроблено в навчальних цілях.

## 👨‍💻 Автор

Розроблено для курсової роботи.

---

**Примітка**: Це навчальний проєкт. Для production використання необхідно додатково налаштувати безпеку, логування та моніторинг.

