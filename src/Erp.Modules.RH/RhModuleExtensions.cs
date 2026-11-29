using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Routing;

namespace Erp.Modules.RH;

public static class RhModuleExtensions
{
    public static IServiceCollection AddRhModule(this IServiceCollection services)
    {
        // Ici on enregistrera les services du module RH (DbContext, Repositories, Services)
        // Exemple (plus tard) : services.AddScoped<IEmployeService, EmployeService>();
        return services;
    }

    public static IEndpointRouteBuilder MapRhEndpoints(this IEndpointRouteBuilder endpoints)
    {
        // Ici on mappera les endpoints du module RH
        // Exemple (plus tard) : endpoints.MapGroup("/api/rh/employes").WithTags("RH");
        return endpoints;
    }
}