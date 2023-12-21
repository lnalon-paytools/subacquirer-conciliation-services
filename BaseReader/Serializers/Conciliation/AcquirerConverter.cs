using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaseReader.Context;
using Newtonsoft.Json;
using StackExchange.Redis;
using StackExchange.Redis.Extensions.Core;
using StackExchange.Redis.Extensions.Newtonsoft;
//using acquirers = BaseReader.Data.Models.acquirers;

namespace BaseReader.Serializers.Conciliation
{
    public class AcquirerConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(KeyValuePair<string, int>);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            var db = new new_conciliationEntities();
            var value = reader.Value.ToString();

            var captureMethods = db.Acquirer.FirstOrDefault(e => e.Name.ToLower() == value.ToLower());

            return captureMethods;
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            var item = (KeyValuePair<string, int>)value;
            writer.WriteValue(item.Value);
            writer.Flush();
        }
    }

    public class AcquirerPaymentGatewayConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(KeyValuePair<string, int>);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            var db = new new_conciliationEntities();

            var value = reader.Value.ToString();

            var captureMethods = db.Acquirer.FirstOrDefault(a => a.AcquirerPaymentGateway.Any(n=>n.Code==value));

            return captureMethods;
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            var item = (KeyValuePair<string, int>)value;
            writer.WriteValue(item.Value);
            writer.Flush();
        }
    }
}

