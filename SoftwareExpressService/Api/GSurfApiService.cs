
using Rest;
using RestSharp;
//using RestEase;
using SoftwareExpressService.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SoftwareExpressService.Api
{
    public class GSurfApiService
    {
        private const string Host = "https://wspendencia.softwareexpress.com.br:9477/";

        public ResulModel SearchPayments(string autorization, DateTime date)
        {
            try
            {
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
                ServicePointManager.ServerCertificateValidationCallback += (sender, cert, chain, sslPolicyErrors) => true;

                //IGsurfApi iGsurfApi = RestEase.RestClient.For<IGsurfApi>(Host);

                var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(autorization);
                var base64 = System.Convert.ToBase64String(plainTextBytes);
                var header = $"Basic {base64}";

                //var result = iGsurfApi.GetPayments(header, date.ToString("yyyyMMdd")).Result;

                var client = new RestSharp.RestClient(Host);
                // client.Authenticator = new HttpBasicAuthenticator(username, password);

                var request = new RestRequest("transacoes/buscadata", Method.GET);
                request.AddParameter("datatrn", date.ToString("yyyyMMdd")); // adds to POST or URL querystring based on Method
                //request.AddUrlSegment("id", "123"); // replaces matching token in request.Resource

                // easily add HTTP Headers
                request.AddHeader("Authorization", header);

                // add files to upload (works with compatible verbs)
               // request.AddFile(path);

                // execute the request
                //IRestResponse response = client.Execute(request);
                //var content = response.Content; // raw content as string

                // or automatically deserialize result
                // return content type is sniffed but can be explicitly set via RestClient.AddHandler();
               var response2 = client.Execute<ResulModel>(request);
                //var name = response2.Data.Name;

                return response2.Data;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
