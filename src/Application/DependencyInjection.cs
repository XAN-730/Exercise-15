using Microsoft.Extensions.DependencyInjection;
using UTMMRKT.Core.Repositories;
using UTMMRKT.Core.UseCases;
using UTMMRKT.Infrastructure.Repositories;
using UTMMRKT.Infrastructure.Data;

namespace UTMMRKT.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services, string connectionString)
    {
        // Infraestructura base
        services.AddScoped<IDbConnectionFactory>(_ => 
            new SqlConnectionFactory(connectionString));

        // Repositorios
        services.AddScoped<IProductRepository,  ProductRepositoryImpl>();
        services.AddScoped<ISaleRepository,     SaleRepositoryImpl>();
        services.AddScoped<ICustomerRepository, CustomerRepositoryImpl>();

        // Product Use Cases
        services.AddScoped<IGetAllProductsUseCase,    GetAllProductsUseCaseImpl>();
        services.AddScoped<IGetProductByIdUseCase,    GetProductByIdUseCaseImpl>();
        services.AddScoped<IFindProductsUseCase,      FindProductsUseCaseImpl>();
        services.AddScoped<ICreateProductUseCase,     CreateProductUseCaseImpl>();
        services.AddScoped<IUpdateProductUseCase,     UpdateProductUseCaseImpl>();
        services.AddScoped<IUpdateProductStockUseCase,UpdateProductStockUseCaseImpl>();
        services.AddScoped<ILowStockAlertUseCase,     LowStockAlertUseCaseImpl>();

        // Customer Use Cases
        services.AddScoped<IRegisterCustomerUseCase,  CreateCustomerUseCaseImpl>();
        services.AddScoped<IFetchAllCustomersUseCase, GetAllCustomersUseCaseImpl>();
        services.AddScoped<IFetchCustomerByIdUseCase, GetByIdCustomerUseCaseImpl>();

        // Sale Use Cases
        services.AddScoped<IFetchAllSalesUseCase,     FetchAllSalesUseCaseImpl>();
        services.AddScoped<IFetchSaleByIdUseCase,     FetchSaleByIdUseCaseImpl>();
        services.AddScoped<IFetchSalesByFilterUseCase,FetchSalesByFilterUseCaseImpl>();
        services.AddScoped<ICreateSaleUseCase,        CreateSaleUseCaseImpl>();
        services.AddScoped<IUpdateSaleStatusUseCase,  UpdateSaleStatusUseCaseImpl>();

        return services;
    }
}