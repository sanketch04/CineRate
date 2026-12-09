
using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CineRate.Application.Common.Interfaces;
using Microsoft.Extensions.Caching.Distributed;

namespace CineRate.Infrastructure.Services
{
    public class RedisCacheService : ICacheService
    {
        #region Fields

        private readonly IDistributedCache _distributedCache;

        #endregion

        #region Ctor

        public RedisCacheService(IDistributedCache distributedCache)
        {
            _distributedCache = distributedCache;
        }

        #endregion

        #region Get Async

        public async Task<T?> GetAsync<T>(string key,CancellationToken cancellationToken)
        {
            var cachedData = await _distributedCache.GetStringAsync(key,cancellationToken);

            if (string.IsNullOrEmpty(cachedData))
            {
                return default;
            }

            return JsonSerializer.Deserialize<T>(cachedData);
        }

        #endregion

        #region Set Async   

        public async Task SetAsync<T>(string key,T value,TimeSpan expiration,CancellationToken cancellationToken)
        {
            var serializedData = JsonSerializer.Serialize(value);

            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expiration
            };

            await _distributedCache.SetStringAsync(key,serializedData,options,cancellationToken);
        }

        #endregion

        #region Remove Async

        public async Task RemoveAsync( string key,CancellationToken cancellationToken)
        {
            await _distributedCache.RemoveAsync(key,cancellationToken);
        }

        #endregion
    }
}
