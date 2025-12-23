using BankSystemAppt.Data.Extensions;
using BankSytemAppt.Business.Services;
using BankSytemAppt.Business.Services.Implementation;
using Microsoft.Extensions.DependencyInjection;

namespace BankSytemAppt.Business.Extensions;

public static class BusinessLayerServiceCollection
{
    public static IServiceCollection AddBusinessLayerServices(this IServiceCollection services, string? connectionString)
    {
        services.AddDataLayerServices(connectionString);

        // Register business layer services here
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IBankService, BankService>();
        return services;
    }
}
