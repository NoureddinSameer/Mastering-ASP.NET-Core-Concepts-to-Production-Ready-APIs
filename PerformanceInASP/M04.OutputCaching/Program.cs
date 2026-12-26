using M04.OutputCaching.Data;
using M04.OutputCaching.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddOutputCache();

builder.Services.AddMemoryCache(options => options.SizeLimit = 100);

builder.Services.AddScoped<IProductService, ProductService>();

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlite("Data Source = app.db");
});

var app = builder.Build();

app.UseOutputCache();

app.MapControllers();


app.Run();