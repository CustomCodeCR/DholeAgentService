// Generated from DholeSystem/scaffolds/worker-health/OutboxReadiness.cs (contract v1).
using CustomCodeFramework.Messaging.Outbox.Processing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Dhole.WorkerHealth;

internal sealed class OutboxReadiness(IOutboxProcessor inner) : IOutboxProcessor
{
    public static void Install(IServiceCollection services, IConfiguration config)
    {
        const string prefix = "Messaging:Outbox:BackgroundService:";
        if (!config.GetValue(prefix + "Enabled", true)) return;
        var interval = Math.Clamp(config.GetValue(prefix + "PollingIntervalSeconds", 10), 1, 600);
        WorkerReadiness.Require("outbox", Math.Clamp(interval * 6, 120, 3600));
        WorkerReadiness.DecorateScoped<IOutboxProcessor>(services, processor => new OutboxReadiness(processor));
    }
    public Task<OutboxProcessingResult> ProcessAsync(int batchSize, CancellationToken cancellationToken = default)
        => WorkerReadiness.ObserveAsync("outbox", () => inner.ProcessAsync(batchSize, cancellationToken),
            result => result.FailedCount == 0, cancellationToken);
}
