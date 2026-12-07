# FurnitureShop

Курсовой проект по дисциплине «Кроссплатформенная среда исполнения программного обеспечения». Веб-приложение на .NET 8 и Blazor с серверной интерактивностью: каталог мебели, фильтр по комнатам, корзина, оформление заказа и история заказов. Для демонстрации используется общий гостевой покупатель.

## Структура

- `Components` — интерфейс Razor и маршруты.
- `Services` и `Validators` — операции каталога, корзины, заказов и валидация формы.
- `Data`, `Models`, `Repositories` — EF Core, модели и доступ к PostgreSQL.
- `Migrations` — начальная миграция Code First.
- `Dockerfile` и `docker-compose.yml` — многостадийная сборка приложения и запуск сервисов `web` и `db`.

## Быстрый запуск на Windows

1. Запустите Docker Desktop.
2. Дважды щёлкните `Start-FurnitureShop.cmd` в папке проекта.

При первом запуске файл создаст локальный `.env` со случайным паролем, соберёт магазин и запустит PostgreSQL. Когда каталог будет доступен, откроется браузер. При повторном запуске используется существующий `.env`. Если переносите проект с уже созданной локальной базой, скопируйте прежний `.env` в новую папку проекта.

## Ручной запуск в Docker

Из корневой папки скопируйте `.env.example` в `.env` и задайте свой `POSTGRES_PASSWORD`. Для учебного запуска удобно использовать пароль из букв и цифр.

```sh
docker compose config --quiet
docker compose up --build -d
docker compose ps
docker compose logs web
```

Откройте http://localhost:8080. При старте приложение применяет миграции `20260508000001_Init` с начальными данными и `20261207000001_AddCatalogPhotos` для обновления изображений. Именованный том `furnitureshop-pgdata` хранит данные между перезапусками. PostgreSQL доступен на хосте по адресу `127.0.0.1:5435`.

## Локальная разработка

Требуется .NET 8 SDK. Запустите только базу командой `docker compose up -d db`. В командной оболочке задайте `ConnectionStrings__DefaultConnection` в формате:

```text
Host=localhost;Port=5435;Database=FurnitureDB;Username=postgres;Password=<пароль из .env>
```

```sh
dotnet restore
dotnet run --no-launch-profile --urls http://localhost:8080
```

При необходимости примените миграции отдельно. После установки инструмента `dotnet-ef` версии 8.0.10 выполните `dotnet ef database update` с той же переменной окружения.

## Изображения каталога

Фотографии с Wikimedia Commons показывают похожие предметы мебели. Они используются как иллюстрации для вымышленных моделей учебного каталога. Изображения уменьшены и сохранены в WebP.

- `comfort-pro.webp` — ChaiseChaise. [Источник](https://commons.wikimedia.org/wiki/File:Chita_Modular_sofa_sectionals.webp). [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0).
- `loft-oak.webp` — EasyMart. [Источник](https://commons.wikimedia.org/wiki/File:Coffee_Table_on_Wheels.jpg). [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0).
- `scandic-160.webp` — Uzyrnet. [Источник](https://commons.wikimedia.org/wiki/File:Anottoman-storage-bed.jpg). [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0).
- `slidespace-180.webp` — Spaceslide. [Источник](https://commons.wikimedia.org/wiki/File:Sliding-wardrobe.jpg). [CC BY-SA 3.0](https://creativecommons.org/licenses/by-sa/3.0).
- `solid-oak.webp` — RhinoMind. [Источник](https://commons.wikimedia.org/wiki/File:Markedshallen_(Dining_table).jpg). [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0).
- `modulo-basic.webp` — Kestutis Seskevicius. [Источник](https://commons.wikimedia.org/wiki/File:Exceed_home_group_parallax_kitchen.jpg). [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0).
- `entree.webp` — Museum Rotterdam. [Источник](https://commons.wikimedia.org/wiki/File:Roodbruin_gelakte_withouten_kapstok,_objectnr_8284.JPG). [CC BY-SA 3.0](https://creativecommons.org/licenses/by-sa/3.0).
- `gridwork-5x5.webp` — Amrish J Kawa. [Источник](https://commons.wikimedia.org/wiki/File:Shelving_Unit.jpg). [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0).

## Ссылки

- Исходный репозиторий: https://github.com/Maddykinz2/FurnitureShop
- Страница образа, указанная в исходной записке: https://hub.docker.com/r/maddykinz/furnitureshop
