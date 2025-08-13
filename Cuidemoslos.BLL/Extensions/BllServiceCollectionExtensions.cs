using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cuidemoslos.BLL.Contracts;
using Cuidemoslos.BLL.Managers;
using Microsoft.Extensions.DependencyInjection;

namespace Cuidemoslos.BLL.Extensions;

public static class BllServiceCollectionExtensions
{
    public static IServiceCollection AddBll(this IServiceCollection services)
    {
        services.AddScoped<IMoodManager, MoodManager>();
        return services;
    }
}

