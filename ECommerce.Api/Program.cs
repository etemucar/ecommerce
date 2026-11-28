using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Serialization;
using ECommerce.Core;
using ECommerce.Core.Data;
using ECommerce.Api.Middleware;
using ECommerce.Api.Extensions;
using ECommerce.Data;
using ECommerce.Core.Services;
using ECommerce.Data.Services;
using MediatR;
using Ecommerce.Service.Behaviors;


var builder = WebApplication.CreateBuilder(args);

// 1. Autofac yerine Microsoft DI kullanıyoruz (2025 standardı)
builder.Host.UseServiceProviderFactory(new DefaultServiceProviderFactory());

// 2. Connection String – standart yol
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                       ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");


builder.Services.AddDbContext<ECommerceDbContext>(options =>
    options.UseNpgsql(connectionString,
        npgsqlOptions => npgsqlOptions
            .MigrationsAssembly("ECommerce.Data")
            .MigrationsHistoryTable("__EFMigrationsHistory"))
            .UseSnakeCaseNamingConvention());            ;


builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssemblyContaining<Program>();
    cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(TransactionalBehavior<,>));
});


// 4. AutoMapper (iki profile’ımız var)
builder.Services.AddAutoMapper(typeof(ECommerce.Service.Mapper.ECommerceMapperProfile));
builder.Services.AddAutoMapper(typeof(ECommerce.Api.Mapping.ApiMappingProfile));

builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));

builder.Services.AddApplicationServices();

// 6. Mevcut servis kayıtların (Cors, Controllers, Swagger vs.)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

builder.Services.AddControllers()
    .AddNewtonsoftJson(options =>
        options.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver());

builder.Services.AddHttpContextAccessor();
builder.Services.AddMemoryCache();
builder.Services.AddAuthentication(/* mevcut JWT ayarların aynen kalır */);
builder.Services.AddSwaggerGen(/* mevcut Swagger ayarların aynen kalır */);

var app = builder.Build();

// Pipeline (Startup.cs’teki Configure aynen taşınıyor)
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "ECommerce API"); // <-- BU SATIRI DÜZELT!
    c.RoutePrefix = "swagger"; // veya string.Empty eğer kök olsun istiyorsan
});

app.UseWhen(context => context.Request.Path.StartsWithSegments("/api"), appBuilder =>
{
    appBuilder.UseMiddleware<OrganizationMiddleware>();
});

app.Run();