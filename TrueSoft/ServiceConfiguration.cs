using Microsoft.Extensions.DependencyInjection;
using TrueSoft.Services;

namespace TrueSoft;

public static class ServiceConfiguration
{
    public static IServiceProvider ConfigureServices()
    {
        var services = new ServiceCollection();

        // Connection string for LocalDB
        var connectionString = @"Server=(localdb)\mssqllocaldb;Database=TrueSoftDB;Integrated Security=true;TrustServerCertificate=True;";

        // Register database initializer
        services.AddSingleton(new DatabaseInitializer(connectionString));

        // Register repositories
        services.AddTransient<IProductRepository>(provider => 
            new ProductRepository(connectionString));

        // Register services
        services.AddTransient<IProductService, ProductService>();

        // Register views
        services.AddTransient<IProductListView, ProductListForm>();

        // Register controllers
        services.AddTransient<ProductController>();

        return services.BuildServiceProvider();
    }
}
