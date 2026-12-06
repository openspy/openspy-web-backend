using StackExchange.Redis;

namespace CoreWeb.Database
{
    public interface IRedisDBContext
    {
        IDatabase GetDatabase();
    }
}
