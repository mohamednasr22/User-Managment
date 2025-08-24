using Microsoft.Extensions.DependencyInjection;
using User.Application.User;

namespace User.Application.DependencyInjection;

public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Register application services
        services.AddScoped<IStaffUserService, StaffUserService>();
        services.AddScoped<IDepartmentService, DepartmentService>();
        services.AddScoped<IJobService, JobService>();
        services.AddScoped<ISpecialityService, SpecialityService>();
        services.AddScoped<IDegreeService, DegreeService>();

        return services;
    }
}
