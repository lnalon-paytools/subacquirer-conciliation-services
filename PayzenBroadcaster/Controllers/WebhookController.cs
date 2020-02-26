using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using Broadcaster.CheckService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
//using PayzenRedis;
using SplitCommon.Models;
using StackExchange.Redis;
using StackExchange.Redis.Extensions.Core;
using StackExchange.Redis.Extensions.Newtonsoft;

namespace Broadcaster.Controllers
{
    [Route("v1/[controller]")]
    [ApiController]
    public class WebhookController : ControllerBase
    {
        // POST api/values
        [HttpPost]
        [Route("payzen/{keyOrigin}")]
        [Consumes("application/x-www-form-urlencoded")]
        public async Task<IActionResult> Post([FromRoute]string keyOrigin, [FromForm] IFormCollection value)
        {
            try
            {
                var saleService = new SplitCommon.Services.SaleService();
                ConnectionMultiplexer redis = ConnectionMultiplexer.Connect("veripag-split-payzen.redis.cache.windows.net:6380,password=WMj07LZj9bZkEKRRPBAcBdur1SIy1ycAiiNFJPK3DYQ=,ssl=True,abortConnect=False");
                var serializerw = new NewtonsoftSerializer();
                var cacheClient = new StackExchangeRedisCacheClient(redis, serializerw, 0);

                var originValidator = new OriginValidator();

                if (!originValidator.Validate(keyOrigin))
                {
                    var result = new
                    {
                        parameter_name = "key_origin",
                        message = "Request key is required."
                    };

                    return BadRequest(result);
                }

                var list = value.Keys.ToDictionary<string, string, string>(key => key, key => value[key]);
                var json = JsonConvert.SerializeObject(list);
                var model = JsonConvert.DeserializeObject<VadsModel>(json);


                //var shopiId = cacheClient.Get<PayzenClient>(model.vads_site_id.ToString());

                //if (shopiId != null)
                //{
                //    //#region CompanyDb
                //    //var connectionString = $"metadata=res://*/Model.csdl|res://*/Model.ssdl|res://*/Model.msl;provider=System.Data.SqlClient;provider connection string=\"data source=pagtrue-subacquirers-central-us.database.windows.net;initial catalog={item.DefaultDatabase};user id=pagtrue;password=!9z635748!;MultipleActiveResultSets=True;App=PayzenRedis\"";
                //    //var db = new SplitData.SplitDataEntities(connectionString);
                //    //db.Database.CommandTimeout = 0;

                //    //var saleModel = new SaleModel()
                //    //{
                //    //    InstallmentQtd = model.o,
                //    //    AcquirerAmount = item.Model.ValorLiquidoVenda,
                //    //    InstallmentAcquirerAmount = item.Model.NumeroTotalParcelas == 1 ? item.Model.ValorLiquidoVenda : item.Model.ValorLiquidoParcela,
                //    //    AcquirerAntecipatedAmount = 0,
                //    //    AcquirerCodeId = null,
                //    //    AcquirerConfirmed = false,
                //    //    AcquirerPayDate = null,
                //    //    AcquirerTransactionKey = item.Model.NsuHostTransacao,
                //    //    Amount = item.Model.ValorBrutoVenda,
                //    //    AcquirersId = 1012,
                //    //    AuthorizationCode = item.Model.CodigoAutorizacao,
                //    //    AuthorizedAmount = item.Model.ValorBrutoVenda,
                //    //    AuthorizedDate = item.Model.DataTransacao,
                //    //    BrandId = item.Model.CodigoBandeira.BrandId,
                //    //    CaptureMode = item.Model.MeioCaptura,
                //    //    CapturedAmount = item.Model.ValorBrutoVenda,
                //    //    CardExpirationDate = "",
                //    //    GatewayStatusId = saleGateway?.GatewayStatusId,
                //    //    CardNumber = item.Model.NumeroCartao,
                //    //    TransactionDate = item.Model.DataTransacao + item.Model.HorarioTransacao,
                //    //    CashbackAmount = 0,
                //    //    FinishedAt = item.Model.DataTransacao,
                //    //    FirstDigits = "",
                //    //    HolderName = "",
                //    //    International = false,
                //    //    IsFraud = false,
                //    //    LastDigits = "",
                //    //    Mid = item.Model.IdentificacaoLoja,
                //    //    PaymentGatewayId = saleGateway?.PaymentGatewayId,
                //    //    RefundDate = null,
                //    //    SaleOrigemId = null,
                //    //    SaleTypeId = item.Model.TipoProduto.SaleTypeId,
                //    //    StartedAt = item.Model.DataTransacao,
                //    //    StatusReason = saleGateway == null ? "-" : saleGateway.ResponseCode,
                //    //    TerminalNsu = item.Model.NsuHostTransacao,
                //    //    Tid = "",
                //    //    Terminal = new TerminalLogical()
                //    //    {
                //    //        LogicalNumber = item.Model.NumeroTerminal,
                //    //        SeriaNumber = item.Model.NumeroTerminal,
                //    //        TerminalType = ""
                //    //    },
                //    //    Acquirer = new AcquirerModel()
                //    //    {
                //    //        AcquirerName = ""

                //    //    },
                //    //};

                //    //#endregion




                //    var stringTeste = new System.Text.StringBuilder();
                //    stringTeste.AppendLine(shopiId.MerchantName);
                //    stringTeste.AppendLine(shopiId.Database);

                //    await SenMail(stringTeste.ToString());
                //}

                var metdata = new Dictionary<string, object>();

                foreach (var item in list)
                {
                    metdata.Add(item.Key, item.Value);
                }

                var mailMessage = new MailMessage
                {
                    From = new MailAddress("api@veripag.com.br", "Api Veripag"),
                    Subject = "PayzenBroadcaster-" + DateTime.Now.ToString("G"),
                    IsBodyHtml = true,
                    Body = json.ToString()
                };

                mailMessage.To.Add("leandro@veripag.com.br");

                var smtpClient = new SmtpClient
                {
                    Credentials = new NetworkCredential("pagtrueapi", "!9z635748!@#"),
                    Host = "smtp.sendgrid.net",
                    Port = 587
                };

                await smtpClient.SendMailAsync(mailMessage);

                return Ok();
            }
            catch (Exception ex)
            {
                await SenMail(ex.Message);

                return Ok();
            }
        }

