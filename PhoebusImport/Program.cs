using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Core.EntityClient;
using System.Data.Entity.Validation;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BaseReader.Importer;
using BaseReader.Services;
using BaseReader.Ultility;
using PhoebusReader.Api;
using PhoebusReader.Api.Models;
using RestEase;
using ServiceStack.MiniProfiler.Data;
using SplitCommon.Models;
using StackExchange.Redis;
using StackExchange.Redis.Extensions.Core;
using StackExchange.Redis.Extensions.Newtonsoft;
using Exception = System.Exception;

namespace PhoebusImport
{
    public class ThreadProcess
    {
        public Thread Thrd;
        private readonly IPhoebusApi _phoebusApi;
        private const int PageSize = 100;
        public string CompanyId { get; }
        public string Token { get; }
        public DateTime LastDate { get; }
        public DateTime RunDate { get; }
        public int GatewayId { get; }
        public bool Running { get; set; }
        public bool Error { get; set; }

        public bool _retroative { get; set; }
        public bool _retroativeMinutes { get; set; }


        public string Str = "";

        public ThreadProcess(IPhoebusApi phoebusApi, string companyId, string token, DateTime lastDate, DateTime runDate, int gatewayId, bool retroative = false, bool retroativeMinutes =false)
        {
            _phoebusApi = phoebusApi;
            CompanyId = companyId;
            Token = token;
            LastDate = lastDate;
            RunDate = runDate;
            GatewayId = gatewayId;
            _retroativeMinutes = retroativeMinutes;


                Thrd = new Thread(this.Run)
                {
                    Name = companyId
                };
          
            Running = true;

            Thrd.Start();
        }

        void Run()
        {
            lock (this)
            {
                try
                {
                    Execute();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);

                    if (ex.InnerException != null)
                    {
                        Console.WriteLine(ex.InnerException.Message);
                    }

                    Error = true;
                }
            }

            Running = false;
        }

        private void Execute()
        {
            //var last = RunDate.TimeOfDay;

            var runDate = new DateTime(RunDate.Year, RunDate.Month, RunDate.Day, RunDate.Hour, RunDate.Minute, 0, RunDate.Kind);
            var lastDate = new DateTime(LastDate.Year, LastDate.Month, LastDate.Day, LastDate.Hour, LastDate.Minute, 0, LastDate.Kind);

            var elements = ImportPayments(Token, CompanyId, runDate, lastDate.TimeOfDay, runDate.TimeOfDay);

            if (!_retroativeMinutes)
            {
                PendingTransactions(Token, CompanyId, LastDate);
                CalculateWaiting(CompanyId);
            }

            Console.WriteLine($"RUN:{CompanyId} -{elements}");
        }

        private int ImportPayments(string token, string companyId, DateTime date, TimeSpan initTime, TimeSpan finishTime)
        {
            var elements = 0;

            var header = $"Bearer {token}";

            var result = _phoebusApi.GetPaymentsNew(header, date.ToString("yyyy-MM-dd"), initTime.ToString(@"hh\:mm\:ss"), finishTime.ToString(@"hh\:mm\:ss"), PageSize, 1).Result;

            if (result.TotalElements > 0)
            {
                for (var i = 1; i < result.TotalPages + 1; i++)
                {
                    //try
                    //{
                    result = _phoebusApi.GetPaymentsNew(header, date.ToString("yyyy-MM-dd"), initTime.ToString(@"hh\:mm\:ss"), finishTime.ToString(@"hh\:mm\:ss"), PageSize, i).Result;

                    SaveResult(result, date, companyId);
                    //}
                    //catch (Exception ex)
                    //{
                    //    Console.WriteLine(ex.Message);

                    //}
                }
            }

            elements += result.TotalElements;

            return elements;

        }

        private int GetStaysByGatewayCode(string gatewayCode, int defaultStatusCode)
        {
            int status = 1;

            switch (gatewayCode)
            {
                case "1":
                    status = defaultStatusCode;
                    break;
                case "0":
                    status = 20;
                    break;
                case "3":
                    status = 7;
                    break;
                case "2":
                    status = 4;
                    break;
            }

            return status;
        }

