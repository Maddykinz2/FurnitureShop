# 🛋️ FurnitureShop — интернет-магазин мебели

<div align="center">

![.NET Version](https://img.shields.io/badge/.NET-8.0-purple)
![Blazor](https://img.shields.io/badge/Blazor-Server-brightgreen)
![Entity Framework](https://img.shields.io/badge/EF%20Core-8.0-blue)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-blue)
![Docker](https://img.shields.io/badge/Docker-✓-2496ED)
![License](https://img.shields.io/badge/License-MIT-green)

**Курсовой проект по дисциплине «Кроссплатформенная среда исполнения программного обеспечения»**

</div>

---

## 📖 О проекте

**FurnitureShop** — это веб-приложение интернет-магазина мебели, разработанное с использованием современного стека технологий .NET 8, ASP.NET Core, Blazor Server и PostgreSQL. Приложение позволяет пользователям просматривать каталог мебели по категориям («Комнатам»), управлять корзиной покупок, оформлять заказы с проверкой остатков на складе и отслеживать историю заказов.

Проект демонстрирует навыки работы с кроссплатформенной средой .NET, Entity Framework Core (Code First), Fluent API, Dependency Injection, контейнеризацией Docker, а также построением интерактивных веб-интерфейсов на Blazor Server.

### ✨ Основные возможности

- **Просмотр каталога мебели** – список товаров с ценами, изображениями и описанием
- **Фильтрация по комнатам** – отображение товаров для конкретного помещения (Гостиная, Спальня, Кухня, Прихожая, Кабинет)
- **Детальная карточка товара** – характеристики (материал, цвет, вес, габариты, гарантия)
- **Управление корзиной** – добавление товаров, изменение количества, удаление позиций, расчёт итоговой суммы
- **Оформление заказа** – форма с валидацией данных покупателя (ФИО, email, адрес доставки), проверка остатков на складе
- **История заказов** – просмотр ранее оформленных заказов с детализацией по позициям и статусами
- **Демо-пользователь** – автоматическое создание гостевого аккаунта (`guest@furnitureshop.local`) без необходимости регистрации
- **Модальные окна** – подтверждение действий (очистка корзины, удаление позиции)
- **Полная контейнеризация** – запуск приложения и базы данных через Docker Compose

---

## 🛠 Технологии

| Технология | Назначение |
|------------|------------|
| .NET 8 | Кроссплатформенная среда исполнения |
| ASP.NET Core | Веб-фреймворк |
| Blazor Server | Интерактивный веб-интерфейс на C# |
| Entity Framework Core 8 | ORM, Code First, миграции |
| PostgreSQL 16 | Реляционная база данных |
| FluentValidation | Валидация моделей (Customer, CheckoutFormData) |
| Blazored.Modal | Модальные окна для Blazor |
| Docker / Docker Compose | Контейнеризация и оркестрация |
| Git | Система контроля версий |

---

## 📁 Структура проекта
```
FurnitureShop/
├── FurnitureShop/ # 📦 Основной веб-проект
│ ├── Components/ # 🧩 Blazor компоненты
│ │ ├── Pages/ # 📄 Страницы приложения
│ │ │ ├── Shop.razor # Каталог мебели
│ │ │ ├── ProductView.razor # Детальная карточка товара
│ │ │ ├── Cart.razor # Корзина покупок
│ │ │ ├── Checkout.razor # Оформление заказа
│ │ │ ├── OrderHistory.razor # История заказов
│ │ │ └── Home.razor # Главная страница
│ │ ├── Layout/ # 🏗️ Макеты и навигация
│ │ │ ├── MainLayout.razor
│ │ │ └── NavMenu.razor
│ │ ├── App.razor
│ │ └── Routes.razor
│ │
│ ├── Data/ # 🗄️ Доступ к данным
│ │ ├── Configurations/ # ⚙️ Fluent API конфигурации
│ │ │ ├── CustomerConfiguration.cs # 👤 Конфигурация покупателя
│ │ │ ├── DealConfiguration.cs # 📦 Конфигурация заказа
│ │ │ ├── FurnitureItemConfiguration.cs # 🛋️ Конфигурация мебели
│ │ │ ├── ItemSpecConfiguration.cs # 📊 Конфигурация характеристик
│ │ │ └── RoomCategoryConfiguration.cs # 🏠 Конфигурация комнат
│ │ ├── FurnitureContext.cs # 🔗 Контекст БД
│ │ └── ShowroomSeeder.cs # 🌱 Начальные данные (Seed)
│ │
│ ├── Models/ # 📋 Модели сущностей
│ │ ├── RoomCategory.cs # 🏷️ Категория/Комната
│ │ ├── FurnitureItem.cs # 🛋️ Товар (мебель)
│ │ ├── ItemSpec.cs # 📊 Характеристики товара (1:1)
│ │ ├── Customer.cs # 👤 Покупатель
│ │ ├── Deal.cs # 📦 Заказ
│ │ ├── DealLine.cs # 📃 Позиция заказа
│ │ └── CartEntry.cs # 🛒 Корзина
│ │
│ ├── Repositories/ # 📚 Репозитории
│ │ ├── IRepo.cs # 🔌 Интерфейс универсального репозитория
│ │ ├── Repo.cs # ⚙️ Реализация универсального репозитория
│ │ ├── IProductRepo.cs # 🔌 Интерфейс репозитория товаров
│ │ ├── ProductRepo.cs # 🛋️ Репозиторий товаров (+ Include)
│ │ ├── IDealRepo.cs # 🔌 Интерфейс репозитория заказов
│ │ └── DealRepo.cs # 📦 Репозиторий заказов (+ Include)
│ │
│ ├── Services/ # ⚙️ Бизнес-логика
│ │ ├── IFurnitureService.cs
│ │ ├── FurnitureService.cs # CRUD мебели
│ │ ├── IRoomService.cs
│ │ ├── RoomService.cs # Получение списка комнат
│ │ ├── ICartService.cs
│ │ ├── CartService.cs # Управление корзиной
│ │ ├── IDealService.cs
│ │ ├── DealService.cs # Создание заказов, списание товаров
│ │ ├── IGuestClientService.cs
│ │ └── GuestClientService.cs # 👤 Демо-пользователь (guest)
│ │
│ ├── Validators/ # ✅ FluentValidation валидаторы
│ │ └── FormValidators.cs # Валидация Customer и CheckoutFormData
│ │
│ ├── wwwroot/ # 🌐 Статические файлы
│ ├── appsettings.json # ⚙️ Конфигурация (строки подключения)
│ ├── appsettings.Development.json # 🛠️ Конфигурация для разработки
│ ├── Program.cs # 🚀 Точка входа, DI, миграции
│ └── Dockerfile # 🐳 Docker-образ приложения
│
├── docker-compose.yml # 🐳 Оркестрация контейнеров
├── README.md # 📖 Документация
└── .gitignore # 🚫 Исключения для Git
```
---

## 🚀 Быстрый старт

### 📋 Предварительные требования

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (для локальной разработки)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (для контейнеризации)
- [PostgreSQL](https://www.postgresql.org/download/) (при локальном запуске без Docker)
- [Git](https://git-scm.com/)

---

## 🐳 Запуск через Docker (рекомендуемый способ)

Этот способ не требует установки .NET SDK и PostgreSQL на хост-машине — всё работает в изолированных контейнерах.

### Шаг 1: Клонирование репозитория
https://github.com/Maddykinz2/FurnitureShop.git
git clone https://github.com/Maddykinz2/FurnitureShop.git
cd FurnitureShop

### Шаг 2: Запуск контейнеров
docker-compose up -d
### Шаг 3: Открыть приложение
http://localhost:8080
