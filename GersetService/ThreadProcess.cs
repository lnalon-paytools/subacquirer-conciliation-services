using BaseReader.Ultility;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BaseReader.Context;
using SplitCommon.Models;
using GersetService.Api;
using GersetService.Models;

namespace GersetService
{
    public class ThreadProcess
    {
        public Thread Thrd;
        private readonly IGersetApi _IGersetApi;
        public string CompanyId { get; }
        public string Token { get; }
        public DateTime LastDate { get; }
        public DateTime RunDate { get; }
        public int GatewayId { get; }

        public bool Running { get; set; }
        //public IHubContext HubContext { get; }
        //private StackExchangeRedisCacheClient _CacheClient;

        public ThreadProcess(IGersetApi iGersetApi, string companyId, string token, DateTime lastDate, DateTime runDate, int gatewayId, bool retroative = false)
        {
            _IGersetApi = iGersetApi;
            CompanyId = companyId;
            Token = token;
            LastDate = lastDate;
            RunDate = runDate;
            GatewayId = gatewayId;
            //_CacheClient = cacheClient;
            if (!retroative)
            {
                Thrd = new Thread(this.Run)
                {
                    Name = companyId
                };
            }
            //else
            //{
            //    Thrd = new Thread(this.RunRetroactive)
            //    {
            //        Name = companyId
            //    };
            //}

            Running = true;

            Thrd.Start();
        }

        public static DateTime UnixTimestampToDateTime(double unixTime)
        {
            DateTime unixStart = new DateTime(1970, 1, 1, 0, 0, 0, 0, System.DateTimeKind.Utc);
            long unixTimeStampInTicks = (long)(unixTime * TimeSpan.TicksPerSecond);
            return new DateTime(unixStart.Ticks + unixTimeStampInTicks, System.DateTimeKind.Utc);
        }