        private async Task  SenMail(string body)
        {
            var mailMessage = new MailMessage
            {
                From = new MailAddress("api@veripag.com.br", "Api Veripag"),
                Subject = "Log-" + DateTime.Now.ToString("G"),
                IsBodyHtml = true,
                Body = body
            };

            mailMessage.To.Add("leandro@veripag.com.br");

            var smtpClient = new SmtpClient
            {
                Credentials = new NetworkCredential("pagtrueapi", "!9z635748!@#"),
                Host = "smtp.sendgrid.net",
                Port = 587
            };

            await smtpClient.SendMailAsync(mailMessage);
        }

        [HttpPost]
        [Route("payzen/notification/{keyOrigin}")]
        [Consumes("application/x-www-form-urlencoded")]
        public async Task<IActionResult> PostNotification([FromRoute]string keyOrigin, [FromForm] IFormCollection value)
        {
            var originValidator = new OriginValidator();

            if (!originValidator.Validate(keyOrigin))
            {
                var result = new
                {
                    parameter_name = "key_origin",
                    message = "Request key is required."
                };

                return BadRequest(result);
            }

            var list = value.Keys.ToDictionary<string, string, string>(key => key, key => value[key]);
            var json = JsonConvert.SerializeObject(list);

            var mailMessage = new MailMessage
            {
                From = new MailAddress("api@veripag.com.br", "Api Veripag"),
                Subject = "PayzenApns-" + DateTime.Now.ToString("G"),
                IsBodyHtml = true,
                Body = json.ToString()
            };

            mailMessage.To.Add("leandro@veripag.com.br");

            var smtpClient = new SmtpClient
            {
                Credentials = new NetworkCredential("pagtrueapi", "!9z635748!@#"),
                Host = "smtp.sendgrid.net",
                Port = 587
            };

            await smtpClient.SendMailAsync(mailMessage);

            return Ok();
        }
    }
}
