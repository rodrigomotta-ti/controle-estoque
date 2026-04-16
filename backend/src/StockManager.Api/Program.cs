using System.Text.Json.Serialization;
using Serilog;
using StockManager.Api.Middleware;
using StockManager.Application.DependencyInjection;
using StockManager.Application.Validators;
using StockManager.Infrastructure.Data;
using StockManager.Infrastructure.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, configuration) =>
{
    configuration
        .ReadFrom.Configuration(context.Configuration)
        .Enrich.FromLogContext()
        .WriteTo.Console()
        .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day);
});

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();
builder.Services.AddScoped<FluentValidation.IValidator<StockManager.Application.Contracts.Auth.RegisterRequest>, RegisterRequestValidator>();
builder.Services.AddScoped<FluentValidation.IValidator<StockManager.Application.Contracts.Auth.LoginRequest>, LoginRequestValidator>();
builder.Services.AddScoped<FluentValidation.IValidator<StockManager.Application.Contracts.Products.ProductRequest>, ProductRequestValidator>();
builder.Services.AddScoped<FluentValidation.IValidator<StockManager.Application.Contracts.StockMovements.CreateStockMovementRequest>, StockMovementRequestValidator>();

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddCors(options =>
{
    options.AddPolicy("frontend", policy =>
    {
        if (builder.Environment.IsDevelopment())
        {
            policy
                .SetIsOriginAllowed(static origin =>
                {
                    if (string.IsNullOrWhiteSpace(origin)) return false;
                    try
                    {
                        var uri = new Uri(origin);
                        return uri.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase)
                            || uri.Host.Equals("127.0.0.1", StringComparison.OrdinalIgnoreCase);
                    }
                    catch
                    {
                        return false;
                    }
                })
                .AllowAnyHeader()
                .AllowAnyMethod();
        }
        else
        {
            policy
                .WithOrigins("http://localhost:5173")
                .AllowAnyHeader()
                .AllowAnyMethod();
        }
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSerilogRequestLogging();
app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("frontend");
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

await DbSeeder.SeedAsync(app.Services);

app.Run();
