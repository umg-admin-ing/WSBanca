using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace WebServicesBanca.Models
{
    public class LogEntry
    {
        [BsonId]
      
        public int Id { get; set; }

        public string Usuario { get; set; } = string.Empty;

        public string Accion { get; set; } = string.Empty;

        public string Detalle { get; set; } = string.Empty;

        public DateTime Fecha { get; set; } = DateTime.UtcNow;
    }
}