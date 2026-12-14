using CustomCodeFramework.Core.Abstractions;
using Dhole.Agent.Infrastructure.DependencyInjection;
using Dhole.Agent.Infrastructure.Time;
using Dhole.Agent.Workers.DependencyInjection;
using Dhole.Agent.Application.DependencyInjection;
using Dhole.Agent.Persistence.DependencyInjection;

// A stand-alone, non-hosted mode for the isolated standby browser only.
// Do not start scheduled jobs, queue consumers or application services here.
if (args.Length == 1 && args[0] == "--standby-account-inspect")
{
    Environment.ExitCode = await Dhole.Agent.Workers.StandbyAccountInspector.RunAsync();
    return;
}

var contentRoot = Path.Combine(Directory.GetCurrentDirectory(), "src", "Dhole.Agent.Workers");
if (!Directory.Exists(contentRoot))
{
    contentRoot = Directory.GetCurrentDirectory();
}

var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
{
    Args = args,
    ContentRootPath = contentRoot
});

builder.Configuration.Sources.Clear();
builder.Configuration
    .SetBasePath(contentRoot)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile("appsettings.Development.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

builder.Services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();
builder.Services.AddApplication();
builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddAgentWorker(builder.Configuration);

Dhole.WorkerHealth.WorkerReadiness.Install(builder.Services, "agent-workers");
Dhole.WorkerHealth.OutboxReadiness.Install(builder.Services, builder.Configuration);
Dhole.WorkerHealth.StreamReadiness.Install(builder.Services, builder.Configuration);
Dhole.WorkerHealth.WorkerReadiness.Require("queue-dispatch",
    builder.Configuration.GetValue("AgentQueue:ConcurrentDispatcherEnabled", false) ? 180 : 3600);
if (builder.Configuration.GetValue("Workers:Enabled", true))
    Dhole.WorkerHealth.WorkerReadiness.Require("schedule-dispatch",
        Math.Clamp(Math.Clamp(builder.Configuration.GetValue("Workers:Schedule:IntervalSeconds", 30), 1, 600) * 6, 120, 3600));
var host = builder.Build();
Console.WriteLine($"AGENT_WORKER_HOST_STARTING utc={DateTime.UtcNow:O}");
await host.RunAsync();
