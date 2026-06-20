# EasyService — портал управления ремонтными работами

## Стек
- ASP.NET Core 8 MVC
- Entity Framework Core 8 + MS SQL Server (localdb / Express)
- ASP.NET Core Identity (роли: Admin, CompanyManager, Client)
- Bootstrap 5

## Быстрый старт

### 1. Настройте строку подключения
`src/EasyService.Web/appsettings.json` → `ConnectionStrings:DefaultConnection`

По умолчанию используется `(localdb)\mssqllocaldb` — работает без установки SQL Server Express.
Для SQL Server Express замените на:
```
Server=.\SQLEXPRESS;Database=EasyServiceDb;Trusted_Connection=True;
```

### 2. Примените миграции
```bash
cd src/EasyService.Web
dotnet ef migrations add InitialCreate
dotnet ef database update
```
> Или запустите приложение — `Program.cs` вызывает `MigrateAsync()` автоматически.

### 3. Запустите
```bash
dotnet run --project src/EasyService.Web
```
Откройте https://localhost:5001

### Учётная запись по умолчанию
| Email | Пароль | Роль |
|---|---|---|
| admin@easyservice.local | Admin1234! | Admin |

## Структура проекта
```
EasyService/
├── src/
│   └── EasyService.Web/
│       ├── Controllers/
│       │   ├── AccountController      — вход / выход
│       │   ├── DashboardController    — дашборд компании
│       │   ├── RepairsController      — CRUD заказов + этапы
│       │   └── ClientPortalController — личный кабинет заказчика
│       ├── Data/
│       │   └── ApplicationDbContext   — EF Core + Identity
│       ├── Models/
│       │   ├── AppUser        — пользователь (Admin/Manager/Client)
│       │   ├── Company        — ремонтная компания
│       │   ├── Client         — заказчик
│       │   ├── RepairOrder    — заказ на ремонт
│       │   └── RepairStage    — этап выполнения заказа
│       └── Views/             — Razor views
└── EasyService.sln
```

## Следующие шаги
- [ ] Аналитика / графики (Chart.js или ApexCharts)
- [ ] Управление компаниями и пользователями через Admin UI
- [ ] Уведомления клиентам (Email / SMS)
- [ ] Загрузка фото/документов к заказу
- [ ] REST API для мобильного приложения
