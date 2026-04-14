using StackExchange.Redis;
using System;
using System.Text.Encodings.Web;


namespace UserManagementService.Services
{
    // Handles all Redis Operations
    public interface IRedisService
    {
        string Get(string key);
        void Set(string key, string value, TimeSpan? expiry = null);
        void Delete(string key);
        // check if the key exist
        bool Exists(string key);
    }
    
    public class RedisService : IRedisService
    {
        private readonly IDatabase _db;
        public RedisService(string connectionString = "localhost:6379")
        {
            // connect to Redis
            var redis = ConnectionMultiplexer.Connect($"{connectionString}");
            _db = redis.GetDatabase();
        }
        public string Get(string key)
        {
            var value = _db.StringGet(key);
            return value.IsNullOrEmpty ? null : value.ToString();
        }
      public void Set(string key, string value, TimeSpan? expiry = null)
{
        if (expiry.HasValue)
        {
        _db.StringSet(key, value, expiry.Value);
        }
        else
        {
        _db.StringSet(key, value);
        }
}
        public void Delete(string key)
        {
            _db.KeyDelete(key);
        }
        public bool Exists(string key)
        {
            return _db.KeyExists(key);
        }
    }
}
