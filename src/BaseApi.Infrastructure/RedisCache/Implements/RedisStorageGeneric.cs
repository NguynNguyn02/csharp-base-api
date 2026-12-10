using BaseApi.Infrastructure.RedisCache.Interfaces;
using BaseApi.Infrastructure.RedisCache.Implements;

namespace BaseApi.Infrastructure.RedisCache.Implements;

public class RedisStorage<TRedisConfig> : RedisStorage, IRedisStorage<TRedisConfig>
    where TRedisConfig : IRedisConfig
{

    public RedisStorage(RedisConnection<TRedisConfig> redisConnection)
        : base(redisConnection.WriteConnection, redisConnection.ReadConnection)
    {
        Config = redisConnection.RedisConfig;
    }

    public TRedisConfig Config { get; set; }
}
