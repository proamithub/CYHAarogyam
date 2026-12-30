using CYHAarogyam.Core.Common;
using CYHAarogyam.Core.Interfaces.Services;
using CYHAarogyam.Services.Fallback;
using CYHAarogyam.Services.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CYHAarogyam.Services;

/// <summary>
/// Registers shared business services consumed by Web and API projects.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services,
        DataResilienceSettings? resilienceSettings = null,
        AdminDemoSettings? adminDemoSettings = null)
    {
        services.AddSingleton(resilienceSettings ?? new DataResilienceSettings());
        services.AddSingleton(adminDemoSettings ?? new AdminDemoSettings());
        services.AddScoped<FallbackRunner>();

        services.AddScoped<ISystemHealthService, SystemHealthService>();
        services.AddScoped<IHomeService, HomeService>();
        services.AddScoped<ITherapyService, TherapyService>();
        services.AddScoped<ITreatmentService, TreatmentService>();
        services.AddScoped<IDoctorService, DoctorService>();
        services.AddScoped<IBlogService, BlogService>();
        services.AddScoped<ITestimonialService, TestimonialService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IConsultationService, ConsultationService>();
        services.AddScoped<ISearchService, SearchService>();
        services.AddScoped<IAdminAuthService, AdminAuthService>();
        services.AddScoped<IAdminService, AdminService>();

        return services;
    }
}
