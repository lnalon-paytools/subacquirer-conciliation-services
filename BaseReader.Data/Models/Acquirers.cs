using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace BaseReader.Data.Models
{
    public class acquirers 
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("name")]
        public string Name { get; set; }

        [BsonElement("active")]
        public bool Active { get; set; }

        [BsonElement("url")]
        public string Url { get; set; }
    }
}
