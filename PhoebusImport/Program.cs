using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using BaseReader.Importer;
using BaseReader.Services;
using Newtonsoft.Json.Linq;
using PhoebusReader.Api;
using PhoebusReader.Api.Models;
using RestEase;
using ServiceStack.Common;
using ServiceStack.OrmLite;
using ServiceStack.Text;
using ServiceStack.WebHost.Endpoints.Support.Markdown;
using SplitCommon.Models;
using Exception = System.Exception;

namespace PhoebusImport
{

    class Program : BaseImporterProgram
    {
        private const string Host = "https://phoebus.paystore.com.br/api/";
        static readonly int GatewayId = Convert.ToInt32(Importer.PaymentGatewayId);
        static IPhoebusApi _phoebusApi;

        static void Main(string[] args)
        {
            Z.EntityFramework.Extensions.LicenseManager.AddLicense("5817;101-brcash", "5842088f-3223-16b1-ffe9-95b540341b4a");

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


                        var gatewayService = new GatewayService();
                        var token = gatewayService.GetTokenByGatewayId(GatewayId).FirstOrDefault();

                        bool reprocess = false;
                        var message = $"PhoebusService - {lastRunDate.Value.ToString("dd-MM-yyyy")}";
                        lastRunDate = lastRunDate.Value.AddHours(-2);
                        var listDate = new List<DateTime>();


                        //getCanceled(token.Key, message, new DateTime(2023, 06, 12), 100);
                        //return;

                        if (!reprocess)
                        {
                            listDate.Add(runDate.Date);
                            var difDays = Convert.ToInt32((runDate.Date - lastRunDate.Value.Date).TotalDays);
                            for (int i = 0; i <= difDays; i++)
                            {
                                listDate.Add(lastRunDate.Value.AddDays(i).Date);
                            }
                            listDate = listDate.Distinct().OrderBy(x=>x).ToList();
                            foreach (var date in listDate)
                            {
                                 message = $"PhoebusService - {date.ToString("dd-MM-yyyy")}";
                                var finalDate = EndOfDay(date);

                                Console.WriteLine("Inserindoo vendas");
                                new ThreadProcess(_phoebusApi, token.CompanyId, token.Key, Convert.ToDateTime(date.Date), finalDate, GatewayId, message, false, false, false);

                                Console.WriteLine("Inserindo Pix");
                                message = $"PhoebusServicePix - {date.ToString("dd-MM-yyyy")}";
                                new ThreadProcess(_phoebusApi, token.CompanyId, token.Key, Convert.ToDateTime(date.Date), finalDate, GatewayId, message, true, false, false);
                            }
                        }
                        else
                        {
                            var frm = new frmReprocessar();
                            var doit = true;
                            while (doit)
                            {
                                frm.ShowDialog();
                                if (frm._valid)
                                    doit = false;

                            }
                            var datIni = frm._dtIni;
                            var dtHoje = frm._dtFim;


                            for (int i = 0; i < (dtHoje - datIni).TotalDays; i++)
                            {
                                listDate.Add(datIni.AddDays(i));
                            }

                            foreach (var date in listDate)
                            {
                                message = $"PhoebusServiceReprocess - {date.ToString("dd-MM-yyyy")}";

                                Console.WriteLine(message);

                                var finalDate = EndOfDay(date);

                                Console.WriteLine("Inserindoo vendas");
                                new ThreadProcess(_phoebusApi, token.CompanyId, token.Key, Convert.ToDateTime(date.Date), finalDate, GatewayId, message, false, false, false);

                                //Console.WriteLine("Inserindo Pix");
                                //message = $"PhoebusServicePix - {lastRunDate.Value.ToString("dd-MM-yyyy")}";

                                //new ThreadProcess(_phoebusApi, token.CompanyId, token.Key, Convert.ToDateTime(date.Date), finalDate, GatewayId, message + "Pix", true, false, false);

                            }

                            Console.WriteLine("Pressione qualquer tecla para sair...");
                            Console.ReadKey();
                            Environment.Exit(0);
                        }

                        //while (threadProcess.Any(r => r.Running))
                        //{
                        //    System.Threading.Thread.Sleep(15000);
                        //}

                        ImporterService.WriteRunDate(Importer.ImporterId, runDate);
                        ImporterService.WriteHistory(Importer.ImporterId, 0, runDate, DateTime.UtcNow, 0);
                        Console.WriteLine($"Proxima execução as: {DateTime.Now.AddMilliseconds(1000 * 60 * 5)}");
                        GC.Collect();

                        System.Threading.Thread.Sleep(1000 * 60 * 5);
                        GC.Collect();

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

        public static void getCanceled(string token, string _message, DateTime date, int PageSize = 100)
        {

            var inicialDate = new DateTime(2023, 01, 01);
            var today = DateTime.Now.Date;
            var diffDays = (today - inicialDate).TotalDays + 1;
            var listOcurrence = new List<string>();
            listOcurrence.Add($"DtPesquisaPhoebus;NSU;TerminalNsu;SaleId;InstallmentId;NrParcela;Ec;DtCancelamentoUTC;DtCancelamento-3;DtTransacao;DtPagamento;Statusvenda;ValorBruto;ValorLiq;ValorAntecipado");
            var inicialM = inicialDate.Month;
            date = inicialDate;
            for (int ii = 0; ii < diffDays; ii++)
            {
                bool changeMonth = false;
                 inicialM = date.Month;


                date = inicialDate.AddDays(ii).Date;
                var finalM = date.Month;

                if (inicialM != finalM )
                {
                    File.AppendAllLines($@"d:\VendasCanceladasPhoebus-{inicialM}.csv", listOcurrence);
                    listOcurrence.Clear();
                    listOcurrence.Add($"DtPesquisaPhoebus;NSU;TerminalNsu;SaleId;InstallmentId;NrParcela;Ec;DtCancelamentoUTC;DtCancelamento-3;DtTransacao;DtPagamento;Statusvenda;ValorBruto;ValorLiq;ValorAntecipado");
                }


                _message = $"Dia {date}";
                var header = $"Bearer {token}";
                Console.WriteLine($"{_message} - Carregando Vendas phoebus");
                var result = _phoebusApi.GetPaymentsNew(header, date.ToString("yyyy-MM-dd"), "00:00:00", "23:59:59", PageSize, 1).Result;
                var list = new List<PaymentApiModelBasic>();
                list.AddRange(result.Content);
                int count = 1;
                int totalPages = result.TotalPages;
                Console.WriteLine($"{_message} - {count++}/{totalPages} - Carregando vendas phoebus");

                if (result.TotalPages > 1)
                {
                    for (var i = 2; i < result.TotalPages + 1; i++)
                    {
                        Console.WriteLine($"{_message} - {count++}/{totalPages} - Carregando vendas phoebus");
                        list.AddRange(_phoebusApi.GetPaymentsNew(header, date.ToString("yyyy-MM-dd"), "00:00:00", "23:59:59", PageSize, i).Result.Content);
                    }
                }
                var cancel = list.Where(x => x.ProductId == "004").ToList();
                var allOriginalNsu = cancel.Select(x => x.OriginalNsu).Distinct().ToList();
                var allOriginalDate = cancel.Select(x => x.OriginalDate.AddHours(-3).Date).Distinct().ToList();
                var firstDate = allOriginalDate.OrderBy(x => x).FirstOrDefault();
                var lastDate = allOriginalDate.OrderByDescending(x => x).FirstOrDefault();

                var db = new SplitData.SplitDataEntities();
                db.Database.CommandTimeout = 0;
                var lstStatus = new List<int?>() { 2, 5, 9 };
                var allSales = db.SaleInstallment
                    .Include(x => x.Sale)
                    .AsNoTracking()
                    .Where(x =>
                    DbFunctions.TruncateTime(x.Sale.TransactionDate) >= firstDate &&
                    DbFunctions.TruncateTime(x.Sale.TransactionDate) <= lastDate &&
                   lstStatus.Contains(x.SaleStatusId) &&
                   allOriginalNsu.Contains(x.Sale.TerminalNsu)
                    ).Select(x => new
                    {
                        x.SaleId,
                        x.InstallmentId,
                        x.InstalmentNumber,
                        x.PaymentDate,
                        x.AntecipationDate,
                        x.AntecipatedAmount,
                        x.GrossAmount,
                        x.NetAmount,

                        Sale = new
                        {
                            x.Sale.AcquirerTransactionKey,
                            x.Sale.TerminalNsu,
                            x.Sale.ClientMerchantId,
                            x.Sale.TransactionDate,
                        },
                        SaleStatus = new
                        {
                            x.SaleStatus.Name
                        }
                    }).ToList();

                if (!allSales.Any())
                    continue;

                foreach (var sale in allSales)
                {
                    var phoebsuSale = cancel.Where(x => x.OriginalNsu == sale.Sale.TerminalNsu).FirstOrDefault();
                    listOcurrence.Add($"{date};{sale.Sale.AcquirerTransactionKey};{sale.Sale.TerminalNsu};{sale.SaleId};{sale.InstallmentId};{sale.InstalmentNumber};{sale.Sale.ClientMerchantId};{phoebsuSale.PaymentDate};{phoebsuSale.PaymentDate.AddHours(-3)};{sale.Sale.TransactionDate};{sale.PaymentDate};{sale.SaleStatus.Name};{sale.GrossAmount};{sale.NetAmount};{sale.AntecipatedAmount}");
                }


            }
            if (listOcurrence.Any())
                File.AppendAllLines($@"d:\VendasCanceladasPhoebus-{inicialM}.csv", listOcurrence);


        }

    }
    public class ThreadProcess
    {
        public Thread Thrd;
        private readonly IPhoebusApi _phoebusApi;
        private const int PageSize = 100;
        public string CompanyId { get; }
        public string Token { get; }
        public string _message { get; }
        public DateTime LastDate { get; }
        public DateTime RunDate { get; }
        public int GatewayId { get; }
        public bool Running { get; set; }
        public bool Error { get; set; }
        public bool _Pix { get; set; }
        public bool _retroative { get; set; }
        public bool _retroativeMinutes { get; set; }


