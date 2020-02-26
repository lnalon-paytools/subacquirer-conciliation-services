using MongoDB.Bson.Serialization.Attributes;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MerchantService.Models
{
    public class MerchantAccess
    {
        [BsonElement("company")]
        public string company { get; set; }

        [BsonElement("email")]
        public string email { get; set; }

        [BsonElement("hash")]
        public string Hash { get; set; }

        [BsonElement("password")]
        public string password { get; set; }

        [BsonElement("terms")]
        public bool terms { get; set; }

        [BsonElement("username")]
        public string username { get; set; }
    }
}
