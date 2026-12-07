namespace Constellation.Infrastructure.ExternalServices.Teams;

using Application.Interfaces.Configuration;
using Application.Interfaces.Services;
using Constellation.Application.Interfaces.Gateways;
using Constellation.Application.Interfaces.Gateways.TeamsGateway;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Services;
using System.Net;

public static class TeamsServicesRegistration
{
    public static IServiceCollection AddTeamsExternalService(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<TeamsGatewayConfiguration>();
        services.Configure<TeamsGatewayConfiguration>(configuration.GetSection(TeamsGatewayConfiguration.Section));

        services.AddScoped<ITeamsGateway, Gateway>();

        return services;
    }

    public static IServiceCollection AddTeamsNotificationsService(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpClient<ITeamsNotificationsGateway, NotificationGateway>(client =>
                client.Timeout = TimeSpan.FromSeconds(30))
            .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler()
            {
                CookieContainer = new CookieContainer(), 
                UseProxy = true, 
                Proxy = WebRequest.DefaultWebProxy
            });

        services.AddOptions<TeamsNotificationGatewayConfiguration>();
        services.Configure<TeamsNotificationGatewayConfiguration>(
            configuration.GetSection(TeamsNotificationGatewayConfiguration.Section));

        //services.AddScoped<ITeamsNotificationsGateway, NotificationGateway>();
        services.AddScoped<ITeamsNotificationService, TeamsNotificationService>();

        return services;
    }
}
