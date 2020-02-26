using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace BaseReader.Data.ConfigurationModels
{
    public class Currencies
    {
        public ObjectId Id { get; set; }

        [BsonElement("code")]
        public string Code { get; set; }

        [BsonElement("name")]
        public string Name { get; set; }

        [BsonElement("active")]
        public bool Active { get; set; }

        [BsonElement("symbol")]
        public string Symbol { get; set; }

        [BsonElement("icon")]
        public string Icon { get; set; }

        [BsonElement("decimal_places")]
        public string DecimalPlaces { get; set; }
    }
}
