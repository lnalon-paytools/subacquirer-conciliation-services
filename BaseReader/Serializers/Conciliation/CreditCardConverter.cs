using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BaseReader.Context;
using BaseReader.Data.Models;
using BaseReader.Models;
using Newtonsoft.Json;
using ServiceStack.Redis;
using StackExchange.Redis;
using StackExchange.Redis.Extensions.Core;
using StackExchange.Redis.Extensions.Newtonsoft;
using Z.EntityFramework.Plus;


namespace BaseReader.Serializers.Conciliation
{
    public class CreditCardConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(KeyValuePair<string, int>);
        }

        //public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        //{
        //    MongoClient cliente = new MongoClient("mongodb://lyra:dl4adbzNzDo8nHVJvNJElRWLTC3maFnNiPdrox4ytF3lJ99QQML035HhjkhSvJHKHwnRjr7pvz6vTzFE1U94ag==@lyra.documents.azure.com:10255/?ssl=true&replicaSet=globaldb");
        //    var database = cliente.GetDatabase("admin");

        //    var acquirers = database.GetCollection<ExactbinsExtendedModel>("exactbins_extended");

        //    var value = reader.Value.ToString().Substring(0, 6);

        //    ConnectionMultiplexer redis = ConnectionMultiplexer.Connect("lyra.redis.cache.windows.net:6380,password=oP4LdTIYvnLefBGILGPN43Ax0jT0JfsovsBuqitsJFY=,ssl=True,abortConnect=False");
        //    var serializerw = new NewtonsoftSerializer();
        //    var cacheClient = new StackExchangeRedisCacheClient(redis, serializerw, 0);

        //    var creditCard = new CreditCardModel();
        //    creditCard.Number = reader.Value.ToString().Replace("X", "*");

        //    ExactbinsExtendedModel exactbinsExtendedModel = new ExactbinsExtendedModel();

        //    if (cacheClient.Get<ExactbinsExtendedModel>(value) == null)
        //    {
        //        var bin = acquirers.AsQueryable().FirstOrDefault(a => a.Bin == value.ToString());


        //        if (bin != null)
        //        {
        //            cacheClient.Add(value, bin);

        //            exactbinsExtendedModel = bin;
        //        }
        //    }
        //    else
        //    {
        //        exactbinsExtendedModel = cacheClient.Get<ExactbinsExtendedModel>(value);
        //    }

        //    // get value from the cache by key
        //    creditCard.Bin = exactbinsExtendedModel;


        //    return creditCard;
        //}

        public string AdjustCard(string pan)
        {
            int a = 0;
            var doIt = int.TryParse(pan, out a);


            return doIt ? pan : (pan.ToCharArray()[0] == '0' ? AdjustCard(pan.Remove(0, 1)) : pan);

        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            var db = new new_conciliationEntities();

            var creditCard = new CreditCardModel();

            if (reader.Value != null)
            {
                var valueNumber = reader.Value.ToString().Replace("X", "*");

                creditCard.Number = AdjustCard(valueNumber);

                try
                {
                    if (creditCard.Number.IndexOf("*", StringComparison.Ordinal) != -1)
                    {
                        var intValue = float.Parse(creditCard.Number.Substring(0,creditCard.Number.IndexOf("*", StringComparison.Ordinal)));
                        var captureMethods = db.Bin.FromCache().FirstOrDefault(b => b.Bin1 == intValue);

                        creditCard.Bin = captureMethods;
                    }
                    else
                    {
                        var intValue = float.Parse(creditCard.Number.Substring(0, 6));

                        var captureMethods = db.Bin.FromCache().FirstOrDefault(b => b.Bin1 == intValue);

                        creditCard.Bin = captureMethods;
                    }
                }
                catch (Exception ex)
                {

                    throw ex;
                } 
            }


            return creditCard;
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            var item = (KeyValuePair<string, int>)value;
            writer.WriteValue(item.Value);
            writer.Flush();
        }
    }
}
