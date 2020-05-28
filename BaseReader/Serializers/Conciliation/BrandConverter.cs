using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaseReader.Context;
using BaseReader.Data.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ServiceStack.Redis;
using StackExchange.Redis;
using StackExchange.Redis.Extensions.Core;
using StackExchange.Redis.Extensions.Newtonsoft;
using Z.EntityFramework.Plus;


namespace BaseReader.Serializers.Conciliation
{
    public class BrandConverter : JsonConverter
    {
        
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(KeyValuePair<string, int>);
        }

        //public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        //{
        //    MongoClient cliente = new MongoClient("mongodb://lyra:dl4adbzNzDo8nHVJvNJElRWLTC3maFnNiPdrox4ytF3lJ99QQML035HhjkhSvJHKHwnRjr7pvz6vTzFE1U94ag==@lyra.documents.azure.com:10255/?ssl=true&replicaSet=globaldb");
        //    var database = cliente.GetDatabase("admin");

        //    var acquirers = database.GetCollection<Brands>("brands");

        //    var value = reader.Value.ToString();

        //    ConnectionMultiplexer redis = ConnectionMultiplexer.Connect("lyra.redis.cache.windows.net:6380,password=oP4LdTIYvnLefBGILGPN43Ax0jT0JfsovsBuqitsJFY=,ssl=True,abortConnect=False");
        //    var serializerw = new NewtonsoftSerializer();
        //    var cacheClient = new StackExchangeRedisCacheClient(redis, serializerw, 0);


        //    if (cacheClient.Get<Brands>(value) == null)
        //    {
        //        var acquirer = acquirers.AsQueryable().FirstOrDefault(a => a.Acquirers.Any(r => r.Code == value.ToString()));


        //        cacheClient.Add(value, acquirer);
        //    }

        //    // get value from the cache by key
        //    return cacheClient.Get<Brands>(value);

        //}


        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            try
            {
                //JObject jsonObject = JObject.Load(reader);
                //var properties = jsonObject.Properties().ToList();



                var db = new new_conciliationEntities();

   
                var value = reader.Value.ToString();

                var intValue = Convert.ToInt32(value);

                //var redis = ConnectionMultiplexer.Connect("localhost:32768");
                //var serializerw = new NewtonsoftSerializer();
                //var cacheClient = new StackExchangeRedisCacheClient(redis, serializerw, 0);

                var brand = db.Brand.Include("BrandAcquirer").FromCache().FirstOrDefault(b => b.BrandAcquirer.Any(a => a.Code == intValue.ToString() && a.AcquirerId== 1012));

                if (brand == null)
                {
                    var testewww = "ddd";
                }

                return brand;

                //if (cacheClient.Get<Brand>(value) == null)
                //{
                //    var brand = db.Brand.FirstOrDefault(b => b.BrandAcquirer.Any(a => a.Code == intValue.ToString()));

                //    if (brand == null)
                //    {
                //        var testeed = "";
                //    }

                //    cacheClient.Add(value, brand);
                //}
                //else
                //{
                //    return cacheClient.Get<Brand>(value);
                //}

                ////redis.Close();
                ////redis.Dispose();

                //return cacheClient.Get<Brand>(value);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            var item = (KeyValuePair<string, int>)value;
            writer.WriteValue(item.Value);
            writer.Flush();
        }
    }
}
