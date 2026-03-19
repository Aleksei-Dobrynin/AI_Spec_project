using Microsoft.Extensions.Configuration;
using Serilog;

namespace ArchiCRM.Infrastructure.Monitoring;

public static class SerilogConfig
{
    public static void Configure(IConfiguration configuration)
    {
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .Enrich.WithProperty("Application", "ArchiCRM")
            .WriteTo.Console()
            .CreateLogger();
    }
}
