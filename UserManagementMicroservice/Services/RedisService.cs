// using StackExchange.Redis;
// using System;

// namespace UserManagementService.Services
// {
//     public interface IRedisService
//     {
//         string Get(string key);
//         void Set(string key, string value, TimeSpan? expiry = null);
//         void Delete(string key);
//         bool Exists(string key);
//     }
    
//     public class RedisService : IRedisService
//     {
//         private readonly IDatabase _db;

//         public RedisService(string connectionString = "localhost:6379")
//         {
//             var options = ConfigurationOptions.Parse(connectionString);
//             var connection = ConnectionMultiplexer.Connect(options);
//             _db = connection.GetDatabase();
//         }

//         public string Get(string key)
//         {
//             var value = _db.StringGet(key);
//             return value.IsNullOrEmpty ? null : value.ToString();
//         }

//         public void Set(string key, string value, TimeSpan? expiry = null)
//         {
//             if (expiry.HasValue)
//             {
//                 _db.StringSet(key, value, expiry.Value);
//             }
//             else
//             {
//                 _db.StringSet(key, value);
//             }
//         }

//         public void Delete(string key)
//         {
//             _db.KeyDelete(key);
//         }

//         public bool Exists(string key)
//         {
//             return _db.KeyExists(key);
//         }
//     }
// }

using StackExchange.Redis;
using System;

namespace UserManagementService.Services
{
    public interface IRedisService
    {
        string Get(string key);
        void Set(string key, string value, TimeSpan? expiry = null);
        void Delete(string key);
        bool Exists(string key);
    }
    
    public class RedisService : IRedisService
    {
        private readonly IDatabase _db;
        private static IConnectionMultiplexer _connection;

        public RedisService(string connectionString = "localhost:6379")
        {
            if (_connection == null)
            {
                var options = ConfigurationOptions.Parse(connectionString);
                _connection = ConnectionMultiplexer.Connect(options);
            }
            _db = _connection.GetDatabase();
        }

        public string Get(string key)
        {
            try
            {
                var value = _db.StringGet(key);
                Console.WriteLine($"[REDIS] GET {key} = {(value.IsNullOrEmpty ? "null" : value.ToString())}");
                return value.IsNullOrEmpty ? null : value.ToString();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[REDIS ERROR] Get failed: {ex.Message}");
                return null;
            }
        }

        public void Set(string key, string value, TimeSpan? expiry = null)
        {
            try
            {
                if (expiry.HasValue)
                {
                    _db.StringSet(key, value, expiry.Value);
                    Console.WriteLine($"[REDIS] SET {key} = {value} (expires in {expiry.Value.TotalSeconds}s)");
                }
                else
                {
                    _db.StringSet(key, value);
                    Console.WriteLine($"[REDIS] SET {key} = {value}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[REDIS ERROR] Set failed: {ex.Message}");
            }
        }

        public void Delete(string key)
        {
            try
            {
                _db.KeyDelete(key);
                Console.WriteLine($"[REDIS] DELETE {key}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[REDIS ERROR] Delete failed: {ex.Message}");
            }
        }

        public bool Exists(string key)
        {
            try
            {
                var exists = _db.KeyExists(key);
                Console.WriteLine($"[REDIS] EXISTS {key} = {exists}");
                return exists;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[REDIS ERROR] Exists failed: {ex.Message}");
                return false;
            }
        }
    }
}