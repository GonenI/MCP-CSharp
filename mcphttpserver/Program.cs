using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;
using System;
using System.ComponentModel;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace McpHttpServer
{
    [McpServerToolType]
    class TimeTools
    {
        [McpServerTool(Name = "GetLocalTime")]
        [Description("Returns the current local time")]
        public static string GetLocalTime()
        {
            return DateTime.Now.ToString("HH:mm:ss");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Logging.AddConsole(options =>
            {
                options.LogToStandardErrorThreshold = LogLevel.Information;
            });

            builder.Services
                .AddMcpServer()
                .WithHttpTransport()
                .WithTools<TimeTools>();

            var app = builder.Build();

            app.UseHttpsRedirection();
            app.MapMcp();

            app.Run();
        }
    }
}