        private void SaveResult(PhoebusApiResult<PaymentApiModelBasic> result, DateTime date, string companyId)
        {
            var saleService = new SplitCommon.Services.SaleService();
            var baseDb = new BaseReader.Context.new_conciliationEntities();
            var dataBase = baseDb.Company.FirstOrDefault(c => c.Code == companyId);

            var connectionString = $"metadata=res://*/Model.csdl|res://*/Model.ssdl|res://*/Model.msl;provider=System.Data.SqlClient;provider connection string=\"data source=bcpag-br-so.database.windows.net;initial catalog={dataBase.DefaultDatabase};user id=bcpag;password=#KFnOLTU3dZw;MultipleActiveResultSets=True;App=PhoebusService\"";
            var db = new SplitData.SplitDataEntities(connectionString);

            var list = new List<SplitData.PaymentGatewayTransaction>();
            var listSale = new List<SplitData.Sale>();
            var gatewayStatus = db.GatewayStatus.ToList();
            var acquirerPayment = baseDb.AcquirerPaymentGateway.Include("Acquirer").ToList();
            var saletypes = baseDb.SaleType.ToList();
            var brands = db.Brand.ToList();
            var sales = result.Content;

            var dbSales = db.PaymentGatewayTransaction.Where(t => (t.Date.Value.Year == date.Date.Year && t.Date.Value.Month == date.Date.Month && t.Date.Value.Day == date.Date.Day)).ToList();
            var dbSaleTransaction = db.Sale.Where(t => (t.TransactionDate.Value.Year == date.Date.Year && t.TransactionDate.Value.Month == date.Date.Month && t.TransactionDate.Value.Day == date.Date.Day)).ToList();
            var dbSaleInstallment = db.SaleInstallment.Where(t => (t.Sale.TransactionDate.Value.Year == date.Date.Year && t.Sale.TransactionDate.Value.Month == date.Date.Month && t.Sale.TransactionDate.Value.Day == date.Date.Day)).ToList();

            var statusResponse = db.AcquirerHostResponse.ToList();
            var afiliationGateway = baseDb.AfiliationGateway.FirstOrDefault(g => g.PaymentGatewayid == GatewayId && g.CompanyId == companyId);

            var updateSale = new List<SplitData.Sale>();
            var updateSaleInstallment = new List<SplitData.SaleInstallment>();
            var updateGatewayTransaction = new List<SplitData.PaymentGatewayTransaction>();

            var phoebusSales = sales.Where(t => t.ProductId != "004").OrderBy(a => a.PaymentDate).ToList();
            var phoebusSalesCancelation = sales.Where(t => t.ProductId == "004").OrderBy(a => a.PaymentDate).ToList();

            foreach (var item in phoebusSales)
            {
                //try
                //{
                var saleExists = dbSales.Any(p => p.AcquirerNsu == item.AcquirerNsu && p.Date.Value.Year == date.Date.Year && p.Date.Value.Month == date.Date.Month && p.Date.Value.Day == date.Date.Day);
                var saleTransactionExists = dbSaleTransaction.Any(p => p.AcquirerTransactionKey == item.AcquirerNsu && p.TransactionDate.Value.Year == date.Date.Year && p.TransactionDate.Value.Month == date.Date.Month && p.TransactionDate.Value.Day == date.Date.Day);

                Console.WriteLine(item.Nsu);

                //if (item.AcquirerNsu== "000026064448")
                //{
                //    var teste = "e";
                //}

                if (item.AcquirerNsu == "000044549107")
                {
                    var teste = "e";
                }


                if ((!saleExists) && !list.Any(s => s.AcquirerNsu == item.AcquirerNsu))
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


                    var acquirerDb = acquirerPayment.FirstOrDefault(a => a.PaymentGatewayid == GatewayId && a.Code == item.Acquirer);
                    var saletype = saletypes.FirstOrDefault(c => c.Code == productType);

                    var brandSplit = item.Brand.ToLower().Split(' ').ToList();

                    foreach (var brandsItem in brandSplit)
                    {
                        if (!string.IsNullOrEmpty(brandsItem))
                        {
                            switch (item.Brand.ToString().ToLower())
                            {
                                case "maestro":
                                    brandSplit.Add("mastercard");
                                    break;
                            }

                            break;
                        }
                    }

                    var brandDb = brands.FirstOrDefault(b => brandSplit.Contains(b.Name.ToLower()) && b.Active == true);

                    if (brandDb == null)
                    {
                        brandDb = brands.FirstOrDefault(b => b.Name.ToLower() == item.Brand.ToLower() && b.Active == true);
                    }

                    if (brandDb == null)
                    {
                        brandDb = brands.Where(b => b.BrandId == 2028).FirstOrDefault();
                    }

                    var cstZone = TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time");
                    var cstTime1 = TimeZoneInfo.ConvertTimeFromUtc(item.PaymentDate, cstZone);
                    var cstTime = Convert.ToDateTime(cstTime1.ToString("yyyy/MM/dd, HH:mm:ss"));

                    var payStatus = item.Status.ToString();
                    var status = gatewayStatus.FirstOrDefault(s => s.PaymentGatewayCode == payStatus && s.PaymentGatewayId == GatewayId);
                    var response = statusResponse.FirstOrDefault(s => s.Code == item.ResponseCode);


                    var clientTransaction = new SplitData.PaymentGatewayTransaction()
                    {
                        AcquirerNsu = item.AcquirerNsu,
                        AuthorizationNumber = item.AuthorizationNumber,
                        GatewayStatusId = status.GatewayStatusId,
                        Nsu = item.Nsu,
                        Parcels = item.Parcels,
                        PaymentGatewayId = GatewayId,
                        ResponseCode = item.ResponseCode,
                        TerminalSerialNumber = item.TerminalSerialNumber,
                        Value = item.Value,
                        Terminal = item.TefTerminal,
                        Date = cstTime,
                        HostResponse = item.ResponseCode,
                        HostResponseId = response?.Id,
                        InstallmentQtd = item.Parcels,
                        BrandId = brandDb.BrandId,
                        AcquirersId = acquirerDb.AcquirerId,
                        AuthorizationCode = item.AuthorizationNumber,
                        CaptureMode = item.CaptureChannel,
                        CardNumber = item.CardNumber,
                        EstablishmentCode = item.TefMerchant,
                        InfoTransaction = $"{item.Brand}-{item.ProductName}".ToLower(),
                        Mid = item.TefMerchant,
                        Product = item.ProductName,
                        TaxId = item.MerchantNationalId
                    };

                    list.Add(clientTransaction);

                    if (item.AcquirerNsu != null && !saleTransactionExists)
                    {
                        var sale = saleService.CreateSale(new SaleModel()
                        {
                            InstallmentQtd = item.Parcels,
                            AcquirerAmount = 0,
                            AcquirerAntecipatedAmount = 0,
                            AcquirerCodeId = null,
                            AcquirerConfirmed = false,
                            AcquirerPayDate = null,
                            AcquirerTransactionKey = item.AcquirerNsu,
                            Amount = item.Value,
                            AcquirersId = acquirerDb.AcquirerId,
                            AuthorizationCode = !string.IsNullOrEmpty(item.AuthorizationNumber) ? item.AuthorizationNumber : "-",
                            AuthorizedAmount = item.Value,
                            AuthorizedDate = cstTime,
                            BrandId = brandDb.BrandId,
                            CaptureMode = item.CaptureChannel,
                            CapturedAmount = item.Value,
                            CardExpirationDate = "",
                            GatewayStatusId = status.GatewayStatusId,
                            CardNumber = item.CardNumber,
                            TransactionDate = cstTime,
                            CashbackAmount = 0,
                            FinishedAt = cstTime,
                            FirstDigits = "",
                            HolderName = item.CardHolder,
                            International = false,
                            IsFraud = false,
                            LastDigits = "",
                            Mid = item.TefMerchant,
                            PaymentGatewayId = GatewayId,
                            RefundDate = null,
                            SaleOrigemId = null,
                            SaleTypeId = saletype.SaleTypeId,
                            StartedAt = cstTime,
                            StatusReason = item.ResponseCode,
                            TerminalNsu = item.Nsu,
                            Tid = "",
                            Terminal = new TerminalLogical()
                            {
                                LogicalNumber = item.TefTerminal,
                                SeriaNumber = item.TerminalSerialNumber,
                                TerminalType = item.TerminalType
                            },
                            Acquirer = new AcquirerModel()
                            {
                                AcquirerName = acquirerDb.Acquirer.Name

                            }
                        },
                        GetStaysByGatewayCode(status.PaymentGatewayCode, Convert.ToInt32(afiliationGateway.DefaultCode)), db, true, true);

                        if (sale != null)
                        {
                            listSale.Add(sale);
                        }
                        else
                        {
                            var teste = "";
                        }
                    }

                }
                else
                {
                    var teste = "";
                }
                //}
                //catch (Exception ex)
                //{
                //    throw ex;
                //}
            }

