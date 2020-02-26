using System.Collections.Generic;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;

using Newtonsoft.Json;

namespace BaseReader.Data.Models
{
    public class CaptureMethods 
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("name")]
        public string Name { get; set; }

        [BsonElement("acquirers")]
        public IList<Acquirer> Acquirers { get; set; }
    }

    public class Acquirer
    {
        [BsonElement("acquirer_id")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string AcquirerId { get; set; }

        [BsonElement("code")]
        public string Code { get; set; }

        [BsonElement("name")]
        public string Name { get; set; }
    }
}
