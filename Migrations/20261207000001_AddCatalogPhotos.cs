using Microsoft.EntityFrameworkCore.Migrations;

namespace FurnitureShop.Migrations;

public partial class AddCatalogPhotos : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
                UPDATE "Furniture" SET "PhotoUrl" = '/images/catalog/comfort-pro.webp'
                WHERE "Id" = 1 AND "PhotoUrl" = 'https://placehold.co/300x300/0a1514/2dd4bf?text=Sofa';
                UPDATE "Furniture" SET "PhotoUrl" = '/images/catalog/loft-oak.webp'
                WHERE "Id" = 2 AND "PhotoUrl" = 'https://placehold.co/300x300/0f1a18/34d399?text=Table';
                UPDATE "Furniture" SET "PhotoUrl" = '/images/catalog/scandic-160.webp'
                WHERE "Id" = 3 AND "PhotoUrl" = 'https://placehold.co/300x300/0a1514/5eead4?text=Bed';
                UPDATE "Furniture" SET "PhotoUrl" = '/images/catalog/slidespace-180.webp'
                WHERE "Id" = 4 AND "PhotoUrl" = 'https://placehold.co/300x300/0f2220/2dd4bf?text=Wardrobe';
                UPDATE "Furniture" SET "PhotoUrl" = '/images/catalog/solid-oak.webp'
                WHERE "Id" = 5 AND "PhotoUrl" = 'https://placehold.co/300x300/0a1514/6ee7b7?text=Dining';
                UPDATE "Furniture" SET "PhotoUrl" = '/images/catalog/modulo-basic.webp'
                WHERE "Id" = 6 AND "PhotoUrl" = 'https://placehold.co/300x300/0f2220/34d399?text=Kitchen';
                UPDATE "Furniture" SET "PhotoUrl" = '/images/catalog/entree.webp'
                WHERE "Id" = 7 AND "PhotoUrl" = 'https://placehold.co/300x300/0a1514/2dd4bf?text=Hanger';
                UPDATE "Furniture" SET "PhotoUrl" = '/images/catalog/gridwork-5x5.webp'
                WHERE "Id" = 8 AND "PhotoUrl" = 'https://placehold.co/300x300/0f2220/5eead4?text=Shelf';
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
                UPDATE "Furniture" SET "PhotoUrl" = 'https://placehold.co/300x300/0a1514/2dd4bf?text=Sofa'
                WHERE "Id" = 1 AND "PhotoUrl" = '/images/catalog/comfort-pro.webp';
                UPDATE "Furniture" SET "PhotoUrl" = 'https://placehold.co/300x300/0f1a18/34d399?text=Table'
                WHERE "Id" = 2 AND "PhotoUrl" = '/images/catalog/loft-oak.webp';
                UPDATE "Furniture" SET "PhotoUrl" = 'https://placehold.co/300x300/0a1514/5eead4?text=Bed'
                WHERE "Id" = 3 AND "PhotoUrl" = '/images/catalog/scandic-160.webp';
                UPDATE "Furniture" SET "PhotoUrl" = 'https://placehold.co/300x300/0f2220/2dd4bf?text=Wardrobe'
                WHERE "Id" = 4 AND "PhotoUrl" = '/images/catalog/slidespace-180.webp';
                UPDATE "Furniture" SET "PhotoUrl" = 'https://placehold.co/300x300/0a1514/6ee7b7?text=Dining'
                WHERE "Id" = 5 AND "PhotoUrl" = '/images/catalog/solid-oak.webp';
                UPDATE "Furniture" SET "PhotoUrl" = 'https://placehold.co/300x300/0f2220/34d399?text=Kitchen'
                WHERE "Id" = 6 AND "PhotoUrl" = '/images/catalog/modulo-basic.webp';
                UPDATE "Furniture" SET "PhotoUrl" = 'https://placehold.co/300x300/0a1514/2dd4bf?text=Hanger'
                WHERE "Id" = 7 AND "PhotoUrl" = '/images/catalog/entree.webp';
                UPDATE "Furniture" SET "PhotoUrl" = 'https://placehold.co/300x300/0f2220/5eead4?text=Shelf'
                WHERE "Id" = 8 AND "PhotoUrl" = '/images/catalog/gridwork-5x5.webp';
            """);
    }
}
