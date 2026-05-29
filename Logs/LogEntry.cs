using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace WebServiceBanca.Logs
{
    public class LogEntry
    {
        [BsonId]
        
        public int Id { get; set; }

        public string Usuario { get; set; } = string.Empty;

        public string Accion { get; set; } = string.Empty;

        public string Detalle { get; set; }

        public DateTime Fecha { get; set; }
    }
}