            db.BulkInsert(list);

            foreach (var item in listSale)
            {
                var gatewayTransaction = list.FirstOrDefault(t => t.AcquirerNsu == item.AcquirerTransactionKey && t.Nsu == item.TerminalNsu);

                item.GatewayTransactionId = gatewayTransaction.GatewayTransactionId;
            }

            db.BulkInsert(listSale, o => o.IncludeGraph = true);

            dbSales = db.PaymentGatewayTransaction.Where(t => (t.Date.Value.Year == date.Date.Year && t.Date.Value.Month == date.Date.Month && t.Date.Value.Day == date.Date.Day)).ToList();
            dbSaleTransaction = db.Sale.Where(t => (t.TransactionDate.Value.Year == date.Date.Year && t.TransactionDate.Value.Month == date.Date.Month && t.TransactionDate.Value.Day == date.Date.Day)).ToList();
            dbSaleInstallment = db.SaleInstallment.Where(t => (t.Sale.TransactionDate.Value.Year == date.Date.Year && t.Sale.TransactionDate.Value.Month == date.Date.Month && t.Sale.TransactionDate.Value.Day == date.Date.Day)).ToList();

            foreach (var item in phoebusSalesCancelation)
            {
                var transaction = dbSales.FirstOrDefault(t => t.Nsu == item.OriginalNsu);
                var saleTrans = dbSaleTransaction.FirstOrDefault(t => t.TerminalNsu == item.OriginalNsu);

                if (item.AcquirerNsu == "000037635902")
                {
                    var TESTE = "";
                }


                if (transaction != null)
                {
                    transaction.GatewayStatusId = 5;

                    if (saleTrans != null)
                    {
                        saleTrans.SaleStatusId = 4;

                        #region installments

                        var installments = dbSaleInstallment.Where(s => s.SaleId == saleTrans.SaleId).ToList();
                        foreach (var parcel in installments)
                        {
                            parcel.SaleStatusId = 4;

                            updateSaleInstallment.Add(parcel);
                        }

                        #endregion

                        updateSale.Add(saleTrans);
                    }
                    updateGatewayTransaction.Add(transaction);
                }
            }

