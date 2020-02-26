using GSurfReader.Models;
using RestEase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace GSurfReader.Api
{
    public class GSurfApiService
    {
        private const string Host = "https://187.103.185.137:9491";

        public ResulModel SearchPayments(string autorization, DateTime date)
        {
            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
            ServicePointManager.ServerCertificateValidationCallback += (sender, cert, chain, sslPolicyErrors) => true;

            IGsurfApi iGsurfApi = RestClient.For<IGsurfApi>(Host);

            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(autorization);
            var base64 = System.Convert.ToBase64String(plainTextBytes);
            var header = $"Basic {base64}";

            var result = iGsurfApi.GetPayments(header, date.ToString("yyyyMMdd")).Result;

            return result;
        }
    }
}
