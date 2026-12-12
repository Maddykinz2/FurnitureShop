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
var dbDirectory = Path.Combine(builder.Environment.ContentRootPath, "App_Data");
Directory.CreateDirectory(dbDirectory);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ??  $"Data Source={Path.Combine(dbDirectory, "furnitureshop.db")};Foreign Keys=True";
builder.Services.AddDbContext<FurnitureContext>(options => options.UseSqlite(connectionString));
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
    db.Database.EnsureCreated();
}
if (!app.Environment.IsDevelopment()) { app.UseExceptionHandler("/Error", createScopeForErrors: true); app.UseHsts(); }

app.UseStaticFiles();
app.UseAntiforgery();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();
