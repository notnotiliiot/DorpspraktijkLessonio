namespace Application;

using Microsoft.Extensions.DependencyInjection;
using Application.Services.Clients;
using Application.Services.Lessons;
using Application.Services.MembershipCards;
using Application.Services.Admin;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IClientService, ClientService>();
        services.AddScoped<ILessonService, LessonService>();
        services.AddScoped<IMembershipCardService, MembershipCardService>();

        services.AddScoped<IAuditService, AuditService>();
        services.AddScoped<Application.Services.Auth.IAuthService, Application.Services.Auth.AuthService>();
        return services;
    }
}