        void Run()
        {
            //try
            //{
            //Licensing.RegisterLicense("6813-e1JlZjo2ODEzLE5hbWU6R2l6bWluIGdyb3VwLFR5cGU6SW5kaWUsTWV0YTowLEhhc2g6dEszQ21Uc3FaRjU1enFGT0ppa1g3ZG01Yk1RRm1CL2ZBcnRjaE01ditWOVhHcWRQZGZRVnJjRXVWaDI4dXgrLzJtR3Z0RnFsa1g3RzVjV3h4UmJaZi95Yk14OFpYeFl3UkJSRWhnakE5MndIUmE5M3h5ZlA2YmVJYjdNaW5CS0w1UWdNdnVSTjJVUUtKQ1NMdkhycStjQU5Oa1lKcWlJUnFEb0I4M3huUGJzPSxFeHBpcnk6MjAxOS0xMi0zMH0=");
            //var transactionService = new TransactionService();
            //var dbFactory = new OrmLiteConnectionFactory("Data Source=pagtrue-subacquirers-central-us.database.windows.net;Initial Catalog=backoffice_uaipaguei;Integrated Security=False;Persist Security Info=True;User ID=pagtrue;Password=!9z635748!", SqlServerDialect.Provider);
            var saleService = new SplitCommon.Services.SaleService();
            var baseDb = new BaseReader.Context.new_conciliationEntities();
            baseDb.Database.CommandTimeout = 0;

            var dataBase = baseDb.Company.FirstOrDefault(c => c.Code == CompanyId);

            var connectionString = $"metadata=res://*/Model.csdl|res://*/Model.ssdl|res://*/Model.msl;provider=System.Data.SqlClient;provider connection string=\"data source=veripag-split-br-so.database.windows.net;initial catalog={dataBase.DefaultDatabase};user id=veripag;password=JaiQfOc^yM3p;MultipleActiveResultSets=True;App=GersetService\"";
            var db = new SplitData.SplitDataEntities(connectionString);
            db.Database.CommandTimeout = 0;


            lock (this)
            {
                var token = _IGersetApi.PostToken(Token).Result;
                var initDate = LastDate.ToString("yyMMdd") + "000000";
                var finaltDate = RunDate.ToString("yyMMdd") + "235959";
                var elements = _IGersetApi.GetSearchTrans($"{token.token_type} {token.access_token}", 306, initDate, finaltDate, 9999, 1).Result;


                //HubContext.Clients.All.addMessage("server", LastDate);

                //using (var db = dbFactory.Open())
                //{
                var afiliationGateway = baseDb.AfiliationGateway.FirstOrDefault(g => g.PaymentGatewayid == GatewayId && g.CompanyId == CompanyId);
                var statusResponse = db.AcquirerHostResponse.ToList();
                //var ids = elements.transacoes.Select(s => s.nsuHost).ToList();
                var gatewayStatus = db.GatewayStatus.ToList();
                var saletypes = baseDb.SaleType.ToList();
                var salesSdbList = db.Sale.Where(t => t.TransactionDate.Value.Year == LastDate.Year && t.TransactionDate.Value.Month == LastDate.Month && t.TransactionDate.Value.Day == LastDate.Day).ToList();
                var dbSaleInstallment = db.SaleInstallment.Where(t => (t.Sale.TransactionDate.Value.Year == LastDate.Date.Year && t.Sale.TransactionDate.Value.Month == LastDate.Date.Month && t.Sale.TransactionDate.Value.Day == LastDate.Date.Day)).ToList();

                var brands = db.Brand.ToList();
                var acquirerPayment = baseDb.AcquirerPaymentGateway.Include("Acquirer").ToList();

                var insertBuck = new List<SplitData.PaymentGatewayTransaction>();
                var salesdbList = db.PaymentGatewayTransaction.Where(t => t.Date.Value.Year == LastDate.Year && t.Date.Value.Month == LastDate.Month && t.Date.Value.Day == LastDate.Day && t.PaymentGatewayId == GatewayId).ToList();

                var insertBuckUpdate = new List<SplitData.PaymentGatewayTransaction>();
                var updateSaleInstallment = new List<SplitData.SaleInstallment>();
                var updateSale = new List<SplitData.Sale>();
                var listSale = new List<SplitData.Sale>();

                foreach (var item in elements.transactions)
                {

                    if (item.trans.idtrans.Trim() == "25070423")
                    {
                        var teste = "";
                    }


                    var dateA = DateTime.ParseExact(item.trans.datetime, "yyMMddHHmmss", CultureInfo.InvariantCulture);

                    Console.WriteLine($"{item.trans.idtrans.Trim()}");


                    var amountSale = Convert.ToDecimal(item.trans.amount) / 100;
                    var transactionStatus = GetStatus(item.trans.status.ToString());
                    var response = statusResponse.FirstOrDefault(s => s.Code == item.trans.response.ToString());
                    var brandSplit = item.trans.card.brand.ToLower().Split(' ').ToList();

                    foreach (var brandsItem in brandSplit)
                    {
                        if (!string.IsNullOrEmpty(brandsItem))
                        {
                            switch (item.trans.card.brand.ToString().ToLower())
                            {
                                case "maestro":
                                    brandSplit.Add("mastercard");
                                    break;
                                case "mast":
                                    brandSplit.Add("mastercard");
                                    break;
                                case "visa_electron":
                                    brandSplit.Add("visa");
                                    break;
                                case "elo_deb":
                                    brandSplit.Add("elo");
                                    break;
                                case "elo_credito":
                                    brandSplit.Add("elo");
                                    break;
                            }

                            break;
                        }
                    }

                    var brandDb = brands.FirstOrDefault(b => brandSplit.Contains(b.Name.ToLower()) && b.Active == true);

                    if (brandDb == null)
                    {
                        brandDb = brands.FirstOrDefault(b => b.Name.ToLower() == item.trans.card.brand.ToLower() && b.Active == true);
                    }

                    if (brandDb == null)
                    {
                        brandDb = brands.FirstOrDefault(b => b.BrandId == 2028 || b.BrandId == 2027);
                    }

                    if (brandDb == null)
                    {
                        continue;
                    }

                    var productType = "credit";

                    switch (item.trans.type.ToString())
                    {
                        case "1":
                            productType = "credit";
                            break;
                        case "2":
                            productType = "debit";
                            break;
                        case "4":
                            productType = "voucher";
                            break;
                    }

                    if (productType == "voucher")
                    {
                        continue;
                    }

                    var acquirerDb = acquirerPayment.FirstOrDefault(a => a.PaymentGatewayid == GatewayId && a.Code == "Rede");

                    if (acquirerDb == null)
                    {
                        continue;
                    }

                    var st = ((int)transactionStatus).ToString();

                    if (st == "0")
                    {
                        st = "1";
                    }

                    var statusGateway = gatewayStatus.FirstOrDefault(s => s.PaymentGatewayCode == st && s.PaymentGatewayId == GatewayId);
                    var saletype = saletypes.FirstOrDefault(c => c.Code == productType);

                    if (item.trans.idtrans_orig == null && dateA.Date >= RunDate.Date)
                    {
                        var nsuHost = item.trans.idtrans.Trim().PadLeft(12, '0');

                        var saleGatewayExsts = salesdbList.FirstOrDefault(t => t.AcquirersId == acquirerDb.AcquirerId && t.AcquirerNsu == nsuHost && t.Date.Value.Year == dateA.Date.Year && t.Date.Value.Month == dateA.Date.Month && t.Date.Value.Day == dateA.Date.Day);
                        var saleExists = salesSdbList.FirstOrDefault(t => t.AcquirersId == acquirerDb.AcquirerId && t.AcquirerTransactionKey == nsuHost && t.TransactionDate.Value.Year == dateA.Date.Year && t.TransactionDate.Value.Month == dateA.Date.Month && t.TransactionDate.Value.Day == dateA.Date.Day);

                        if (saleGatewayExsts == null && saleExists == null)
                        {
                            var instalment = item.trans.inst != null ? item.trans.inst : 1;

                            if (item.trans.inst_mode == 2)
                            {
                                instalment = 1;
                            }

                            var transaction = new SplitData.PaymentGatewayTransaction()
                            {
                                Terminal = item.trans.term.serial,
                                Acquirer = item.trans.term.acq,
                                AcquirerNsu = nsuHost,
                                AuthorizationNumber = item.trans.approval,
                                Date = dateA,
                                GatewayStatusId = statusGateway.GatewayStatusId,
                                Nsu = item.trans.stan.ToString(),
                                Parcels = Convert.ToInt32(instalment),
                                ResponseCode = item.trans.response.ToString(),
                                TerminalSerialNumber = item.trans.term.serial,
                                Value = amountSale,
                                PaymentGatewayId = GatewayId,
                                HostResponse = item.trans.response.ToString(),
                                HostResponseId = response?.Id,
                                InstallmentQtd = Convert.ToInt32(1),
                                BrandId = brandDb.BrandId,
                                AcquirersId = acquirerDb.AcquirerId,
                                AuthorizationCode = item.trans.approval,
                                CaptureMode = item.trans.entry.ToString(),
                                CardNumber = $"{item.trans.card.bin}******{item.trans.card.last4d}",
                                EstablishmentCode = item.trans.term.taxpayer,
                                // InfoTransaction = $"{item.produto}-{item.infoTransacao}".ToLower(),
                                Mid = item.trans.term.taxpayer,
                                Product = item.trans.card.brand,
                                TaxId = item.trans.term.taxpayer
                            };

                            insertBuck.Add(transaction);

                            #region Sale

                            if (saleExists == null)
                            {
                                var sale = saleService.CreateSale(new SaleModel()
                                {
                                    InstallmentQtd = Convert.ToInt32(instalment),
                                    AcquirerAmount = 0,
                                    AcquirerAntecipatedAmount = 0,
                                    AcquirerCodeId = null,
                                    AcquirerConfirmed = false,
                                    AcquirerPayDate = null,
                                    AcquirerTransactionKey = nsuHost,
                                    Amount = amountSale,
                                    AcquirersId = acquirerDb.AcquirerId,
                                    AuthorizationCode = !string.IsNullOrEmpty(item.trans.approval) ? item.trans.approval : "-",
                                    AuthorizedAmount = amountSale,
                                    AuthorizedDate = dateA,
                                    BrandId = brandDb.BrandId,
                                    CaptureMode = item.trans.entry.ToString(),
                                    CapturedAmount = amountSale,
                                    CardExpirationDate = "",
                                    GatewayStatusId = statusGateway.GatewayStatusId,
                                    CardNumber = $"{item.trans.card.bin}******{item.trans.card.last4d}",
                                    TransactionDate = dateA,
                                    CashbackAmount = 0,
                                    FinishedAt = dateA,
                                    FirstDigits = "",
                                    HolderName = "",
                                    International = false,
                                    IsFraud = false,
                                    LastDigits = "",
                                    Mid = item.trans.term.taxpayer,
                                    PaymentGatewayId = GatewayId,
                                    RefundDate = null,
                                    SaleOrigemId = null,
                                    SaleTypeId = saletype.SaleTypeId,
                                    StartedAt = dateA,
                                    StatusReason = item.trans.response.ToString(),
                                    TerminalNsu = item.trans.stan.ToString(),
                                    Tid = "",
                                    Terminal = new TerminalLogical()
                                    {
                                        LogicalNumber = item.trans.term.tid,
                                        SeriaNumber = item.trans.term.serial,
                                        TerminalType = ""
                                    },
                                    Acquirer = new AcquirerModel()
                                    {
                                        AcquirerName = acquirerDb.Acquirer.Name

                                    }
                                }, GetStatusByGatewayCode(Convert.ToInt32(statusGateway.PaymentGatewayCode), Convert.ToInt32(afiliationGateway.DefaultCode)), db, afiliationGateway.FindWithSerial, afiliationGateway.FindWithLogical);

                                if (sale != null)
                                {
                                    listSale.Add(sale);
                                }
                                else
                                {
                                    var teste = "";
                                }

                                #endregion
                            }
                        }
                        else
                        {
                            var testeee = "";
                        }
                    }
                    else
                    {
                        var nsuHost = item.trans.idtrans.Trim().PadLeft(12, '0');
                        var transaction = salesdbList.FirstOrDefault(t => t.AcquirerNsu == nsuHost);
                        var saleTrans = salesSdbList.FirstOrDefault(t => t.AcquirerTransactionKey == nsuHost);

                        var status = GetStatus(item.trans.status.ToString());
                        var salstatus = GetStatusByGatewayCode(Convert.ToInt32(2), Convert.ToInt32(afiliationGateway.DefaultCode));

                        if (saleTrans != null)
                        {
                            //        if (transaction.GatewayStatusId != (int)status && saleTrans.SaleStatusId != salstatus)
                            //        {
                            //            //var itemc = db.PaymentGatewayTransaction.FirstOrDefault(t => t.AcquirerNsu == item.nsuHost && t.Nsu == item.nsuSitef);
                            //            //var itemc = db.FirstOrDefault(t => t.AcquirerNsu == item.nsuHost);

                            if (transaction != null)
                            {
                                transaction.GatewayStatusId = (int)status;

                                if (saleTrans != null)
                                {
                                    saleTrans.SaleStatusId = salstatus;

                                    #region installments

                                    var installments = dbSaleInstallment.Where(s => s.SaleId == saleTrans.SaleId).ToList();

                                    foreach (var parcel in installments)
                                    {
                                        parcel.SaleStatusId = salstatus;

                                        updateSaleInstallment.Add(parcel);
                                    }

                                    #endregion

                                    updateSale.Add(saleTrans);
                                }

                                insertBuckUpdate.Add(transaction);

                            }
                        }
                    }
                }

                db.BulkInsert(insertBuck, o => o.AllowDuplicateKeys = true);

                foreach (var item in listSale)
                {
                    var gatewayTransaction = insertBuck.FirstOrDefault(t => t.AcquirerNsu == item.AcquirerTransactionKey && t.Nsu == item.TerminalNsu);

                    item.GatewayTransactionId = gatewayTransaction.GatewayTransactionId;
                }

                db.BulkInsert(listSale, o =>
                {
                    o.IncludeGraph = true;

                });

                db.BulkUpdate(insertBuckUpdate, o => o.AllowDuplicateKeys = true);
                db.BulkUpdate(updateSale, o => o.AllowDuplicateKeys = true);
                db.BulkUpdate(updateSaleInstallment, o => o.AllowDuplicateKeys = true);

                //trans.Commit();

                Console.WriteLine($"RUN:{CompanyId} -{elements.transactions.Count}");
                //}
                //catch (Exception ex)
                //{
                //    Console.WriteLine(ex.Message);

                //    if (ex.InnerException != null)
                //    {
                //        Console.WriteLine(ex.InnerException.Message);
                //    }

                //    trans.Rollback();
                //}
                //}
            }

            Running = false;
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine(ex.Message);

            //    Running = false;
            //}
        }
        private int GetStatusByGatewayCode(int gatewayCode, int defaultStatusCode)
        {
            int status = 1;

            switch (gatewayCode)
            {
                case 1:
                    status = defaultStatusCode;
                    break;
                case 2:
                    status = 4;
                    break;
                case 3:
                    status = 7;
                    break;
            }

            return status;
        }

        public StatusEnun GetStatus(string messageCode)
        {
            var status = new StatusEnun();

            switch (messageCode)
            {
                case "1":
                    status = StatusEnun.Aprovada;
                    break;

                case "2":
                    status = StatusEnun.Cancelada;
                    break;

                case "3":
                    status = StatusEnun.Negada;
                    break;
            }

            return status;
        }
    }
}
