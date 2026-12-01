using Catalog.Application.Abstractions.Features;
using Catalog.Application.Features.Events.Queries.GetEvent;
using Microsoft.Extensions.DependencyInjection;

namespace Catalog.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        //Register Query Handlers
        services.AddScoped<IQueryHandler<GetEventQuery, List<EventSummeryDto>>, GetEventHandler>();
        
        //Register Command Handlers
        
        return services;
    }
}