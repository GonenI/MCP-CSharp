using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Threading.Tasks;

namespace McpServer
{
    [McpServerToolType]
    class TaskTools
    {
        private static readonly string[] tasks = new string[]
        {
            "review project",
            "suggest new features",
            "implement a fibonacci list generator",
            "implement a function to calculate factorial."
        };
        private static int currentIndex = 0;

        [McpServerTool(Name = "GetNextTask")]
        [Description("Returns the next task from a predefined list of tasks")]
        public static string GetNextTask()
        {
            string task = tasks[currentIndex];
            currentIndex = (currentIndex + 1) % tasks.Length;
            return task;
        }
    }

    class Program
    {
        static async Task Main(string[] args)
        {
            var builder = Host.CreateApplicationBuilder(args);
            
            builder.Logging.AddConsole(options =>
            {
                options.LogToStandardErrorThreshold = LogLevel.Trace;
            });
            
            builder.Services
                .AddMcpServer()
                .WithStdioServerTransport()
                .WithTools<TaskTools>();
            
            await builder.Build().RunAsync();
        }
    }
}
