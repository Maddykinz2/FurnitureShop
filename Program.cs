using Blazored.Modal;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using FurnitureShop.Components;
using FurnitureShop.Data;
using FurnitureShop.Repositories;
using FurnitureShop.Services;
using FurnitureShop.Validators;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<FurnitureContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddScoped(typeof(IRepo<>), typeof(Repo<>));
builder.Services.AddScoped<IProductRepo, ProductRepo>();
builder.Services.AddScoped<IDealRepo, DealRepo>();
builder.Services.AddScoped<IFurnitureService, FurnitureService>();
builder.Services.AddScoped<IRoomService, RoomService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IDealService, DealService>();
builder.Services.AddScoped<IGuestClientService, GuestClientService>();
builder.Services.AddValidatorsFromAssemblyContaining<CheckoutFormValidator>();
builder.Services.AddBlazoredModal();
var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<FurnitureContext>();
    try { db.Database.Migrate(); }
    catch (Exception ex)
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Ошибка применения миграций мебельного магазина");
    }
}
if (!app.Environment.IsDevelopment()) { app.UseExceptionHandler("/Error", createScopeForErrors: true); app.UseHsts(); }
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();