        public string Str = "";



        public ThreadProcess(IPhoebusApi phoebusApi, string companyId, string token, DateTime lastDate, DateTime runDate, int gatewayId, string message, bool pix, bool retroative = false, bool retroativeMinutes = false)
        {
            _phoebusApi = phoebusApi;
            CompanyId = companyId;
            Token = token;
            LastDate = lastDate;
            RunDate = runDate;
            GatewayId = gatewayId;
            _message = message;
            _retroative = retroative;
            _retroativeMinutes = retroativeMinutes;
            _Pix = pix;

            Thrd = new Thread(this.Run)
            {
                Name = companyId
            };

            Running = true;

            Thrd.Start();
            Thrd.Join();
            Thrd.Abort();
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

            var runDate = new DateTime(RunDate.Year, RunDate.Month, RunDate.Day, RunDate.Hour, RunDate.Minute, RunDate.Second, RunDate.Kind);
            var lastDate = new DateTime(LastDate.Year, LastDate.Month, LastDate.Day, LastDate.Hour, LastDate.Minute, LastDate.Second, LastDate.Kind);

            if (!_Pix)
                ImportPayments(Token, CompanyId, lastDate, lastDate.TimeOfDay, runDate.TimeOfDay);
            else
                ImportPaymentsPix(Token, CompanyId, lastDate.Date);

        }

