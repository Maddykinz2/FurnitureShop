using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace FurnitureShop.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FullName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Email = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Phone = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    Address = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    RegisteredAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Rooms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rooms", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Deals",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DeliveryAddress = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CustomerId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Deals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Deals_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Furniture",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Stock = table.Column<int>(type: "integer", nullable: false),
                    PhotoUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    AddedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    RoomId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Furniture", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Furniture_Rooms_RoomId",
                        column: x => x.RoomId,
                        principalTable: "Rooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CartEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Count = table.Column<int>(type: "integer", nullable: false),
                    SavedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CustomerId = table.Column<int>(type: "integer", nullable: false),
                    FurnitureId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CartEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CartEntries_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CartEntries_Furniture_FurnitureId",
                        column: x => x.FurnitureId,
                        principalTable: "Furniture",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DealLines",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Count = table.Column<int>(type: "integer", nullable: false),
                    PriceSnapshot = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DealId = table.Column<int>(type: "integer", nullable: false),
                    FurnitureId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DealLines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DealLines_Deals_DealId",
                        column: x => x.DealId,
                        principalTable: "Deals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DealLines_Furniture_FurnitureId",
                        column: x => x.FurnitureId,
                        principalTable: "Furniture",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ItemSpecs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Material = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    Colour = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    WeightKg = table.Column<double>(type: "double precision", nullable: true),
                    Dimensions = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    WarrantyMonths = table.Column<int>(type: "integer", nullable: false),
                    FurnitureId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemSpecs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemSpecs_Furniture_FurnitureId",
                        column: x => x.FurnitureId,
                        principalTable: "Furniture",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            // Seed data
            migrationBuilder.Sql(@"INSERT INTO ""Rooms"" (""Id"",""Name"",""Description"") VALUES
(1,'Гостиная','Диваны, столы, стеллажи, ТВ-тумбы'),
(2,'Спальня','Кровати, шкафы, тумбочки, комоды'),
(3,'Кухня','Гарнитуры, обеденные столы и стулья'),
(4,'Прихожая','Вешалки, обувницы, зеркала, пуфы'),
(5,'Кабинет','Рабочие столы, кресла, стеллажи, полки');");

            migrationBuilder.Sql(@"INSERT INTO ""Customers"" (""Id"",""FullName"",""Email"",""Phone"",""Address"",""RegisteredAt"") VALUES
(1,'Екатерина Соколова','ekaterina@example.com','+7-999-111-22-33','Москва, Мебельная ул., 3','2024-01-01T00:00:00Z');");

            migrationBuilder.Sql(@"INSERT INTO ""Furniture"" (""Id"",""Name"",""Description"",""Price"",""Stock"",""RoomId"",""PhotoUrl"",""AddedOn"") VALUES
(1,'Диван «Comfort Pro» 3-местный','Просторный угловой диван с мягкими подлокотниками. Наполнитель — независимые пружины и ППУ, обивка — микровелюр.',89900.00,7,1,'https://placehold.co/300x300/0a1514/2dd4bf?text=Sofa','2024-01-01T00:00:00Z'),
(2,'Журнальный стол «Loft Oak»','Столешница из состаренного дуба на металлических ножках-шпильках. Лаконичный индустриальный стиль.',15900.00,22,1,'https://placehold.co/300x300/0f1a18/34d399?text=Table','2024-01-01T00:00:00Z'),
(3,'Кровать «Scandic 160»','Кровать с подъёмным механизмом и вместительным бельевым ящиком. Изголовье с мягкой обивкой.',54900.00,11,2,'https://placehold.co/300x300/0a1514/5eead4?text=Bed','2024-01-01T00:00:00Z'),
(4,'Шкаф-купе «SlideSpace 180»','Трёхдверный шкаф-купе с зеркальными фасадами и внутренней штангой. Встроенная подсветка по периметру.',78000.00,6,2,'https://placehold.co/300x300/0f2220/2dd4bf?text=Wardrobe','2024-01-01T00:00:00Z'),
(5,'Стол обеденный «Solid Oak» на 6 pers.','Раздвижной обеденный стол из массива дуба. Вмещает до 8 гостей в разложенном виде.',42900.00,9,3,'https://placehold.co/300x300/0a1514/6ee7b7?text=Dining','2024-01-01T00:00:00Z'),
(6,'Кухонный гарнитур «Modulo Basic»','Модульный кухонный гарнитур 2,4 м с фасадами из матовой эмали. Навесные и напольные шкафы в комплекте.',145000.00,4,3,'https://placehold.co/300x300/0f2220/34d399?text=Kitchen','2024-01-01T00:00:00Z'),
(7,'Вешалка напольная «Entree»','Стильная напольная вешалка из чёрного металла с деревянными крючками и полкой для обуви.',7900.00,35,4,'https://placehold.co/300x300/0a1514/2dd4bf?text=Hanger','2024-01-01T00:00:00Z'),
(8,'Стеллаж «GridWork 5×5»','Металлический стеллаж с регулируемыми полками из МДФ. Для кабинета или гостиной.',24900.00,14,5,'https://placehold.co/300x300/0f2220/5eead4?text=Shelf','2024-01-01T00:00:00Z');");

            migrationBuilder.Sql(@"INSERT INTO ""ItemSpecs"" (""Id"",""FurnitureId"",""Material"",""Colour"",""WeightKg"",""Dimensions"",""WarrantyMonths"") VALUES
(1,1,'Микровелюр/ППУ','Серый',85.0,'240×90×85 см',24),
(2,2,'Массив дуба/металл','Натуральный',12.0,'90×50×45 см',12),
(3,3,'ЛДСП/берёза','Белый',65.0,'163×212×80 см',24),
(4,4,'ЛДСП/зеркало','Белый глянец',72.0,'180×215×60 см',36),
(5,5,'Массив дуба','Натуральный дуб',38.0,'160×90×76 см',24),
(6,6,'ЛДСП/эмаль','Белый матовый',210.0,'240×200×60 см',12),
(7,7,'Металл/дерево','Чёрный',4.5,'50×30×165 см',12),
(8,8,'Металл/МДФ','Чёрный матовый',18.0,'90×30×180 см',24);");

            migrationBuilder.Sql(@"
SELECT setval(pg_get_serial_sequence('""Rooms""','Id'), MAX(""Id"")) FROM ""Rooms"";
SELECT setval(pg_get_serial_sequence('""Customers""','Id'), MAX(""Id"")) FROM ""Customers"";
SELECT setval(pg_get_serial_sequence('""Furniture""','Id'), MAX(""Id"")) FROM ""Furniture"";
SELECT setval(pg_get_serial_sequence('""ItemSpecs""','Id'), MAX(""Id"")) FROM ""ItemSpecs"";
");

            // Indexes
            migrationBuilder.CreateIndex(name: "IX_CartEntries_CustomerId", table: "CartEntries", column: "CustomerId");
            migrationBuilder.CreateIndex(name: "IX_CartEntries_FurnitureId", table: "CartEntries", column: "FurnitureId");
            migrationBuilder.CreateIndex(name: "IX_Customers_Email", table: "Customers", column: "Email", unique: true);
            migrationBuilder.CreateIndex(name: "IX_DealLines_DealId", table: "DealLines", column: "DealId");
            migrationBuilder.CreateIndex(name: "IX_DealLines_FurnitureId", table: "DealLines", column: "FurnitureId");
            migrationBuilder.CreateIndex(name: "IX_Deals_CustomerId", table: "Deals", column: "CustomerId");
            migrationBuilder.CreateIndex(name: "IX_Furniture_RoomId", table: "Furniture", column: "RoomId");
            migrationBuilder.CreateIndex(name: "IX_ItemSpecs_FurnitureId", table: "ItemSpecs", column: "FurnitureId", unique: true);
            migrationBuilder.CreateIndex(name: "IX_Rooms_Name", table: "Rooms", column: "Name", unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "CartEntries");
            migrationBuilder.DropTable(name: "DealLines");
            migrationBuilder.DropTable(name: "ItemSpecs");
            migrationBuilder.DropTable(name: "Deals");
            migrationBuilder.DropTable(name: "Furniture");
            migrationBuilder.DropTable(name: "Rooms");
            migrationBuilder.DropTable(name: "Customers");
        }
    }
}
