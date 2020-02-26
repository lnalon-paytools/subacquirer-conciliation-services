using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaseReader.Context;
using Newtonsoft.Json;

using ServiceStack.Redis;
using StackExchange.Redis;
using StackExchange.Redis.Extensions.Core;
using StackExchange.Redis.Extensions.Newtonsoft;
using Z.EntityFramework.Plus;

namespace BaseReader.Serializers.Conciliation
{
    public class AffiliationConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(KeyValuePair<string, int>);
        }

        //public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        //{
        //    MongoClient cliente = new MongoClient("mongodb://lyra:dl4adbzNzDo8nHVJvNJElRWLTC3maFnNiPdrox4ytF3lJ99QQML035HhjkhSvJHKHwnRjr7pvz6vTzFE1U94ag==@lyra.documents.azure.com:10255/?ssl=true&replicaSet=globaldb");
        //    var database = cliente.GetDatabase("admin");

        //    var acquirers = database.GetCollection<CaptureMethods>("capture_methods");

        //    var value = reader.Value.ToString();

        //    ConnectionMultiplexer redis = ConnectionMultiplexer.Connect("lyra.redis.cache.windows.net:6380,password=oP4LdTIYvnLefBGILGPN43Ax0jT0JfsovsBuqitsJFY=,ssl=True,abortConnect=False");
        //    var serializerw = new NewtonsoftSerializer();
        //    var cacheClient = new StackExchangeRedisCacheClient(redis, serializerw, 0);

        //    CaptureMethods CaptureMethods;

        //    if (cacheClient.Get<CaptureMethods>(value) == null)
        //    {
        //        var acquirer = acquirers.AsQueryable().FirstOrDefault(a => a.Acquirers.Any(r => r.Code == value.ToString()));

        //        cacheClient.Add(value, acquirer);

        //        CaptureMethods = acquirer;
        //    }
        //    else
        //    {
        //        CaptureMethods = cacheClient.Get<CaptureMethods>(value);
        //    }

        //    // get value from the cache by key
        //    return CaptureMethods;

        //}

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            var db = new new_conciliationEntities();
            db.Configuration.ProxyCreationEnabled = false;

            var value = reader.Value.ToString();

            //var redis = ConnectionMultiplexer.Connect("localhost:32768");
            //var serializerw = new NewtonsoftSerializer();
            //var cacheClient = new StackExchangeRedisCacheClient(redis, serializerw, 0);

            var captureMethods = db.Affiliation.FromCache().FirstOrDefault(c => c.Code == value);

            return captureMethods;

            //if (cacheClient.Get<Affiliation>(value) == null)
            //{
            //    var brand = db.Affiliation.FirstOrDefault(c => c.Code == value);

            //    if (brand != null)
            //    {
            //        cacheClient.Add(value, brand); 
            //    }
            //}
            //else
            //{
            //    return cacheClient.Get<Affiliation>(value);
            //}

            ////redis.Close();
            ////redis.Dispose();

            //return cacheClient.Get<Affiliation>(value);

        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            var item = (KeyValuePair<string, int>)value;
            writer.WriteValue(item.Value);
            writer.Flush();
        }
    }
}