        private int ImportPayments(string token, string companyId, DateTime date, TimeSpan initTime, TimeSpan finishTime)
        {
            var elements = 0;

            var header = $"Bearer {token}";

            Console.WriteLine($"{_message} - Carregando Vendas phoebus");
            var result = _phoebusApi.GetPaymentsNew(header, date.ToString("yyyy-MM-dd"), initTime.ToString(@"hh\:mm\:ss"), finishTime.ToString(@"hh\:mm\:ss"), PageSize, 1).Result;


            var list = new List<PaymentApiModelBasic>();
            list.AddRange(result.Content);
            int count = 1;
            int totalPages = result.TotalPages;
            Console.WriteLine($"{_message} - {count++}/{totalPages} - Carregando vendas phoebus");

            if (result.TotalPages > 1)
            {
                for (var i = 2; i < result.TotalPages + 1; i++)
                {
                    Console.WriteLine($"{_message} - {count++}/{totalPages} - Carregando vendas phoebus");

                    //try
                    //{
                    list.AddRange(_phoebusApi.GetPaymentsNew(header, date.ToString("yyyy-MM-dd"), initTime.ToString(@"hh\:mm\:ss"), finishTime.ToString(@"hh\:mm\:ss"), PageSize, i).Result.Content);

                    //}
                    //catch (Exception ex)
                    //{
                    //    Console.WriteLine(ex.Message);

                    //}
                }

            }
            if (list.Any())
                SaveResult(list.OrderBy(x => x.PaymentDate).ToList(), date, companyId);

            elements += result.TotalElements;

            return elements;

        }

        private int ImportPaymentsPix(string token, string companyId, DateTime date)
        {
            var elements = 0;

            var header = $"Bearer {token}";

            Console.WriteLine($"{_message} - Carregando Vendas phoebus");
            var result = _phoebusApi.GetPaymentsNewPix(header, date.ToString("yyyyMMddhhmmss"), PageSize, 0).Result;



            var list = new List<PaymentApiModelBasicPix>();
            list.AddRange(result.Content);

            int count = 1;
            int totalPages = result.TotalPages;

            if (result.TotalPages > 1)
            {
                for (var i = 1; i < result.TotalPages + 1; i++)
                {
                    Console.WriteLine($"{_message} - {count++}/{totalPages} - Carregando vendas phoebus");

                    //try
                    //{
                    list.AddRange(_phoebusApi.GetPaymentsNewPix(header, date.ToString("yyyyMMddhhmmss"), PageSize, i).Result.Content);

                    //}
                    //catch (Exception ex)
                    //{
                    //    Console.WriteLine(ex.Message);

                    //}
                }

            }

            SaveResultPix(list, date, companyId);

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

        private void SaveResult(List<PaymentApiModelBasic> result, DateTime date, string companyId)
        {
            var saleService = new SplitCommon.Services.SaleService();
            var baseDb = new BaseReader.Context.new_conciliationEntities();
            var dataBase = baseDb.Company.FirstOrDefault(c => c.Code == companyId);

            //var connectionString = $"metadata=res://*/Model.csdl|res://*/Model.ssdl|res://*/Model.msl;provider=System.Data.SqlClient;provider connection string=\"data source=bcpag-br-so.database.windows.net;initial catalog={dataBase.DefaultDatabase};user id=bcpag;password=#KFnOLTU3dZw;MultipleActiveResultSets=True;App=PhoebusService\"";
            var db = new SplitData.SplitDataEntities();
            var aaaa = result.Where(x => x.Value == 2).ToList();

            //System.IO.File.WriteAllText(@"D:\\vendas.txt", result.ToJson());

            db.Database.CommandTimeout = 0;
            Console.WriteLine($"{_message} - Carregando vendas da base");

            var insertGateway = new List<SplitData.PaymentGatewayTransaction>();
            var InsertSale = new List<SplitData.Sale>();
            var brands = db.Brand.AsNoTracking().ToList();
            var gatewayStatus = db.GatewayStatus.ToList();
            var acquirerPayment = baseDb.AcquirerPaymentGateway.AsNoTracking().Include("Acquirer").ToList();
            var saletypes = baseDb.SaleType.AsNoTracking().ToList();
            var sales = result;

            var phoebusSales = sales.Where(t => t.ProductId != "004").OrderBy(a => a.PaymentDate).ToList();
            var phoebusSalesCancelation = sales.Where(t => t.ProductId == "004").OrderBy(a => a.PaymentDate).ToList();
            int count = 1;
            int totalCOunt = phoebusSales.Count;

            var iniDate = phoebusSales.FirstOrDefault() != null ? phoebusSales.FirstOrDefault().PaymentDate : RunDate;


            var yesterday = date.AddHours(-3);

            var allPaymentGateways = db.PaymentGatewayTransaction
                .Where(x => x.PaymentGatewayId == GatewayId)
                .Where(x => DbFunctions.TruncateTime(x.Date) >= yesterday.Date)
                .Where(x => DbFunctions.TruncateTime(x.Date) <= date.Date)
                .ToList();

            var dbSaleInstallment = db.SaleInstallment
                .Include(x => x.Sale)
                .Include(x => x.SaleStatusHistorical)
                .Where(x => x.Sale.PaymentGatewayId == GatewayId)
                .Where(x => DbFunctions.TruncateTime(x.Sale.TransactionDate) >= yesterday.Date)
                .Where(x => DbFunctions.TruncateTime(x.Sale.TransactionDate) <= date.Date)
                .ToList();

            var dbSaleTransaction = dbSaleInstallment.Select(x => x.Sale).Distinct().ToList();


            var statusResponse = db.AcquirerHostResponse.AsNoTracking().ToList();
            var afiliationGateway = baseDb.AfiliationGateway.AsNoTracking().FirstOrDefault(g => g.PaymentGatewayid == GatewayId && g.CompanyId == companyId);

            var updateSale = new List<SplitData.Sale>();
            var updateSaleInstallment = new List<SplitData.SaleInstallment>();
            var updateGatewayTransaction = new List<SplitData.PaymentGatewayTransaction>();
            var insertHistoryStatus = new List<SplitData.SaleStatusHistorical>();

            //phoebusSales.Clear();
            foreach (var item in phoebusSales)
            {
                //try
                //{

                item.AcquirerNsu = item.AcquirerNsu ?? "";
                if(item.AcquirerNsu.Length < 12 && item.Acquirer == "10")
                {
                    item.AcquirerNsu = (item.AcquirerNsu ?? "").PadLeft(12, '0');
                }

                var cstZone = TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time");
                var cstTime1 = TimeZoneInfo.ConvertTimeFromUtc(item.PaymentDate, cstZone);
                var cstTime = Convert.ToDateTime(cstTime1.ToString("yyyy/MM/dd, HH:mm:ss"));

                var _authorizationCode = !string.IsNullOrEmpty(item.AuthorizationNumber) ? item.AuthorizationNumber : "-";

                var gatewayExists = allPaymentGateways
                    .Where(x => item.AcquirerNsu.Contains(x.AcquirerNsu ?? ""))
                    .Where(x => x.Date.Value.Date == date.Date)
                    .Any();


                var saleTransactionExists = dbSaleTransaction.Any(p => p.AuthorizationCode == _authorizationCode && item.AcquirerNsu.Contains(p.AcquirerTransactionKey ?? "") && p.TransactionDate.Value.Date == date.Date);

                Console.WriteLine($"{_message} - {count++}/{totalCOunt} - {item.Nsu}");

                if (cstTime.Date != date.Date)
                {
                    gatewayExists = allPaymentGateways.Any(p => item.AcquirerNsu.Contains(p.AcquirerNsu ?? "") && p.Date.Value.Date == cstTime.Date);
                    saleTransactionExists = dbSaleTransaction.Any(p => p.AuthorizationCode == _authorizationCode && item.AcquirerNsu.Contains(p.AcquirerTransactionKey ?? "") && p.TransactionDate.Value.Date == cstTime.Date);

                    if (cstTime < yesterday)
                    {
                        gatewayExists = db.PaymentGatewayTransaction.Any(p => item.AcquirerNsu.Contains(p.AcquirerNsu ?? "") && DbFunctions.TruncateTime(p.Date) == cstTime.Date);
                        saleTransactionExists = db.Sale
                            .Any(p => p.AuthorizationCode == _authorizationCode && item.AcquirerNsu.Contains(p.AcquirerTransactionKey ?? "") && DbFunctions.TruncateTime(p.TransactionDate) == cstTime.Date);
                    }

                }

                #region preenchendo valores 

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
                            case "maestrocp":
                                brandSplit.Add("mastercard");
                                break;
                        }

                        break;
                    }
                }

