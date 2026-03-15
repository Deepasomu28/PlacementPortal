using Microsoft.AspNetCore.Hosting;

namespace naariBazaar
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = CreateHostBuilder(args);
            //builder.UseEnvironment("Qc");
            builder.Build().Run();
        }
        private static void AddMultipleJsonFiles(IConfigurationBuilder configurationBuilder)
        {
            string path = Directory.GetCurrentDirectory() + "/Configurations/";
            string[] files = Directory.GetFiles(path, "*.json");
            foreach (var item in files)
            {
                configurationBuilder.AddJsonFile(item);
            }
        }
        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
            .ConfigureAppConfiguration((context, config) =>
            {
                AddMultipleJsonFiles(config);
                config.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);
                config.Build();

            }).ConfigureWebHostDefaults(webBuilder =>
            {
                webBuilder.UseStartup<Startup>();
            });
    }
}
