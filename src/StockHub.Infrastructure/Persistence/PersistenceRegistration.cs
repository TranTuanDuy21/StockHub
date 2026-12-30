using Microsoft.Extensions.DependencyInjection;
using StockHub.Application.Abstractions;
using StockHub.Application.Features.Reports;
using StockHub.Infrastructure.Persistence.Repositories;

namespace StockHub.Infrastructure.Persistence;

public static class PersistenceRegistration
{
    public static IServiceCollection AddPersistence(this IServiceCollection services)
    {
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IWarehouseRepository, WarehouseRepository>();
        services.AddScoped<IReceiptRepository, ReceiptRepository>();
        services.AddScoped<IInventoryRepository, InventoryRepository>();
        services.AddScoped<IApprovalTokenRepository, ApprovalTokenRepository>();
        services.AddScoped<IUnitOfWork, EfUnitOfWork>();
        services.AddScoped<IUserDirectory, UserDirectory>();
        services.AddScoped<IReportQueries, ReportQueries>();
        services.AddSingleton(TimeProvider.System);

        return services;
    }
}
