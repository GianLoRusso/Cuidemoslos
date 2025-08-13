using Cuidemoslos.DAL.Context;
using Cuidemoslos.DAL.Repositories.EfCore;
using Cuidemoslos.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Cuidemoslos.DAL.Extensions;

public static class DalServiceCollectionExtensions
{
    public static IServiceCollection AddDal(this IServiceCollection services, IConfiguration cfg)
    {
        services.AddDbContext<AppDbContext>(opt =>
            opt.UseSqlServer(cfg.GetConnectionString("SqlServer")));

        services.AddScoped<IPacienteRepository, PacienteRepository>();
        services.AddScoped<IEstadoEmocionalRepository, EstadoEmocionalRepository>();
        return services;
    }
}

