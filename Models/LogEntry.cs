using MongoDB.Bson.Serialization.Attributes;

namespace WebServicesBanca.Models
{
    public class LogEntry
    {
        [BsonId]
        public int Id { get; set; }

        public string Usuario { get; set; } = "";

        public string Accion { get; set; } = "";

        public DateTime Fecha { get; set; }

        public string Detalle { get; set; } = "";
    }
}