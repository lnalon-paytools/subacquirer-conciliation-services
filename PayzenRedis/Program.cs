using StackExchange.Redis;
using StackExchange.Redis.Extensions.Core;
using StackExchange.Redis.Extensions.Newtonsoft;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayzenRedis
{
    class Program
    {
        static void Main(string[] args)
        {
            var date = DateTime.Now;

            ConnectionMultiplexer redis = ConnectionMultiplexer.Connect("veripag-split-payzen.redis.cache.windows.net:6380,password=WMj07LZj9bZkEKRRPBAcBdur1SIy1ycAiiNFJPK3DYQ=,ssl=True,abortConnect=False");

            var baseDb = new BaseReader.Context.new_conciliationEntities();
            baseDb.Database.CommandTimeout = 0;

            var companyList = baseDb.Company.Where(c=>c.Code== "4b670618-c855-4866-8eeb-9a6ed2c5de98").ToList();

            foreach (var item in companyList)
            {
                Console.WriteLine(item.Name);

                var connectionString = $"metadata=res://*/Model.csdl|res://*/Model.ssdl|res://*/Model.msl;provider=System.Data.SqlClient;provider connection string=\"data source=pagtrue-subacquirers-central-us.database.windows.net;initial catalog={item.DefaultDatabase};user id=pagtrue;password=!9z635748!;MultipleActiveResultSets=True;App=PayzenRedis\"";
                var db = new SplitData.SplitDataEntities(connectionString);
                db.Database.CommandTimeout = 0;

                var serializerw = new NewtonsoftSerializer();
                var cacheClient = new StackExchangeRedisCacheClient(redis, serializerw, 0);

                var merchantList = db.MerchantCaptureMethod.Where(t => t.ShopId != null && t.Active == true).ToList();

                foreach (var merchant in merchantList)
                {
                    var shopiId = cacheClient.Get<PayzenClient>(merchant.ShopId.ToString());

                    if (shopiId == null)
                    {
                        Console.WriteLine(merchant.ClientMerchants.Name);

                        var data = new PayzenClient
                        {
                            AffiliationId = merchant.CaptureMethodId,
                            CompanyId = item.Code,
                            MerchantId = merchant.ClientMerchantId,
                            MerchantName = merchant.ClientMerchants.Name,
                            ShopId = merchant.ShopId,
                            Database = item.DefaultDatabase

                        };

                        cacheClient.Add(merchant.ShopId.ToString(), data, new DateTimeOffset(EndOfDay(date)));   
                    }
                }
            }

            redis.Close();
            redis.Dispose();

        }

        public static DateTime StartOfDay(DateTime date)
        {
            return new DateTime(date.Year, date.Month, date.Day, 0, 0, 0, 0);
        }

        public static DateTime EndOfDay(DateTime date)
        {
            return new DateTime(date.Year, date.Month, date.Day, 23, 59, 59, 59);
        }

        
    }

    public class PayzenClient
    {
        public string CompanyId { get; set; }

        public int? ShopId { get; set; }

        public long? AffiliationId { get; set; }

        public string MerchantId { get; set; }

        public string MerchantName { get; set; }

        public string Database { get; set; }
    }
}
