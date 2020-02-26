using System.Collections.Generic;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Newtonsoft.Json;

namespace BaseReader.Data.Models
{
    //[CollectionName("brands")]
    //public class Brands : Entity
    //{
    //    [BsonElement("name")]
    //    public string Name { get; set; }

    //    [BsonElement("active")]
    //    public bool Active { get; set; }

    //    [BsonElement("url")]
    //    public string Url { get; set; }
    //}

    //public class Acquirer
    //{

    //    [JsonProperty("aquirer_id")]
    //    public string aquirer_id { get; set; }

    //    [JsonProperty("code")]
    //    public string code { get; set; }
    //}


    public class Brands
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("name")]
        public string Name { get; set; }

        [BsonElement("active")]
        public bool Active { get; set; }

        [BsonElement("icon")]
        public string Icon { get; set; }

        [BsonElement("acquirers")]
        public IList<Acquirer> Acquirers { get; set; }
    }
}
