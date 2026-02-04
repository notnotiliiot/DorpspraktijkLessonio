namespace Infrastructure;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Persistence;
using Application.Abstractions;
using Infrastructure.Repositories.Lessons;
using Infrastructure.Repositories.Clients;
using Infrastructure.Repositories.MembershipCards;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<LessonioDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<ILessonRepository, LessonRepository>();
        services.AddScoped<ILessonRegistrationRepository, LessonRegistrationRepository>();
        services.AddScoped<IClientRepository, ClientRepository>();
        services.AddScoped<IMembershipCardRepository, MembershipCardRepository>();

        // Register Mollie payment service
        services.AddScoped<Infrastructure.Payments.IPaymentService, Infrastructure.Payments.MolliePaymentService>();

        return services;
    }
}
