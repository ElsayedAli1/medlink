using System.Reflection;
using MedLink.Application.Interfaces.Services;
using MedLink.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace MedLink.Application.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddAutoMapper(cfg => { }, Assembly.GetExecutingAssembly());

        services.AddScoped<IHospitalService, HospitalService>();

        return services;
    }
}