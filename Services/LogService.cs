using MongoDB.Driver;
using System;
using System.Collections.Generic;
using WebServiceBanca.ConexionBDD;
using WebServiceBanca.Logs;

namespace WebServiceBanca.Services
{
    public class LogService
    {
        private readonly IMongoCollection<LogEntry> _logsCollection;

        public LogService()
        {
            var database = MongoConnection.GetDatabase();

            _logsCollection = database.GetCollection<LogEntry>("Logs");
        }

        public List<LogEntry> GetLogs()
        {
            return _logsCollection
                .Find(_ => true)
                .ToList();
        }

        public string CreateLog(string usuario, string accion, string detalle)
        {
            var log = new LogEntry
            {
                Usuario = usuario,
                Accion = accion,
                Detalle = detalle,
                Fecha = DateTime.Now
            };

            _logsCollection.InsertOne(log);

            return "Log creado correctamente";
        }
    }
}