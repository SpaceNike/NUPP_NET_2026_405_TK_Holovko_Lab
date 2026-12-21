using System.Reflection;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using ParcelPoint.Common.Services;
using ParcelPoint.Infrastructure.Data;
using ParcelPoint.Infrastructure.Repositories;
using ParcelPoint.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// Впровадження залежностей: контекст БД, репозиторії та CRUD сервіси
var connectionString = builder.Configuration.GetConnectionString("ParcelPoint") ?? DbPaths.DefaultConnectionString;
builder.Services.AddDbContext<ParcelPointContext>(o => o.UseSqlite(connectionString));
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped(typeof(ICrudServiceAsync<>), typeof(RepositoryCrudService<>));

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
    o.SwaggerDoc("v1", new() { Title = "ParcelPoint REST API", Version = "v1", Description = "API пункту видачі замовлень" });
    var xml = Path.Combine(AppContext.BaseDirectory, $"{Assembly.GetExecutingAssembly().GetName().Name}.xml");
    if (File.Exists(xml)) o.IncludeXmlComments(xml);
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<ParcelPointContext>().Database.MigrateAsync();
}

app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();

app.Run();
