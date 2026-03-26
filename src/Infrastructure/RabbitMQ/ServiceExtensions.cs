namespace EasyJet.Infrastructure.RabbitMQ;

using EasyJet.Infrastructure.RabbitMQ.Consumers;
using EasyJet.Infrastructure.RabbitMQ.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

internal static class ServiceExtensions
{
    public static void AddRabbitMQ(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration["RabbitMQ:ConnectionString"]!;
        services.AddEasyNetQ(connectionString);
        services.AddSingleton<OrderCreatedQueueConsumer>();
        services.AddSingleton<OrderCreatedTopicConsumer>();
        services.AddHostedService<AutoSubscriberService>();
    }
}
