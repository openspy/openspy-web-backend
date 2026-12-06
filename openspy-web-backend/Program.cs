using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace CoreWeb
{
    public class Program
    {
        public static Task Main(string[] args)
        {
            return CreateHost(args).RunAsync();
        }
        public static IHost CreateHost(string[] args) =>
            new HostBuilder().ConfigureWebHost(webHostBuilding =>
            {
               webHostBuilding.UseStartup<Startup>();
            }).ConfigureAppConfiguration((context, config) =>
            {
                config.AddCommandLine(args);
            }).Build();
    }
}
