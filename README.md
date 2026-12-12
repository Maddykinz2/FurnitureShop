# FurnitureShop — SQLite

Учебный интернет-магазин мебели на ASP.NET Core 8, Blazor Interactive Server, Entity Framework Core 8, SQLite и FluentValidation.

## Запуск

Распакуйте архив полностью. Запустите Start-FurnitureShop.cmd. При работающем Docker Desktop скрипт соберёт один контейнер web; отдельный сервер базы данных не нужен. Если Docker недоступен, скрипт запускает приложение через установленный .NET 8 SDK.

Адрес: http://localhost:8080/shop

Ручной запуск с .NET 8 SDK:
    dotnet restore
    dotnet run --no-launch-profile --urls http://localhost:8080

Ручной запуск Docker:
    docker compose up --build -d
    docker compose logs -f web
    docker compose down

## База данных

SQLite хранит данные в файле App_Data/furnitureshop.db. EF Core создаёт схему автоматически при первом запуске через EnsureCreated и заполняет каталог демонстрационными данными. В Docker папка App_Data хранится в именованном томе sqlite_data. При обычном перезапуске данные сохраняются. Не удаляйте файл или том, если хотите сохранить заказы.

Пароль и файл .env не требуются. Новая версия создаёт отдельную базу; данные из предыдущей серверной базы автоматически не импортируются.

## Проверка вручную

Откройте каталог, примените фильтр, выберите товар, положите его в корзину, измените количество, оформите заказ и перезапустите приложение. Проверьте сохранение заказа и обновление остатка.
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
