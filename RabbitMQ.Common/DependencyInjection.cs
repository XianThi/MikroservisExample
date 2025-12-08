using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RabbitMQ.Common.Configuration;
using RabbitMQ.Common.Publishers;
using System;
namespace RabbitMQ.Common
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddRabbitMQCommon(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // 1. Settings sınıfını oluştur ve bind et
            var settings = new RabbitMQSettings();
            configuration.GetSection("RabbitMQ").Bind(settings);

            // 2. Settings'i singleton olarak kaydet
            services.AddSingleton(settings);

            // 3. Publisher'ı ekle
            services.AddSingleton<IEventPublisher, RabbitMQEventPublisher>();

            return services;
        }
    }
}
