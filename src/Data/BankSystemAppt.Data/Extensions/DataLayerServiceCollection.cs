using BankSystemAppt.Data.Configs;
using BankSystemAppt.Data.Services;
using BankSystemAppt.Data.Services.Implementation;
using Microsoft.Extensions.DependencyInjection;

namespace BankSystemAppt.Data.Extensions;
public static class DataLayerServiceCollection
{
    public static IServiceCollection AddDataLayerServices(this IServiceCollection services, string? connectionString)
    {
        // Configure database options
        services.Configure<DataBaseOptions>(opt => opt.ConnectionString = connectionString);

        // Register data layer services here
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IOperationRepository, OperationRepository>();
        return services;
    }
}
