using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaseReader.Bus;
using BaseReader.Context;
using PhoebusReader.Api.Models;
using RestEase;
using SplitData;

namespace PhoebusReader.Api
{
    public class PhoebusApiService
    {
        private const string Host = "https://phoebus.paystore.com.br/api/";
        public IPhoebusApi PhoebusApi;
        private const int PageSize = 100;

        public PhoebusApiService()
        {
            PhoebusApi = RestClient.For<IPhoebusApi>(Host);
        }

        private List<AfiliationGateway> GetAfiliations()
        {
            var db = new BaseReader.Context.new_conciliationEntities();
            var list = db.AfiliationGateway.Where(a => a.PaymentGatewayid == 5).ToList();

            return list;
        }

        public int ImportPayments(DateTime date, TimeSpan initTime, TimeSpan finishTime)
        {
            Console.WriteLine(date);

            //var bus = new BusHelper();

            var elements = 0;

            //var afiliationGateways = GetAfiliations();

            //foreach (var item in afiliationGateways)
            //{
                var header = $"Bearer eyJ0eXAiOiJKV1QiLCJhbGciOiJIUzI1NiJ9.eyJuYmYiOjE1MTU5ODE2MDAsInN1Yl9hY3F1aXJlcl9zcGVjaWZpY19pZCI6IjEzIiwidHlwZSI6IjQ4OTQ2MTUiLCJleHAiOjM0NzMwMjc5OTksImlhdCI6MTUxNjA0NjQ5MH0.tucSJ0PME9772CgVw6FZo7CWoTiNz4FP-pVABdgDD0c";

                var result = PhoebusApi.GetPayments(header, date.ToString("yyyy-MM-dd"), initTime.ToString(@"hh\:mm\:ss"), finishTime.ToString(@"hh\:mm\:ss"), PageSize, 1).Result;

                if (result.TotalElements > 0)
                {
                    for (int i = 1; i < result.TotalPages + 1; i++)
                    {
                        result = PhoebusApi.GetPayments(header, date.ToString("yyyy-MM-dd"), initTime.ToString(@"hh\:mm\:ss"), finishTime.ToString(@"hh\:mm\:ss"), PageSize, i).Result;

                        SaveResult(result);
                    }
                }

                elements += result.TotalElements;
            //}

            return elements;

        }

        public DateTime Teste(DateTime data)
        {
            DateTime timeUtc = DateTime.UtcNow;
            try
            {
                TimeZoneInfo cstZone = TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time");
                DateTime cstTime = TimeZoneInfo.ConvertTimeFromUtc(timeUtc, cstZone);
                Console.WriteLine("The date and time are {0} {1}.",
                    cstTime,
                    cstZone.IsDaylightSavingTime(cstTime) ?
                        cstZone.DaylightName : cstZone.StandardName);

                return cstTime;
            }
            catch (TimeZoneNotFoundException)
            {
                Console.WriteLine("The registry does not define the Central Standard Time zone.");
            }
            catch (InvalidTimeZoneException)
            {
                Console.WriteLine("Registry data on the Central Standard Time zone has been corrupted.");
            }

            return new DateTime();
        }

        public void SaveResult(PhoebusApiResult<PaymentApiModel> result)
        {
            var bus = new BusHelper();

            var db = new SplitData.SplitDataEntities();
            var list = new List<SplitData.PaymentGatewayTransaction>();

            var ersr = result.Content;

            foreach (var item in ersr)
            {
                try
                {
                    var saleExists = db.PaymentGatewayTransaction.Any(p => p.Nsu == item.AcquirerNsu && p.TerminalNsu == item.Nsu);

                    Console.WriteLine(item.AcquirerNsu);

                    if (!saleExists)
                    {
                        var productType = "";

                        switch (item.ProductId)
                        {
                            case "001":
                                productType = "credit";
                                break;
                            case "002":
                                productType = "credit";
                                break;
                            case "003":
                                productType = "credit";
                                break;
                            case "005":
                                productType = "debit";
                                break;
                            case "006":
                                productType = "credit";
                                break;
                            case "007":
                                productType = "credit";
                                break;
                        }

                        if (item.AcquirerNsu != null)
                        {
                            TimeZoneInfo cstZone = TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time");
                            DateTime cstTime = TimeZoneInfo.ConvertTimeFromUtc(item.PaymentDate, cstZone);

                            //var date = Convert.ToDateTime(item.PaymentDate).ToBrazilTimeZone();
                            //var newdate = new DateTime(item.PaymentDate.Year, item.PaymentDate.Month, item.PaymentDate.Day);
                            var datettt = cstTime;

                            var clientTransaction = new ClientTransaction()
                            {
                                Amount = item.Value,
                                CurrencyId = 1,
                                Date = Convert.ToDateTime(datettt),
                                ShopId = item.MerchantNationalId,
                                Source = productType,
                                TransactionId = Guid.NewGuid(),
                                Id = item.Nsu,
                                Nsu = item.AcquirerNsu,
                                Terminal = item.TerminalSerialNumber??item.TefTerminal,
                                Reconciled = false,
                                PaymentGatewayid = 5,
                                Installments = item.Parcels,
                                AcquirerId = item.Acquirer.AcquirerId,
                                AutorizationCode = item.AuthorizationNumber,
                                BinId = item.CardNumber.Bin?.BinId,
                                BrandId = item.Brand.BrandId,
                                TransactionStatusId = (item.Status == 1) ? 1 : 2,
                                CompanyId = "",
                                CardNumber = item.CardNumber?.Number,
                                TerminalNsu = item.Nsu
                            };

                            foreach (var prop in item.ListProperties())
                            {
                                clientTransaction.ClientTransactionMetadata.Add(new ClientTransactionMetadata()
                                {
                                    Value = prop.Value?.ToString(),
                                    Name = prop.Key,
                                    CompanyId = ""
                                });
                            }

                            list.Add(clientTransaction);
                        }
                        else
                        {
                            var transaction = list.FirstOrDefault(t => t.Id == item.OriginalNsu);

                            if (transaction != null)
                            {
                                transaction.TransactionStatusId = 3;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {


                }
            }

            db.ClientTransaction.AddRange(list);
            db.SaveChanges();

            #region Split Webhook
            var webHookList = new List<SplitTransactionWebHookGateway>();

            foreach (var item in list)
            {
                var itemHook = new SplitTransactionWebHookGateway
                {
                    CompanyId = "",
                    Send = true,
                    SendDate = DateTime.UtcNow,
                    TransactionId = item.TransactionId
                };

                webHookList.Add(itemHook);
            }

            db.SplitTransactionWebHookGateway.AddRange(webHookList);
            db.SaveChanges();

            foreach (var item in webHookList)
            {
                bus.SendToBus(item.SplitWebHookTransactionId, "conciliation-split-webhook");
            }

            #endregion
        }
    }
}
