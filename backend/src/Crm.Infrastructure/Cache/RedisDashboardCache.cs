using System.Text.Json;
using Crm.Application.Abstractions;
using StackExchange.Redis;

namespace Crm.Infrastructure.Cache;

public sealed class RedisDashboardCache(IConnectionMultiplexer connectionMultiplexer) : IDashboardCache
{
    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken)
    {
        var value = await connectionMultiplexer.GetDatabase().StringGetAsync(key);
        return value.HasValue ? JsonSerializer.Deserialize<T>((string)value!) : default;
    }

    public Task SetAsync<T>(string key, T value, TimeSpan ttl, CancellationToken cancellationToken)
    {
        var json = JsonSerializer.Serialize(value);
        return connectionMultiplexer.GetDatabase().StringSetAsync(key, json, ttl);
    }
}
