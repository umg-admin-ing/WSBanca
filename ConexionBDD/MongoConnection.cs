using MongoDB.Driver;

namespace WebServiceBanca.ConexionBDD
{
    public class MongoConnection
    {
        private static readonly string connectionString =
            "mongodb://apibanca:e5R_u9wlMTrOlrcU1iPqdOneU10f6ULPe3NU7UywOHjrQbys@f652bfea-a97f-4666-a8e1-1b4b4f74b191.nam5.firestore.goog:443/?loadBalanced=true&tls=true&authMechanism=SCRAM-SHA-256&retryWrites=false";

        private static readonly string databaseName = "default";

        private static MongoClient client =
            new MongoClient(connectionString);

        public static IMongoDatabase GetDatabase()
        {
            return client.GetDatabase(databaseName);
        }
    }
}