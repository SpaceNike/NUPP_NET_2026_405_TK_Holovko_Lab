using System.Reflection;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using ParcelPoint.Common.Services;
using ParcelPoint.Infrastructure.Data;
using ParcelPoint.Infrastructure.Models;
using ParcelPoint.Infrastructure.Repositories;
using ParcelPoint.Infrastructure.Services;
using ParcelPoint.REST.Auth;

var builder = WebApplication.CreateBuilder(args);

// Впровадження залежностей: контекст БД, репозиторії та CRUD сервіси
var connectionString = builder.Configuration.GetConnectionString("ParcelPoint") ?? DbPaths.DefaultConnectionString;
builder.Services.AddDbContext<ParcelPointContext>(o => o.UseSqlite(connectionString));
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped(typeof(ICrudServiceAsync<>), typeof(RepositoryCrudService<>));

// ASP.NET Core Identity: кінцеві точки реєстрації/входу, Bearer токени, ролі
builder.Services.AddAuthorization();
builder.Services
    .AddIdentityApiEndpoints<UserModel>(o =>
    {
        o.User.RequireUniqueEmail = true;
        o.Password.RequiredLength = 8;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ParcelPointContext>();
builder.Services.Configure<Microsoft.AspNetCore.Authentication.BearerToken.BearerTokenOptions>(
    IdentityConstants.BearerScheme, o => o.BearerTokenExpiration = TimeSpan.FromHours(1));

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
    o.SwaggerDoc("v1", new OpenApiInfo { Title = "ParcelPoint REST API", Version = "v1", Description = "API пункту видачі замовлень з автентифікацією ASP.NET Core Identity" });
    var xml = Path.Combine(AppContext.BaseDirectory, $"{Assembly.GetExecutingAssembly().GetName().Name}.xml");
    if (File.Exists(xml)) o.IncludeXmlComments(xml);
    o.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        In = ParameterLocation.Header,
        Name = "Authorization",
        Description = "Токен з відповіді POST /api/auth/login"
    });
    o.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        { new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } }, Array.Empty<string>() }
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<ParcelPointContext>().Database.MigrateAsync();
    await IdentitySeeder.SeedAsync(scope.ServiceProvider, app.Configuration);
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();

// /api/auth/register, /api/auth/login, /api/auth/refresh та інші вбудовані кінцеві точки Identity
app.MapGroup("/api/auth").MapIdentityApi<UserModel>().WithTags("Auth");
app.MapControllers();
app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();

app.Run();
