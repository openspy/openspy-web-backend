using MongoDB.Driver;

namespace CoreWeb.Database
{
    public interface ISnapShotDBContext
    {
        MongoClient GetMongoClient();
        IMongoDatabase GetDatabase();
    }
}
