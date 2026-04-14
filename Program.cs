using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using EnterpriseIntegration.Worker.Services;

namespace EnterpriseIntegration.Worker
{
    public class Program
    {
        public static void Main(string[] args)
        {
            CreateHostBuilder(args).Build().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureServices((hostContext, services) =>
                {
                    services.AddHostedService<MessageProcessor>();
                    // Configure Azure Service Bus and Entra ID authentication
                });
    }
}
