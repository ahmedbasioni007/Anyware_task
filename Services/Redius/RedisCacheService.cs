using StackExchange.Redis;
using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace Anyware_Task.Services.Redius
{
    public class RedisCacheService : ICacheService
    {
        private readonly IDatabase _db;
        private readonly ILogger<RedisCacheService> _logger;

        public RedisCacheService(IConnectionMultiplexer redis, ILogger<RedisCacheService> logger)
        {
            _db = redis.GetDatabase();
            _logger = logger;
        }

        public async Task<T?> GetAsync<T>(string key)
        {
            _logger.LogInformation("Getting key {Key} from Redis", key);

            var data = await _db.StringGetAsync(key);
            if (data.IsNullOrEmpty)
            {
                _logger.LogInformation("Key {Key} not found in Redis", key);
                return default;
            }

            var value = JsonSerializer.Deserialize<T>(data.ToString());
            _logger.LogInformation("Key {Key} retrieved successfully", key);
            return value;
        }

        public async Task SetAsync<T>(string key, T value, TimeSpan? ttl = null)
        {
            _logger.LogInformation("Setting key {Key} in Redis", key);
            var json = JsonSerializer.Serialize(value);

            if (ttl.HasValue)
            {
                await _db.StringSetAsync(key, json, ttl.Value);
            }
            else
            {
                await _db.StringSetAsync(key, json);
            }

            _logger.LogInformation("Key {Key} set successfully", key);
        }

        public async Task RemoveAsync(string key)
        {
            _logger.LogInformation("Removing key {Key} from Redis", key);
            await _db.KeyDeleteAsync(key);
            _logger.LogInformation("Key {Key} removed successfully", key);
        }
    }
}