            db.BulkUpdate(updateSaleInstallment, o => o.AllowDuplicateKeys = true);
            db.BulkUpdate(updateSale, o => o.AllowDuplicateKeys = true);
            db.BulkUpdate(updateGatewayTransaction, o => o.AllowDuplicateKeys = true);
        }

        private void CalculateWaiting(string companyId)
        {
            var baseDb = new BaseReader.Context.new_conciliationEntities();
            var dataBase = baseDb.Company.FirstOrDefault(c => c.Code == companyId);
            var afiliationGateway = baseDb.AfiliationGateway.FirstOrDefault(g => g.PaymentGatewayid == GatewayId && g.CompanyId == companyId);

            var connectionString = $"metadata=res://*/Model.csdl|res://*/Model.ssdl|res://*/Model.msl;provider=System.Data.SqlClient;provider connection string=\"data source=bcpag-br-so.database.windows.net;initial catalog={dataBase.DefaultDatabase};user id=bcpag;password=#KFnOLTU3dZw;MultipleActiveResultSets=True;App=PhoebusService\"";
            var db = new SplitData.SplitDataEntities(connectionString);

            if (Convert.ToInt32(afiliationGateway.DefaultCode) == 2)
            {
                using (var trans = db.Database.BeginTransaction())
                {
                    try
                    {
                        var result = db.SaleInstallment.Where(c => c.SaleStatusId == 2)
                        .GroupBy(g => new
                        {
                            g.Sale.ClientMerchantId
                        })
                        .Select(s => new
                        {
                            s.Key.ClientMerchantId,
                            TotalAmount = s.Sum(d => d.NetAmount)
                        })
                        .ToList();

                        var accountList = db.MerchantAccount.ToList();

                        foreach (var item in accountList)
                        {
                            try
                            {
                                Console.WriteLine(item.ClientMerchantId);

                                var amount = result.FirstOrDefault(m => m.ClientMerchantId == item.ClientMerchantId);

                                if (amount != null)
                                {
                                    item.WaitingFunds = Convert.ToDecimal(amount.TotalAmount);

                                    db.SaveChanges();
                                }
                                else
                                {
                                    item.WaitingFunds = Convert.ToDecimal(0);

                                    db.SaveChanges();
                                }
                            }
                            catch (Exception ed)
                            {

                            }
                        }

                        trans.Commit();
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                    }
                }
            }
        }

        public static DateTime StartOfDay(DateTime date)
        {
            return new DateTime(date.Year, date.Month, date.Day, 0, 0, 0, 0);
        }

        public static DateTime EndOfDay(DateTime date)
        {
            return new DateTime(date.Year, date.Month, date.Day, 23, 59, 59, 59);
        }

        public void PendingTransactions(string token, string companyId, DateTime lastDate)
        {
            //try
            //{
            var baseDb = new BaseReader.Context.new_conciliationEntities();
            var dataBase = baseDb.Company.FirstOrDefault(c => c.Code == companyId);

            var connectionString = $"metadata=res://*/Model.csdl|res://*/Model.ssdl|res://*/Model.msl;provider=System.Data.SqlClient;provider connection string=\"data source=bcpag-br-so.database.windows.net;initial catalog={dataBase.DefaultDatabase};user id=bcpag;password=#KFnOLTU3dZw;MultipleActiveResultSets=True;App=PhoebusService\"";
            var db = new SplitData.SplitDataEntities(connectionString);

            var gatewayStatus = db.GatewayStatus.ToList();
            var date = StartOfDay(lastDate);
            var finishTime = EndOfDay(lastDate);
            var afiliationGateway = baseDb.AfiliationGateway.FirstOrDefault(g => g.PaymentGatewayid == GatewayId && g.CompanyId == companyId);

            var dbSales = db.PaymentGatewayTransaction.Where(t => (t.Date.Value.Year == date.Date.Year && t.Date.Value.Month == date.Date.Month && t.Date.Value.Day == date.Date.Day) && t.PaymentGatewayId == GatewayId).ToList();
            var dbSaleTransaction = db.Sale.Where(t => (t.TransactionDate.Value.Year == date.Date.Year && t.TransactionDate.Value.Month == date.Date.Month && t.TransactionDate.Value.Day == date.Date.Day)).ToList();
            var dbSaleInstallment = db.SaleInstallment.Where(t => (t.Sale.TransactionDate.Value.Year == date.Date.Year && t.Sale.TransactionDate.Value.Month == date.Date.Month && t.Sale.TransactionDate.Value.Day == date.Date.Day)).ToList();

            var header = $"Bearer {token}";

            var listTransactions = new List<PaymentApiModelBasic>();

            var result = _phoebusApi.GetPaymentsNew(header, date.ToString("yyyy-MM-dd"), date.ToString(@"HH\:mm\:ss"), finishTime.ToString(@"HH\:mm\:ss"), PageSize, 1).Result;

            if (result.TotalElements > 0)
            {
                for (var i = 1; i < result.TotalPages + 1; i++)
                {
                    result = _phoebusApi.GetPaymentsNew(header, date.ToString("yyyy-MM-dd"), date.ToString(@"HH\:mm\:ss"), finishTime.ToString(@"HH\:mm\:ss"), PageSize, i).Result;

                    listTransactions.AddRange(result.Content);
                }
            }

            var updateSale = new List<SplitData.Sale>();
            var updateSaleInstallment = new List<SplitData.SaleInstallment>();
            var updateGatewayTransaction = new List<SplitData.PaymentGatewayTransaction>();

            foreach (var item in dbSales)
            {
                Console.WriteLine(item.Nsu);

                if (item.AcquirerNsu == "191577")
                {
                    var teste = "";
                }

                var sale = listTransactions.FirstOrDefault(t => t.Nsu == item.Nsu && t.AcquirerNsu == item.AcquirerNsu);

                var payStatus = sale.Status.ToString();
                var status = gatewayStatus.FirstOrDefault(s => s.PaymentGatewayCode == payStatus && s.PaymentGatewayId == GatewayId);

                if (item.GatewayStatusId != status.GatewayStatusId)
                {
                    item.GatewayStatusId = status.GatewayStatusId;

                    if (sale != null)
                    {
                        var saleTrans = dbSaleTransaction.FirstOrDefault(t => t.AcquirerTransactionKey == sale.AcquirerNsu || t.TerminalNsu == sale.Nsu);

                        if (sale != null && saleTrans != null)
                        {

                            saleTrans.SaleStatusId = GetStaysByGatewayCode(status.PaymentGatewayCode, Convert.ToInt32(afiliationGateway.DefaultCode));

                            var installments = dbSaleInstallment.Where(s => s.SaleId == saleTrans.SaleId).ToList();
                            foreach (var parcel in installments)
                            {
                                parcel.SaleStatusId = GetStaysByGatewayCode(status.PaymentGatewayCode, Convert.ToInt32(afiliationGateway.DefaultCode));

                                updateSaleInstallment.Add(parcel);
                            }

                            updateSale.Add(saleTrans);


                        }
                    }

                    updateGatewayTransaction.Add(item);
                }
            }

            db.BulkUpdate(updateGatewayTransaction);
            db.BulkUpdate(updateSaleInstallment, option => option.AllowDuplicateKeys = true);
            db.BulkUpdate(updateSale, option => option.AllowDuplicateKeys = true);
            //}
            //catch (Exception ex)
            //{
            //    throw ex;
            //}
        }
    }

    class Program : BaseImporterProgram
    {
        private const string Host = "https://phoebus.paystore.com.br/api/";
        static readonly int GatewayId = Convert.ToInt32(Importer.PaymentGatewayId);
        static IPhoebusApi _phoebusApi;

        static void Main(string[] args)
        {
            Z.EntityFramework.Extensions.LicenseManager.AddLicense("3197;101-veripag.com.br", "6c860078-2c00-9dc6-f1c1-b1f119e7b60f");

            var threadProcess = new List<ThreadProcess>();

            _phoebusApi = RestClient.For<IPhoebusApi>(Host);

            if (Importer.Active)
            {
                while (true)
                {
                    try
                    {
                        var nowDate = DateTime.Now;
                        var runDate = nowDate;
                        var lastRunDate = ImporterService.GetLastRunDate(Importer.ImporterId);

                        if (lastRunDate == null)
                        {
                            lastRunDate = StartOfDay(runDate);
                        }

                        if (lastRunDate.Value.Day < runDate.Day)
                        {
                            runDate = EndOfDay(Convert.ToDateTime(lastRunDate));
                        }

                        if (runDate.ToString("yyyy/MM/dd HH:mm:ss") == Convert.ToDateTime(lastRunDate).ToString("yyyy/MM/dd HH:mm:ss"))
                        {
                            lastRunDate = StartOfDay(Convert.ToDateTime(runDate.AddDays(1)));
                            runDate = nowDate;
                        }

                        var last10Min = Convert.ToDateTime(lastRunDate).AddMinutes(-15);

                        var gatewayService = new GatewayService();
                        var tokens = gatewayService.GetTokenByGatewayId(GatewayId).ToList();

                        foreach (var token in tokens)
                        {
                            Console.WriteLine($"Company: {token.CompanyId}");

                            var process = new ThreadProcess(_phoebusApi, token.CompanyId, token.Key, Convert.ToDateTime(lastRunDate), runDate, GatewayId,false,false);

                            threadProcess.Add(process);

                            while (threadProcess.Any(r => r.Running))
                            {
                                System.Threading.Thread.Sleep(15000);
                            }

                            threadProcess.Remove(process);

                            Console.WriteLine($"Company: {token.CompanyId} - REPROCESS");

                          var  process2 = new ThreadProcess(_phoebusApi, token.CompanyId, token.Key, last10Min, runDate, GatewayId,true, true);

                            threadProcess.Add(process2);

                            while (threadProcess.Any(r => r.Running))
                            {
                                System.Threading.Thread.Sleep(15000);
                            }

                            threadProcess.Remove(process2);



                        }

                        //while (threadProcess.Any(r => r.Running))
                        //{
                        //    System.Threading.Thread.Sleep(15000);
                        //}

                        ImporterService.WriteRunDate(Importer.ImporterId, runDate);
                        ImporterService.WriteHistory(Importer.ImporterId, 0, runDate, DateTime.UtcNow, 0);
                        Console.WriteLine($"Proxima execução as: {DateTime.Now.AddMilliseconds(600000)}");

                        System.Threading.Thread.Sleep(600000);
                    }
                    //catch (Exception ex)
                    //{
                    //    ImporterService.WriteError(Importer.ImporterId, "ERROR", ex.Message, ex.InnerException?.Message, ex.StackTrace);
                    //}
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);

                        if (ex.InnerException != null)
                        {
                            Console.WriteLine(ex.InnerException.Message);
                        }
                    }
                }
            }

            Console.Read();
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
}
