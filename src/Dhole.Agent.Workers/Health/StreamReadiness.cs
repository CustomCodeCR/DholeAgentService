// Generated from DholeSystem/scaffolds/worker-health/StreamReadiness.cs (contract v1).
using CustomCodeFramework.Redis.Streams.Abstractions;
using CustomCodeFramework.Redis.Streams.Consuming;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Dhole.WorkerHealth;

internal sealed class StreamReadiness(IRedisStreamConsumer inner) : IRedisStreamConsumer
{
    public static void Install(IServiceCollection services, IConfiguration config)
    {
        const string prefix = "Redis:Streams:Consumer:";
        if (!config.GetValue(prefix + "Enabled", true)) return;
        var interval = Math.Clamp(config.GetValue(prefix + "PollingIntervalSeconds", 5), 1, 600);
        WorkerReadiness.Require("redis-stream", Math.Clamp(interval * 6, 120, 3600));
        WorkerReadiness.DecorateScoped<IRedisStreamConsumer>(services, consumer => new StreamReadiness(consumer));
    }
    public Task<RedisStreamConsumerResult> ConsumeAsync(RedisStreamConsumerContext context, CancellationToken cancellationToken = default)
        => WorkerReadiness.ObserveAsync("redis-stream", () => inner.ConsumeAsync(context, cancellationToken),
            result => result.FailedCount == 0, cancellationToken);
}
