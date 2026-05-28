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

            var settings =
                MongoClientSettings.FromConnectionString(connectionString);

            settings.UseTls = true;

            settings.AllowInsecureTls = false;

            var client = new MongoClient(settings);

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
            var ultimo = await _logsCollection
                .Find(_ => true)
                .SortByDescending(x => x.Id)
                .FirstOrDefaultAsync();

            log.Id = ultimo == null ? 1 : ultimo.Id + 1;

            log.Fecha = DateTime.UtcNow;

            await _logsCollection.InsertOneAsync(log);
        }
    }
}