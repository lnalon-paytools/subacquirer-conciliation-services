using MongoDB.Driver;
using System.Collections.Generic;
using System.Security.Authentication;

namespace MerchantService.Models
{
    public class MongoDbContext
    {
        public const string CONNECTION_STRING_NAME = "MongoDbTest";
        public const string DATABASE_NAME = "merchants";

        private static readonly IMongoClient _client;
        private static readonly IMongoDatabase _database;

        static MongoDbContext()
        {
            MongoClientSettings settings = new MongoClientSettings();
            settings.Server = new MongoServerAddress("localhost", 32768);
            settings.UseSsl = true;
            settings.SslSettings = new SslSettings();
            settings.SslSettings.EnabledSslProtocols = SslProtocols.Tls12;

            //MongoIdentity identity = new MongoInternalIdentity("merchants", "pagtrue-central-us");
            //var evidence = new PasswordEvidence("KkiHCrKvfuBfIGlfA9eceH6zi1yvUaFQnYSXC13jQfxVGpUXB4TBY5TZFRpNc2lVTUWbF2ARTqEH9afCKq2bBw==");

            //settings.Credentials = new List<MongoCredential>()
            //{
            //    new MongoCredential("SCRAM-SHA-1", identity, evidence)
            //};

            MongoClient client = new MongoClient(new MongoUrl("mongodb://localhost:32768/?3t.connectTimeout=10000&3t.uriVersion=2&3t.connectionMode=direct&readPreference=primary&3t.socketTimeout=0"));
            var database = client.GetDatabase("merchants");

            _client = client;
            _database = database;
        }

        /// <summary>
        /// The private GetCollection method
        /// </summary>
        /// <typeparam name="TEntity"></typeparam>
        /// <returns></returns>
        public IMongoCollection<TEntity> GetCollection<TEntity>()
        {
            return _database.GetCollection<TEntity>(typeof(TEntity).Name.ToLower() );
        }
    }
}