                if ((item.Brand ?? "").ToLower().Contains("elo"))
                {
                    brandSplit = new List<string>
                    {
                        "elo"
                    };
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



                var payStatus = item.Status.ToString();
                var status = gatewayStatus.FirstOrDefault(s => s.PaymentGatewayCode == payStatus && s.PaymentGatewayId == GatewayId);
                var response = statusResponse.FirstOrDefault(s => s.Code == item.ResponseCode);

                if (response == null)
                    response = statusResponse.FirstOrDefault();

                if (response.Code.Length > 6)
                    response = statusResponse.FirstOrDefault();

                #endregion

                if (!gatewayExists && !insertGateway.Any(s => item.AcquirerNsu.Contains(s.AcquirerNsu ?? "")) && !saleTransactionExists)
                {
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
                        HostResponse = response.Code,
                        HostResponseId = response?.Id,
                        InstallmentQtd = item.Parcels,
                        BrandId = brandDb.BrandId,
                        AcquirersId = acquirerDb.AcquirerId,
                        AuthorizationCode = item.AuthorizationNumber,
                        CaptureMode = item.CaptureChannel,
                        CardNumber = item.CardNumber,
                        EstablishmentCode = item.MerchantNationalId,
                        InfoTransaction = $"{item.Brand}-{item.ProductName}".ToLower(),
                        Mid = item.TefMerchant,
                        Product = item.ProductName,
                        TaxId = item.MerchantNationalId
                    };

                    insertGateway.Add(clientTransaction);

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
                            doc = item.MerchantNationalId,
                            International = false,
                            IsFraud = false,
                            LastDigits = "",
                            Mid = item.TefMerchant,
                            PaymentGatewayId = GatewayId,
                            RefundDate = null,
                            SaleOrigemId = null,
                            SaleTypeId = saletype.SaleTypeId,
                            StartedAt = cstTime,
                            StatusReason = response.Code,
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
                                AcquirerName = acquirerDb.Acquirer.Name,
                            }
                        },
                        GetStaysByGatewayCode(status.PaymentGatewayCode, Convert.ToInt32(afiliationGateway.DefaultCode)), db, true, item.Acquirer != "10", "PhoebusService" + (_retroative ? " reprocessar" : ""));

