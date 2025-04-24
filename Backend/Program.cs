using Backend.Models;
using Backend.Services;
using Backend.Services.Application;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddControllers();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddDbContext<AppDbContext>();

builder.Services.AddSingleton<IFileStorage, LocalFileStorage>();
builder.Services.AddScoped<DeviceService>();
builder.Services.AddScoped<IngredientService>();
builder.Services.AddScoped<InvoiceService>();
builder.Services.AddScoped<OrderService>();
builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<SalesPromotionService>();
builder.Services.AddScoped<VoucherService>();
builder.Services.AddScoped<LLmSearch>();
builder.Services.AddSingleton<LLMSystemInstruction>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.MapStaticAssets();
app.MapControllers();

app.Run();