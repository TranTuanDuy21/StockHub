using StockHub.API.Auth;
using StockHub.Infrastructure;
using StockHub.Infrastructure.Identity;
using StockHub.Infrastructure.Persistence;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddIdentitySecurity();
builder.Services.AddStockHubAuth(builder.Configuration);
var app = builder.Build();

// Chạy seed rồi thoát: dotnet run ... -- --seed (chỉ Development).
if (app.Environment.IsDevelopment() && args.Contains("--seed"))
{
    await using var scope = app.Services.CreateAsyncScope();
    await StockHubSeeder.SeedAsync(scope.ServiceProvider);
    await DemoAccountSeeder.SeedAsync(scope.ServiceProvider);
    Console.WriteLine("Seed completed.");
    return;
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "StockHub API v1"
        );
    });
}

app.UseHttpsRedirection();

app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

if (app.Environment.IsDevelopment())
{
    app.MapGet("/api/health/database",
        async (
            StockHubDbContext dbContext,
            CancellationToken cancellationToken) =>
        {
            var canConnect = await dbContext.Database
                .CanConnectAsync(cancellationToken);

            if (canConnect)
            {
                return Results.Ok(new
                {
                    status = "Healthy",
                    database = "Connected"
                });
            }

            return Results.Json(new
            {
                status = "Unhealthy",
                database = "Disconnected"
            }, statusCode: 503);
        });
}
app.Run();