                        if (sale != null)
                        {
                            InsertSale.Add(sale);
                        }
                    }

                }
                else
                if (gatewayExists && (!saleTransactionExists && !InsertSale.Any(x => x.AuthorizationCode == _authorizationCode && item.AcquirerNsu.Contains(x.AcquirerTransactionKey ?? ""))))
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
                        doc = item.MerchantNationalId,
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
                        StatusReason = response.Code,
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
                      GetStaysByGatewayCode(status.PaymentGatewayCode, Convert.ToInt32(afiliationGateway.DefaultCode)), db, true, item.Acquirer != "10", "PhoebusService" + (_retroative ? " reprocessar" : ""));

                    if (sale != null)
                    {
                        InsertSale.Add(sale);
                    }
                    else
                    {
                        var teste = "";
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
            Console.WriteLine($"{_message} - Inserindo na gateway");

            db.BulkInsert(insertGateway, o =>
            {
                o.IncludeGraph = true;
                o.UnsafeMode = true;
            });

            count = 1;
            totalCOunt = InsertSale.Count;

            foreach (var item in InsertSale)
            {
                Console.WriteLine($"{_message} - {count++}/{totalCOunt} - Atribuindo Gateway a Sale");

                var gatewayTransaction = insertGateway.FirstOrDefault(t => item.AcquirerTransactionKey.Contains(t.AcquirerNsu ?? "") && t.Nsu == item.TerminalNsu);

                if (gatewayTransaction == null)
                    gatewayTransaction = allPaymentGateways.FirstOrDefault(t => item.AcquirerTransactionKey.Contains(t.AcquirerNsu ?? "") && t.Nsu == item.TerminalNsu); ;


                if (gatewayTransaction != null)
                    item.GatewayTransactionId = gatewayTransaction.GatewayTransactionId;
            }

            Console.WriteLine($"{_message} - Inserindo na Sale");

            InsertSale = InsertSale.Distinct().ToList();
            db.BulkInsert(InsertSale, o => o.IncludeGraph = true);

            db = new SplitData.SplitDataEntities();
            db.Database.CommandTimeout = 0;

            allPaymentGateways = db.PaymentGatewayTransaction
                  .AsNoTracking()
    .Where(t => DbFunctions.TruncateTime(t.Date) == date.Date).ToList();
            dbSaleInstallment = db.SaleInstallment
                  .Include(x => x.Sale)
                  .Include(x => x.SaleStatusHistorical)
                  .AsNoTracking()
          .Where(t => DbFunctions.TruncateTime(t.Sale.TransactionDate) == date.Date).ToList();

            allPaymentGateways = db.PaymentGatewayTransaction.Where(t => DbFunctions.TruncateTime(t.Date) == date.Date).ToList();
            dbSaleTransaction = dbSaleInstallment.Select(x => x.Sale).ToList();

            count = 1;
            totalCOunt = phoebusSalesCancelation.Count;
            foreach (var item in phoebusSalesCancelation)
            {
                Console.WriteLine($"{_message} - {count++}/{totalCOunt} - Cancelando a Sales");

                var cstZone = TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time");
                var cstTime1 = TimeZoneInfo.ConvertTimeFromUtc(item.OriginalDate, cstZone);
                var OriginalDate = Convert.ToDateTime(cstTime1.ToString("yyyy/MM/dd, HH:mm:ss"));

                var transaction = allPaymentGateways.FirstOrDefault(t => t.Nsu == item.OriginalNsu);
                var saleTrans = dbSaleTransaction.FirstOrDefault(t => t.TerminalNsu == item.OriginalNsu);

                if (OriginalDate.Date != date.Date)
                {

                    var pY = db.PaymentGatewayTransaction.FirstOrDefault(t => t.Nsu == item.OriginalNsu);
                    if (pY != null)
                        allPaymentGateways.Add(pY);

                    var siY = db.SaleInstallment
                 .Include(x => x.Sale)
                 .Include(x => x.SaleStatusHistorical)
                 .AsNoTracking().FirstOrDefault(t => t.Sale.TerminalNsu == item.OriginalNsu);

                    if (siY != null)
                    {
                        dbSaleInstallment.Add(siY);
                        dbSaleTransaction = dbSaleInstallment.Select(x => x.Sale).ToList();
                    }

                    transaction = allPaymentGateways.FirstOrDefault(t => t.Nsu == item.OriginalNsu);
                    saleTrans = dbSaleTransaction.FirstOrDefault(t => t.TerminalNsu == item.OriginalNsu);
                }


                if (item.OriginalNsu == "1026149998")
                {
                    var TESTE = "";
                }
                //else
                //    continue;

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
                            if (!parcel.SaleStatusHistorical.Any(x => x.SaleStatusId == parcel.SaleStatusId)
                             && !insertHistoryStatus.Any(x => x.InstallmentId == parcel.InstallmentId && x.SaleStatusId == parcel.SaleStatusId))

                            {
                                var historial = new SplitData.SaleStatusHistorical
                                {
                                    InstallmentId = parcel.InstallmentId,
                                    SaleId = parcel.SaleId,
                                    SaleStatusId = parcel.SaleStatusId.Value,
                                    UpdateTime = DateTime.Now.ToBrazilDateTime(),
                                    Description = $"Alterado por PhoebusService" + (_retroative ? " reprocessar" : "")
                                };
                                insertHistoryStatus.Add(historial);

                            }
                        }

                        #endregion

                        updateSale.Add(saleTrans);
                    }
                    updateGatewayTransaction.Add(transaction);
                }
            }

            Console.WriteLine($"{_message} - Inserindo na SaleInstallment");
            db.BulkUpdate(updateSaleInstallment, o => o.AllowDuplicateKeys = true);

            Console.WriteLine($"{_message} - Inserindo na Sale");
            db.BulkUpdate(updateSale, o => o.AllowDuplicateKeys = true);

            Console.WriteLine($"{_message} - Inserindo na Gateway");
            db.BulkUpdate(updateGatewayTransaction, o => o.AllowDuplicateKeys = true);

            Console.WriteLine($"{_message} - Atualizando Status");
            db.BulkInsert(insertHistoryStatus, o =>
            {
                o.IncludeGraph = true;
                o.UnsafeMode = true;
            });
        }

        private void SaveResultPix(List<PaymentApiModelBasicPix> result, DateTime date, string companyId)
        {
            var saleService = new SplitCommon.Services.SaleService();
            var baseDb = new BaseReader.Context.new_conciliationEntities();
            var dataBase = baseDb.Company.FirstOrDefault(c => c.Code == companyId);

            //var connectionString = $"metadata=res://*/Model.csdl|res://*/Model.ssdl|res://*/Model.msl;provider=System.Data.SqlClient;provider connection string=\"data source=bcpag-br-so.database.windows.net;initial catalog={dataBase.DefaultDatabase};user id=bcpag;password=#KFnOLTU3dZw;MultipleActiveResultSets=True;App=PhoebusService\"";
            var db = new SplitData.SplitDataEntities();

            db.Database.CommandTimeout = 0;
            Console.WriteLine($"{_message} - Carregando vendas da base");

            var insertGateway = new List<SplitData.PaymentGatewayTransaction>();
            var InsertSale = new List<SplitData.Sale>();
            var brands = db.Brand.AsNoTracking().ToList();
            var gatewayStatus = db.GatewayStatus.ToList();
            var acquirerPayment = baseDb.AcquirerPaymentGateway.AsNoTracking().Include("Acquirer").ToList();
            var saletypes = baseDb.SaleType.AsNoTracking().ToList();
            var sales = result;

            var pixOk = sales.OrderBy(a => a.payment.processingDateTime).ToList();
            var pixCancel = sales.Where(x => x.payment.refunds != null).OrderBy(a => a.payment.processingDateTime).ToList();
            int count = 1;
            int totalCOunt = pixOk.Count;
            var yesterday = date.AddHours(-3);

            var allPaymentGateways = db.PaymentGatewayTransaction
                .Where(t => t.Date >= yesterday
                 && t.BrandId == 4000
                ).ToList();

            var dbSaleInstallment = db.SaleInstallment
                        .Include(x => x.Sale)
                        .Include(x => x.SaleStatusHistorical)
                        .AsNoTracking()
                .Where(t => t.Sale.TransactionDate >= yesterday && t.Sale.BrandId == 4000)
                .ToList();

            var dbSaleTransaction = dbSaleInstallment.Select(x => x.Sale).Distinct().ToList();

            var statusResponse = db.AcquirerHostResponse.AsNoTracking().ToList();
            var afiliationGateway = baseDb.AfiliationGateway.AsNoTracking().FirstOrDefault(g => g.PaymentGatewayid == GatewayId && g.CompanyId == companyId);

            var updateSale = new List<SplitData.Sale>();
            var updateSaleInstallment = new List<SplitData.SaleInstallment>();
            var updateGatewayTransaction = new List<SplitData.PaymentGatewayTransaction>();
            var insertHistoryStatus = new List<SplitData.SaleStatusHistorical>();



            //phoebusSales.Clear();
            foreach (var item in pixOk)
            {
                var cstZone = TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time");
                var cstTime1 = TimeZoneInfo.ConvertTimeFromUtc(item.payment.processingDateTime, cstZone);
                var cstTime = Convert.ToDateTime(cstTime1.ToString("yyyy/MM/dd, HH:mm:ss"));



                var _authorizationCode = !string.IsNullOrEmpty(item.payment.endToEndId) ? item.payment.endToEndId : "-";
                var gatewayExists = allPaymentGateways.Any(p => p.AcquirerNsu == item.appPixId && p.Date.Value.Date == date.Date);
                var saleTransactionExists = dbSaleTransaction.Any(p => p.AuthorizationCode == _authorizationCode && p.AcquirerTransactionKey == item.appPixId && p.TransactionDate.Value.Date == date.Date);

                Console.WriteLine($"{_message} - {count++}/{totalCOunt} - {item.appPixId}");

                if (cstTime.Date != date.Date)
                {
                    gatewayExists = db.PaymentGatewayTransaction.Any(p => p.AcquirerNsu == item.appPixId && DbFunctions.TruncateTime(p.Date) == cstTime.Date);
                    saleTransactionExists =
                        db.Sale
                        .Any(p => p.AuthorizationCode == _authorizationCode && p.AcquirerTransactionKey == item.appPixId && DbFunctions.TruncateTime(p.TransactionDate) == cstTime.Date);

                }

                if (cstTime.Date != date.Date)
                {
                    gatewayExists = allPaymentGateways.Any(p => p.AcquirerNsu == item.appPixId && p.Date.Value.Date == cstTime.Date);
                    saleTransactionExists = dbSaleTransaction.Any(p => p.AuthorizationCode == _authorizationCode && p.TransactionDate.Value.Date == cstTime.Date);

                    if (cstTime < yesterday)
                    {
                        gatewayExists = db.PaymentGatewayTransaction.Any(p => p.AcquirerNsu == item.appPixId && DbFunctions.TruncateTime(p.Date) == cstTime.Date);
                        saleTransactionExists =
                            db.Sale
                            .Any(p => p.AuthorizationCode == _authorizationCode && p.AcquirerTransactionKey == item.appPixId && DbFunctions.TruncateTime(p.TransactionDate) == cstTime.Date);

                    }

                }



                #region preenchendo valores 

                var brandDb = brands.FirstOrDefault(b => b.BrandId == 4000);

                if (brandDb == null)
                    continue;


                #endregion

                if (!gatewayExists && !insertGateway.Any(s => s.AcquirerNsu == item.appPixId) && !saleTransactionExists)
                {
                    var Amount = Convert.ToDecimal(item.payment.amount);
                    var clientTransaction = new SplitData.PaymentGatewayTransaction()
                    {
                        AcquirerNsu = item.appPixId,
                        AuthorizationNumber = item.payment.endToEndId,
                        GatewayStatusId = 1,
                        Nsu = item.appPixId,
                        Parcels = 1,
                        PaymentGatewayId = GatewayId,
                        ResponseCode = "0",
                        TerminalSerialNumber = item.equipment.equipmentSerialNumber,
                        Value = Convert.ToDecimal(item.payment.amount),
                        Terminal = item.equipment.equipmentSerialNumber,
                        Date = cstTime,
                        HostResponse = "00",
                        HostResponseId = 1,
                        InstallmentQtd = 1,
                        BrandId = brandDb.BrandId,
                        AcquirersId = 1015,
                        AuthorizationCode = item.payment.endToEndId,
                        CaptureMode = "POS",
                        CardNumber = null,
                        EstablishmentCode = "",
                        InfoTransaction = $"{brandDb.Name}".ToLower(),
                        Mid = "",
                        Product = brandDb.Name,
                        TaxId = ""
                    };

                    insertGateway.Add(clientTransaction);

                    if (item.appPixId != null && !saleTransactionExists)
                    {
                        var sale = saleService.CreateSale(new SaleModel()
                        {
                            InstallmentQtd = 1,
                            AcquirerAmount = 0,
                            AcquirerAntecipatedAmount = 0,
                            AcquirerCodeId = null,
                            AcquirerConfirmed = false,
                            AcquirerPayDate = null,
                            AcquirerTransactionKey = item.appPixId,
                            Amount = Convert.ToDecimal(item.payment.amount),
                            AcquirersId = 1015,
                            AuthorizationCode = !string.IsNullOrEmpty(item.payment.endToEndId) ? item.payment.endToEndId : "-",
                            AuthorizedAmount = Convert.ToDecimal(item.payment.amount),
                            AuthorizedDate = cstTime,
                            BrandId = brandDb.BrandId,
                            CaptureMode = "POS",
                            CapturedAmount = Convert.ToDecimal(item.payment.amount),
                            CardExpirationDate = "",
                            GatewayStatusId = 1,
                            CardNumber = "",
                            TransactionDate = cstTime,
                            CashbackAmount = 0,
                            FinishedAt = cstTime,
                            FirstDigits = "",
                            HolderName = "",
                            International = false,
                            IsFraud = false,
                            LastDigits = "",
                            Mid = "",
                            PaymentGatewayId = GatewayId,
                            RefundDate = null,
                            SaleOrigemId = null,
                            SaleTypeId = 1,
                            SaleTypeName = "pix",
                            StartedAt = cstTime,
                            StatusReason = "00",
                            TerminalNsu = item.appPixId,
                            Tid = "",
                            Terminal = new TerminalLogical()
                            {
                                LogicalNumber = item.equipment.equipmentSerialNumber,
                                SeriaNumber = item.equipment.equipmentSerialNumber,
                                TerminalType = item.equipment.equipmentSerialNumber
                            },
                            Acquirer = new AcquirerModel()
                            {
                                AcquirerName = "REDE"

                            }
                        },
                        GetStaysByGatewayCode("1", item.payment.refunds == null ? 2 : 4), db, true, true, "PhoebusServicePix" + (_retroative ? " reprocessar" : ""));

                        if (sale != null)
                        {
                            InsertSale.Add(sale);
                        }
                        else
                        {
                            var teste = "";
                        }
                    }

                }
                else
                if (gatewayExists && (!saleTransactionExists && !InsertSale.Any(x => x.AuthorizationCode == _authorizationCode && x.AcquirerTransactionKey == item.appPixId)))
                {
                    var Amount = Convert.ToDecimal(item.payment.amount);
                    var sale = saleService.CreateSale(new SaleModel()
                    {
                        InstallmentQtd = 1,
                        AcquirerAmount = 0,
                        AcquirerAntecipatedAmount = 0,
                        AcquirerCodeId = null,
                        AcquirerConfirmed = false,
                        AcquirerPayDate = null,
                        AcquirerTransactionKey = item.appPixId,
                        Amount = Convert.ToDecimal(item.payment.amount),
                        AcquirersId = 1015,
                        AuthorizationCode = !string.IsNullOrEmpty(item.payment.endToEndId) ? item.payment.endToEndId : "-",
                        AuthorizedAmount = Convert.ToDecimal(item.payment.amount),
                        AuthorizedDate = cstTime,
                        BrandId = brandDb.BrandId,
                        
                        CaptureMode = "POS",
                        CapturedAmount = Convert.ToDecimal(item.payment.amount),
                        CardExpirationDate = "",
                        GatewayStatusId = 1,
                        CardNumber = "",
                        TransactionDate = cstTime,
                        CashbackAmount = 0,
                        FinishedAt = cstTime,
                        FirstDigits = "",
                        HolderName = "",
                        International = false,
                        IsFraud = false,
                        LastDigits = "",
                        Mid = "",
                        PaymentGatewayId = GatewayId,
                        RefundDate = null,
                        SaleOrigemId = null,
                        SaleTypeId = 1,
                        SaleTypeName = "pix",
                        StartedAt = cstTime,
                        StatusReason = "00",
                        TerminalNsu = item.appPixId,
                        Tid = "",
                        Terminal = new TerminalLogical()
                        {
                            LogicalNumber = item.equipment.equipmentSerialNumber,
                            SeriaNumber = item.equipment.equipmentSerialNumber,
                            TerminalType = item.equipment.equipmentSerialNumber
                        },
                        Acquirer = new AcquirerModel()
                        {
                            AcquirerName = "REDE"

                        }
                    },
                        GetStaysByGatewayCode("1", item.payment.refunds == null ? 2 : 4), db, true, true, "PhoebusServicePix" + (_retroative ? " reprocessar" : ""));

                    if (sale != null)
                        InsertSale.Add(sale);
                }

            }
            Console.WriteLine($"{_message} - Inserindo na gateway");

            db.BulkInsert(insertGateway);
            count = 1;
            totalCOunt = InsertSale.Count;

            foreach (var item in InsertSale)
            {
                Console.WriteLine($"{_message} - {count++}/{totalCOunt} - Atribuindo Gateway a Sale");

                var gatewayTransaction = insertGateway.FirstOrDefault(t => t.AcquirerNsu == item.AcquirerTransactionKey && t.Nsu == item.TerminalNsu);

                if (gatewayTransaction == null)
                    gatewayTransaction = allPaymentGateways.FirstOrDefault(t => t.AcquirerNsu == item.AcquirerTransactionKey && t.Nsu == item.TerminalNsu); ;


                if (gatewayTransaction != null)
                    item.GatewayTransactionId = gatewayTransaction.GatewayTransactionId;
            }

            Console.WriteLine($"{_message} - Inserindo na Sale");

            InsertSale = InsertSale.Distinct().ToList();
            db.BulkInsert(InsertSale, o => o.IncludeGraph = true);

            db = new SplitData.SplitDataEntities();
            allPaymentGateways = db.PaymentGatewayTransaction.Where(t => DbFunctions.TruncateTime(t.Date) == date.Date).ToList();

            dbSaleInstallment = db.SaleInstallment
                       .Include(x => x.Sale)
                       .Include(x => x.SaleStatusHistorical)
                        .AsNoTracking()
               .Where(t => DbFunctions.TruncateTime(t.Sale.TransactionDate) == date.Date
               && t.Sale.BrandId == 4000).ToList();

            dbSaleTransaction = dbSaleInstallment.Select(x => x.Sale).Distinct().ToList();

            count = 1;
            totalCOunt = pixCancel.Count;
            foreach (var item in pixCancel)
            {
                Console.WriteLine($"{_message} - {count++}/{totalCOunt} - Cancelando a Sales");

                var transaction = allPaymentGateways.FirstOrDefault(t => t.Nsu == item.appPixId);
                var saleTrans = dbSaleTransaction.FirstOrDefault(t => t.TerminalNsu == item.appPixId);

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
                            if (!parcel.SaleStatusHistorical.Any(x => x.SaleStatusId == parcel.SaleStatusId)
                             && !insertHistoryStatus.Any(x => x.InstallmentId == parcel.InstallmentId && x.SaleStatusId == parcel.SaleStatusId))

                            {
                                var historial = new SplitData.SaleStatusHistorical
                                {
                                    InstallmentId = parcel.InstallmentId,
                                    SaleId = parcel.SaleId,
                                    SaleStatusId = parcel.SaleStatusId.Value,
                                    UpdateTime = DateTime.Now.ToBrazilDateTime(),
                                    Description = $"Alterado por PhoebusServicePix" + (_retroative ? " reprocessar" : "")
                                };
                                insertHistoryStatus.Add(historial);

                            }
                        }

                        #endregion

                        updateSale.Add(saleTrans);
                    }
                    updateGatewayTransaction.Add(transaction);
                }

            }

            Console.WriteLine($"{_message} - Inserindo na SaleInstallment");
            db.BulkUpdate(updateSaleInstallment, o => o.AllowDuplicateKeys = true);

            Console.WriteLine($"{_message} - Inserindo na Sale");
            db.BulkUpdate(updateSale, o => o.AllowDuplicateKeys = true);

            Console.WriteLine($"{_message} - Inserindo na Gateway");
            db.BulkUpdate(updateGatewayTransaction, o => o.AllowDuplicateKeys = true);

            Console.WriteLine($"{_message} - Atualizando Status");
            db.BulkInsert(insertHistoryStatus, o =>
            {
                o.IncludeGraph = true;
                o.UnsafeMode = true;
            });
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

            //var connectionString = $"metadata=res://*/Model.csdl|res://*/Model.ssdl|res://*/Model.msl;provider=System.Data.SqlClient;provider connection string=\"data source=bcpag-br-so.database.windows.net;initial catalog={dataBase.DefaultDatabase};user id=bcpag;password=#KFnOLTU3dZw;MultipleActiveResultSets=True;App=PhoebusService\"";
            var db = new SplitData.SplitDataEntities();

            var gatewayStatus = db.GatewayStatus.AsNoTracking().ToList();
            var date = StartOfDay(lastDate);
            var finishTime = EndOfDay(lastDate);
            var afiliationGateway = baseDb.AfiliationGateway.FirstOrDefault(g => g.PaymentGatewayid == GatewayId && g.CompanyId == companyId);

            var AllGateways = db.PaymentGatewayTransaction.Where(t => (t.Date.Value.Year == date.Date.Year && t.Date.Value.Month == date.Date.Month && t.Date.Value.Day == date.Date.Day) && t.PaymentGatewayId == GatewayId).ToList();
            var dbSaleTransaction = db.Sale.Include(x => x.SaleInstallment).Where(t => (t.TransactionDate.Value.Year == date.Date.Year && t.TransactionDate.Value.Month == date.Date.Month && t.TransactionDate.Value.Day == date.Date.Day)).ToList();
            var dbSaleInstallment = dbSaleTransaction.SelectMany(x => x.SaleInstallment);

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
            int count = 1;
            int TotalCount = AllGateways.Count;
            foreach (var item in AllGateways)
            {
                Console.WriteLine($"{_message} - {count++}/{TotalCount} - {item.Nsu}");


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
                                if (parcel.SaleStatusId == 4 || parcel.SaleStatusId == 5 || parcel.SaleStatusId == 9)
                                    continue;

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

}
