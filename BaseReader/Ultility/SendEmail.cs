using RestSharp;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseReader.Ultility
{
    public class SendEmail
    {
        public void Send(string nsuHost, string codPedido)
        {
            try
            {

                var listEmails = new List<string>() { "lnalon@brasilcash.com.br", "desenvolvimento@brasilcash.com.br" };

                foreach (var email in listEmails)
                {
                    var client = new RestClient("https://bcpag-email-functions.azurewebsites.net/api/simple");
                    var request = new RestRequest(Method.POST);
                    request.AddHeader("x-functions-key", "4pPI/qWhm9dPyVVkr9JgSQfNh2/Cce6OZ6Da4aiDPaJ7a/FAbSdaaw==");
                    request.AddHeader("branch-name", "develop");
                    request.AlwaysMultipartFormData = true;
                    request.AddParameter("to", email);
                    request.AddParameter("subject", "Teste - Venda duplicadas adiq");
                    request.AddParameter("content", $"Venda duplicada encontrada, nsu host: {nsuHost} | cod. pedido: {codPedido} ");
                    IRestResponse response = client.Execute(request);
                }

            }
            catch
            {
            }
        }
    }
}
