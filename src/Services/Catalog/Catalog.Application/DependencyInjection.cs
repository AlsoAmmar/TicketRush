using Catalog.Application.Features.Events.Queries.GetEvent;
using Microsoft.Extensions.DependencyInjection;

namespace Catalog.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        //Register Query Handlers
        services.AddScoped<GetEventHandler>();
        
        //Register Command Handlers
        
        return services;
    }
}