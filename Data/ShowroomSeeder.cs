using Microsoft.EntityFrameworkCore;
using FurnitureShop.Models;

namespace FurnitureShop.Data;

public static class ShowroomSeeder
{
    public static void Populate(ModelBuilder mb)
    {
        mb.Entity<RoomCategory>().HasData(
            new RoomCategory { Id = 1, Name = "Гостиная", Description = "Диваны, столы, стеллажи, ТВ-тумбы" },
            new RoomCategory { Id = 2, Name = "Спальня", Description = "Кровати, шкафы, тумбочки, комоды" },
            new RoomCategory { Id = 3, Name = "Кухня", Description = "Гарнитуры, обеденные столы и стулья" },
            new RoomCategory { Id = 4, Name = "Прихожая", Description = "Вешалки, обувницы, зеркала, пуфы" },
            new RoomCategory { Id = 5, Name = "Кабинет", Description = "Рабочие столы, кресла, стеллажи, полки" }
        );

        mb.Entity<FurnitureItem>().HasData(
            new FurnitureItem { Id = 1, Name = "Диван «Comfort Pro» 3-местный", Description = "Просторный угловой диван с мягкими подлокотниками. Наполнитель — независимые пружины и пенополиуретан, обивка — микровелюр.", Price = 89900m, Stock = 7, RoomId = 1, PhotoUrl = "https://placehold.co/300x300/0a1514/2dd4bf?text=Sofa", AddedOn = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new FurnitureItem { Id = 2, Name = "Журнальный стол «Loft Oak»", Description = "Столешница из состаренного дуба на металлических ножках-шпильках. Лаконичный индустриальный стиль.", Price = 15900m, Stock = 22, RoomId = 1, PhotoUrl = "https://placehold.co/300x300/0f1a18/34d399?text=Table", AddedOn = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new FurnitureItem { Id = 3, Name = "Кровать «Scandic 160»", Description = "Кровать с подъёмным механизмом и вместительным бельевым ящиком. Изголовье с мягкой обивкой, основание — ламели.", Price = 54900m, Stock = 11, RoomId = 2, PhotoUrl = "https://placehold.co/300x300/0a1514/5eead4?text=Bed", AddedOn = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new FurnitureItem { Id = 4, Name = "Шкаф-купе «SlideSpace 180»", Description = "Трёхдверный шкаф-купе с зеркальными фасадами и внутренней штангой. Встроенная подсветка по периметру.", Price = 78000m, Stock = 6, RoomId = 2, PhotoUrl = "https://placehold.co/300x300/0f2220/2dd4bf?text=Wardrobe", AddedOn = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new FurnitureItem { Id = 5, Name = "Стол обеденный «Solid Oak» на 6 pers.", Description = "Раздвижной обеденный стол из массива дуба. Может вместить до 8 гостей в разложенном виде.", Price = 42900m, Stock = 9, RoomId = 3, PhotoUrl = "https://placehold.co/300x300/0a1514/6ee7b7?text=Dining", AddedOn = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new FurnitureItem { Id = 6, Name = "Кухонный гарнитур «Modulo Basic»", Description = "Модульный кухонный гарнитур 2,4 м с фасадами из матовой эмали. В комплект входят навесные и напольные шкафы.", Price = 145000m, Stock = 4, RoomId = 3, PhotoUrl = "https://placehold.co/300x300/0f2220/34d399?text=Kitchen", AddedOn = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new FurnitureItem { Id = 7, Name = "Вешалка напольная «Entree»", Description = "Стильная напольная вешалка из чёрного металла с деревянными крючками и нижней полочкой для обуви.", Price = 7900m, Stock = 35, RoomId = 4, PhotoUrl = "https://placehold.co/300x300/0a1514/2dd4bf?text=Hanger", AddedOn = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new FurnitureItem { Id = 8, Name = "Стеллаж «GridWork 5×5»", Description = "Металлический стеллаж с регулируемыми полками из МДФ. Идеален для домашнего кабинета или гостиной.", Price = 24900m, Stock = 14, RoomId = 5, PhotoUrl = "https://placehold.co/300x300/0f2220/5eead4?text=Shelf", AddedOn = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
        );

        mb.Entity<ItemSpec>().HasData(
            new ItemSpec { Id = 1, FurnitureId = 1, Material = "Микровелюр/ППУ", Colour = "Серый", WeightKg = 85.0, Dimensions = "240×90×85 см", WarrantyMonths = 24 },
            new ItemSpec { Id = 2, FurnitureId = 2, Material = "Массив дуба/металл", Colour = "Натуральный", WeightKg = 12.0, Dimensions = "90×50×45 см", WarrantyMonths = 12 },
            new ItemSpec { Id = 3, FurnitureId = 3, Material = "ЛДСП/берёза", Colour = "Белый", WeightKg = 65.0, Dimensions = "163×212×80 см", WarrantyMonths = 24 },
            new ItemSpec { Id = 4, FurnitureId = 4, Material = "ЛДСП/зеркало", Colour = "Белый глянец", WeightKg = 72.0, Dimensions = "180×215×60 см", WarrantyMonths = 36 },
            new ItemSpec { Id = 5, FurnitureId = 5, Material = "Массив дуба", Colour = "Натуральный дуб", WeightKg = 38.0, Dimensions = "160×90×76 см", WarrantyMonths = 24 },
            new ItemSpec { Id = 6, FurnitureId = 6, Material = "ЛДСП/эмаль", Colour = "Белый матовый", WeightKg = 210.0, Dimensions = "240×200×60 см", WarrantyMonths = 12 },
            new ItemSpec { Id = 7, FurnitureId = 7, Material = "Металл/дерево", Colour = "Чёрный", WeightKg = 4.5, Dimensions = "50×30×165 см", WarrantyMonths = 12 },
            new ItemSpec { Id = 8, FurnitureId = 8, Material = "Металл/МДФ", Colour = "Чёрный матовый", WeightKg = 18.0, Dimensions = "90×30×180 см", WarrantyMonths = 24 }
        );

        mb.Entity<Customer>().HasData(
            new Customer { Id = 1, FullName = "Екатерина Соколова", Email = "ekaterina@example.com", Phone = "+7-999-111-22-33", Address = "Москва, Мебельная ул., 3", RegisteredAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
        );
    }
}
