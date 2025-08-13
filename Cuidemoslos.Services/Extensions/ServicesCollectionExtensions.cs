using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cuidemoslos.Services.Abstractions;
using Cuidemoslos.Services.Implementations;
using Microsoft.Extensions.DependencyInjection;

namespace Cuidemoslos.Services.Extensions;

public static class ServicesCollectionExtensions
{
    public static IServiceCollection AddCrossCutting(this IServiceCollection services)
    {
        services.AddSingleton<IClock, SystemClock>();
        services.AddScoped<INotificationService, NullNotificationService>();
        return services;
    }
}

