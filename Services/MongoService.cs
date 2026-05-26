using MongoDB.Driver;
using WebServicesBanca.Models;

namespace WebServicesBanca.Services
{
    public class MongoService
    {
        private readonly IMongoCollection<LogEntry> _logsCollection;

        public MongoService(IConfiguration configuration)
        {
            var connectionString =
                configuration["MongoDB:ConnectionString"];

            var mongoClientSettings =
                MongoClientSettings.FromConnectionString(connectionString);

            mongoClientSettings.ServerApi =
                new ServerApi(ServerApiVersion.V1);

            mongoClientSettings.UseTls = true;

            mongoClientSettings.ConnectTimeout =
                TimeSpan.FromSeconds(30);

            mongoClientSettings.SocketTimeout =
                TimeSpan.FromSeconds(30);

            var client = new MongoClient(mongoClientSettings);

            var database = client.GetDatabase(
                configuration["MongoDB:DatabaseName"]);

            _logsCollection = database.GetCollection<LogEntry>(
                configuration["MongoDB:LogsCollection"]);
        }

        public async Task<List<LogEntry>> GetLogsAsync()
        {
            return await _logsCollection
                .Find(_ => true)
                .ToListAsync();
        }

        public async Task CreateLogAsync(LogEntry log)
        {
            var lastLog = await _logsCollection
                .Find(_ => true)
                .SortByDescending(x => x.Id)
                .FirstOrDefaultAsync();

            log.Id = lastLog == null ? 1 : lastLog.Id + 1;

            log.Fecha = DateTime.UtcNow;

            await _logsCollection.InsertOneAsync(log);
        }
    }
}