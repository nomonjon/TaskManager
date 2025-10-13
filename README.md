# TaskManager

## Описание
TaskManager API — это сервис для управления задачами.  
Реализует CRUD-операции, DTO, AutoMapper, EF Core и многослойную архитектуру.

## Стек
- ASP.NET Core Web API
- Entity Framework Core
- AutoMapper
- FluentValidation
- SQLite / SQL Server
- Serilog
- xUnit

## Архитектура
- **Domain** — модели и бизнес-сущности
- **Application** — DTO, интерфейсы, бизнес-логика
- **Infrastructure** — база данных и репозитории
- **Api** — входная точка приложения (Controllers, Startup)
- **Tests** — модульные и интеграционные тесты

## Цель
Обучение практической разработке API с профессиональной архитектурой.
