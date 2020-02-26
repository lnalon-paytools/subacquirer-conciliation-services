using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

using Newtonsoft.Json;

namespace BaseReader.Data.Models
{
    public class ExactbinsExtendedModel 
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("bin")]
        public string Bin { get; set; }

        [BsonElement("brand")]
        public string Brand { get; set; }

        [BsonElement("type_card")]
        public string TypeCard { get; set; }

        [BsonElement("level_card")]
        public string LevelCard { get; set; }

        [BsonElement("country_name")]
        public string CountryName { get; set; }

        [BsonElement("county")]
        public string County { get; set; }

        [BsonElement("country_short")]
        public string CountryShort { get; set; }

        [BsonElement("country_code")]
        public int CountryCode { get; set; }
    }
}
