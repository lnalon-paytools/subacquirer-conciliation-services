
using GSurfReader.Api;
using GSurfReader.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using ServiceStack;
using ServiceStack.OrmLite;
using SplitData;
using SplitCommon.Models;
using System.Data.Entity;
using SplitCommon.Services;
using System.IO;
using BaseReader.Edi;
//using SplitData;

namespace GSurfReader
{
    public class ThreadProcess
    {
        public Thread Thrd;
        private readonly GSurfApiService _gSurfApiService;
        public string CompanyId { get; }
        public string _message { get; }
        public string Token { get; }
        public DateTime LastDate { get; }
        //public DateTime RunDate { get; }
        public int GatewayId { get; }

        public bool Running { get; set; }
        public bool _retroative { get; set; }
        //public IHubContext HubContext { get; }
        //private StackExchangeRedisCacheClient _CacheClient;

        public ThreadProcess(string companyId, string token, DateTime lastDate, DateTime runDate, int gatewayId, string message, bool retroative = false)
        {

            //getDupli();
            _gSurfApiService = new GSurfReader.Api.GSurfApiService();
            CompanyId = companyId;
            Token = token;
            LastDate = lastDate.Date;
            //RunDate = runDate;
            GatewayId = gatewayId;
            _message = message;
            _retroative = retroative;
            //_CacheClient = cacheClient;
            if (!retroative)
            {
                Thrd = new Thread(this.Run)
                {
                    Name = companyId
                };
            }
            else
            {
                Thrd = new Thread(this.Run)
                {
                    Name = companyId
                };
            }

            Running = true;

            Thrd.Start();
            Thrd.Join();
            Thrd.Abort();
        }

        void Run()
        {

            var saleService = new SplitCommon.Services.SaleService();
            var baseDb = new BaseReader.Context.new_conciliationEntities();
            baseDb.Database.CommandTimeout = 0;

            var dataBase = baseDb.Company.FirstOrDefault(c => c.Code == CompanyId);

            //var connectionString = $"metadata=res://*/Model.csdl|res://*/Model.ssdl|res://*/Model.msl;provider=System.Data.SqlClient;provider connection string=\"data source=bcpag-br-so.database.windows.net;initial catalog={dataBase.DefaultDatabase};user id=bcpag;password=#KFnOLTU3dZw;MultipleActiveResultSets=True;App=PhoebusService\"";
            var db = new SplitData.SplitDataEntities();
            var aas = db.Bank.FirstOrDefault();

            using (var trans = db.Database.BeginTransaction())
            {
                db.Database.CommandTimeout = 0;

                try
                {
                    //var db = new SplitEntities();
                    Console.WriteLine($"{_message} -  Listando vendas da Gsurf");
                    var elements = _gSurfApiService.SearchPayments(Token, LastDate);

                    Console.WriteLine($"{_message} -  Listando vendas da base");


                    var afiliationGateway = baseDb.AfiliationGateway.AsNoTracking().FirstOrDefault(g => g.PaymentGatewayid == GatewayId && g.CompanyId == CompanyId);
                    var statusResponse = db.AcquirerHostResponse.AsNoTracking().ToList();
                    var tronco = db.AcquirerMerchantCode.AsNoTracking().ToList();
                    var gatewayStatus = db.GatewayStatus.AsNoTracking().ToList();
                    var saletypes = baseDb.SaleType.AsNoTracking().ToList();

                    var salesdbList = db.PaymentGatewayTransaction
                        .Where(t => DbFunctions.TruncateTime(t.Date) == LastDate && t.PaymentGatewayId == GatewayId)
                        .ToList();
                    //var salesdbList = db.PaymentGatewayTransaction.Where(t => t.Date.Value.Year == LastDate.Year && t.Date.Value.Month == LastDate.Month && t.Date.Value.Day == LastDate.Day && t.PaymentGatewayId == GatewayId).ToList();
                    var dbSaleInstallment = db.SaleInstallment
                        .Include(x => x.Sale)
                        .Include(x => x.SaleStatusHistorical)
                        .Where(t => DbFunctions.TruncateTime(t.Sale.TransactionDate) == LastDate.Date).ToList();

                    var salesSdbList = dbSaleInstallment.Select(x => x.Sale).ToList();

                    var brands = db.Brand.AsNoTracking().ToList();
                    var acquirerPayment = baseDb.AcquirerPaymentGateway.AsNoTracking().Include(x => x.Acquirer).ToList();

                    var InsertPaymentGateway = new List<SplitData.PaymentGatewayTransaction>();
                    var UpdatePaymentGateway = new List<SplitData.PaymentGatewayTransaction>();
                    var updateSaleInstallment = new List<SplitData.SaleInstallment>();
                    var insertHistoryStatus = new List<SplitData.SaleStatusHistorical>();
                    var updateSale = new List<SplitData.Sale>();
                    var InsertSale = new List<SplitData.Sale>();

                    var TotalElements = elements.transacoes.Count;
                    int count = 0;
                    var assd = elements.transacoes.Where(x => x.horaTrn == "235947").FirstOrDefault();

                    foreach (var item in elements.transacoes)
                    {
                        var dateA = DateTime.ParseExact(item.dataTrn, "yyyyMMdd", new CultureInfo("pt-BR"));
                        count++;
                        if (!string.IsNullOrEmpty(item.nsuHost) && item.infoTransacao != "Consulta Conv Moeda DCC" && item.infoTransacao != "Abertura Pdv" && !item.infoTransacao.Contains("Estorno") && dateA.Date == LastDate.Date)
                        {
                            Console.WriteLine($"{_message} - {count}/{TotalElements} - NSU: {item.nsuHost}");


                            if (!string.IsNullOrEmpty(item.nsuHost))
                                if (item.nsuHost.Contains("000348891062"))
                                {

                                }
                                //else
                                //    continue;


                            if (string.IsNullOrEmpty(item.nsuHost) || item.nsuHost == "000000000000")
                                continue;

                            var time = DateTime.ParseExact(item.horaTrn, "HHmmss", CultureInfo.InvariantCulture);
                            var date = DateTime.ParseExact(item.dataTrn, "yyyyMMdd", new CultureInfo("pt-BR"));
                            var amountSale = Convert.ToDecimal(item.valor) / 100;
                            var transactionStatus = GetStatus(item.estado);
                            var cstTime = date + time.TimeOfDay;

                            var response = statusResponse.FirstOrDefault(s => s.Code == item.codResp);

                            if (item.produto == null)
                            {
                                continue;
                            }

                            var brandSplit = item.produto.ToLower().Split(' ').ToList();

                            foreach (var brandsItem in brandSplit)
                            {
                                if (!string.IsNullOrEmpty(brandsItem))
                                {
                                    switch (item.produto.ToString().ToLower())
                                    {
                                        case "maestro":
                                            brandSplit.Add("mastercard");
                                            break;
                                    }
                                    break;
                                }
                            }

                            if (item.produto.ToLower() == "consulta")
                            {
                                continue;
                            }


                            var brandDb = brands.FirstOrDefault(b => brandSplit.Contains(b.Name.ToLower()) && b.Active == true);

                            if (brandDb == null)
                            {
                                brandDb = brands.FirstOrDefault(b => b.Name.ToLower() == item.produto.ToLower() && b.Active == true);
                            }

                            if (brandDb == null)
                            {
                                brandSplit.Remove("card");
                                brandSplit.Remove("cred");
                                brandSplit.Remove("credito");
                                foreach (var br in brandSplit)
                                {
                                    brandDb = brands.FirstOrDefault(b => b.Name.ToLower().Contains(br) && b.Active == true);
                                    if (brandDb != null)
                                        break;
                                }
                            }


                            if (brandDb == null)
                                brandDb = brands.FirstOrDefault(b => b.BrandId == 2027);

                            if (brandDb == null)
                                continue;

                            var productType = "";
                            var productType2 = "";

                            if (item.produto.ToLower().Contains("voucher") || item.infoTransacao.ToLower().Contains("voucher"))
                            {
                                continue;
                            }

                            switch (item.infoTransacao)
                            {
                                case "Credito Parcelado":
                                    productType = "credit";
                                    break;
                                case "Compra Pix":
                                    productType = "debit";
                                    productType2 = "pix";
                                    break;
                                case "Debito a Vista":
                                    productType = "debit";
                                    break;
                                case "Credito":
                                    productType = "credit";
                                    break;
                                case "Credito a Vista":
                                    productType = "credit";
                                    break;
                                case "Credito Parcelado sem Juros":
                                    productType = "credit";
                                    break;
                                case "Compra Voucher":
                                    productType = "voucher";
                                    break;
                                case "Credito Parcelado com juros":
                                    productType = "credit";
                                    break;
                                case "Credito a Vista Off-line":
                                    productType = "credit";
                                    break;
                                case "Pre Autorizacao":
                                    productType = "credit";
                                    break;
                                case "Captura Pre Autorizacao":
                                    productType = "credit";
                                    break;
                                default:
                                    productType = "credit";
                                    break;
                            }

                            //if (string.IsNullOrEmpty(productType2))
                            //    continue;

                            bool isPix = false;
                            if (!string.IsNullOrEmpty(productType2))
                                isPix = true;

                            if (productType == "voucher" || productType == "Desfazimento Eletronico")
                            {
                                continue;
                            }

                            if (item.infoTransacao == "Desfazimento Eletronico")
                            {
                                continue;
                            }

                            var acquirerDb = acquirerPayment.FirstOrDefault(a => a.PaymentGatewayid == GatewayId && a.Code.ToLower() == item.descrRede.ToLower());

                            if (acquirerDb == null)
                            {
                                continue;
                            }

                            if (!string.IsNullOrEmpty(productType2))
                                if (acquirerDb.AcquirerId != 16)
                                    continue;

                            if (acquirerDb.AcquirerId == 16)
                                if (string.IsNullOrEmpty(productType2))
                                    continue;

                            var troncoFir = tronco.Where(t => t.Logical == item.codLojaSitef && t.Code == item.codEstabelecimento).FirstOrDefault();

                            if (troncoFir == null && acquirerDb.AcquirerId == 1)
                            {
                                continue;
                            }

                            var st = ((int)transactionStatus).ToString();
                            var statusGateway = gatewayStatus.FirstOrDefault(s => s.PaymentGatewayCode == st && s.PaymentGatewayId == GatewayId);
                            var saletype = saletypes.FirstOrDefault(c => c.Code == productType);
                            var saleGatewayExsts = new PaymentGatewayTransaction();
                            var saleExists = new Sale();


                            if (acquirerDb.AcquirerId == 1)
                            {
                                saleGatewayExsts = salesdbList.FirstOrDefault(t => t.AcquirersId == acquirerDb.AcquirerId && t.AcquirerMerchantCodeId == troncoFir.AcquirerMerchantCodeId && t.AcquirerNsu == item.nsuHost && t.AuthorizationCode == item.codAutorizacao && t.Date.Value.Year == date.Date.Year && t.Date.Value.Month == date.Date.Month && t.Date.Value.Day == date.Date.Day);
                                saleExists = salesSdbList.FirstOrDefault(t => t.AcquirersId == acquirerDb.AcquirerId && t.AcquirerMerchantCodeId == troncoFir.AcquirerMerchantCodeId && t.AcquirerTransactionKey == item.nsuHost && t.TransactionDate.Value.Year == date.Date.Year && t.TransactionDate.Value.Month == date.Date.Month && t.TransactionDate.Value.Day == date.Date.Day);
                            }
                            else
                            {
                                var aucod = item.codAutorizacao == null ? "-" : item.codAutorizacao;
                                saleGatewayExsts = salesdbList.FirstOrDefault(t => t.AcquirersId == acquirerDb.AcquirerId && t.AcquirerNsu == item.nsuHost && t.AuthorizationCode == item.codAutorizacao && t.Date.Value.Year == date.Date.Year && t.Date.Value.Month == date.Date.Month && t.Date.Value.Day == date.Date.Day);
                                saleExists = salesSdbList.FirstOrDefault(t => t.AcquirersId == acquirerDb.AcquirerId && t.AuthorizationCode == aucod && t.AcquirerTransactionKey == item.nsuHost && t.TransactionDate.Value.Year == date.Date.Year && t.TransactionDate.Value.Month == date.Date.Month && t.TransactionDate.Value.Day == date.Date.Day);
                            }
                            int? intNull = null;
                            if(string.IsNullOrEmpty(item.idCliente))
                            {

                            }

                            if (saleGatewayExsts == null && saleExists == null)
                            {
                                var transaction = new SplitData.PaymentGatewayTransaction()
                                {
                                    Terminal = item.idCliente,
                                    Acquirer = item.descrRede,
                                    AcquirerNsu = item.nsuHost,
                                    AuthorizationNumber = item.codAutorizacao,
                                    Date = cstTime,
                                    GatewayStatusId = statusGateway.GatewayStatusId,
                                    Nsu = item.nsuSitef,
                                    Parcels = Convert.ToInt32(item.numParcelas),
                                    ResponseCode = item.codResp,
                                    TerminalSerialNumber = item.numPdv,
                                    Value = amountSale,
                                    PaymentGatewayId = GatewayId,
                                    HostResponse = item.codResp,
                                    HostResponseId = response?.Id,
                                    InstallmentQtd = Convert.ToInt32(item.numParcelas),
                                    BrandId = brandDb.BrandId,
                                    AcquirersId = acquirerDb.AcquirerId,
                                    AuthorizationCode = item.codAutorizacao,
                                    CaptureMode = item.tipo,
                                    CardNumber = item.documento,
                                    EstablishmentCode = item.idCliente,
                                    InfoTransaction = $"{item.produto}-{item.infoTransacao}".ToLower(),
                                    Mid = item.idCliente,
                                    Product = item.produto,
                                    TaxId = item.cnpj,
                                    AquirerLogical = item.codLojaSitef,
                                    AcquirerCode = item.codEstabelecimento,
                                    AcquirerMerchantCodeId = troncoFir == null ? intNull : troncoFir.AcquirerMerchantCodeId
                                };

                                InsertPaymentGateway.Add(transaction);

                                #region Sale

                                if (saleExists == null)
                                {
                                    var sale = saleService.CreateSale(new SaleModel()
                                    {
                                        doc = item.idCliente,
                                        InstallmentQtd = Convert.ToInt32(item.numParcelas),
                                        AcquirerAmount = 0,
                                        AcquirerAntecipatedAmount = 0,
                                        AcquirerCodeId = null,
                                        AcquirerConfirmed = false,
                                        AcquirerPayDate = null,
                                        AcquirerTransactionKey = item.nsuHost,
                                        Amount = amountSale,
                                        AcquirersId = acquirerDb.AcquirerId,
                                        AuthorizationCode = !string.IsNullOrEmpty(item.codAutorizacao) ? item.codAutorizacao : "-",
                                        AuthorizedAmount = amountSale,
                                        AuthorizedDate = cstTime,
                                        BrandId = brandDb.BrandId,
                                        CaptureMode = item.modoEntrada,
                                        CapturedAmount = amountSale,
                                        CardExpirationDate = "",
                                        GatewayStatusId = statusGateway.GatewayStatusId,
                                        CardNumber = item.documento,
                                        TransactionDate = cstTime,
                                        CashbackAmount = 0,
                                        FinishedAt = cstTime,
                                        FirstDigits = "",
                                        HolderName = "",
                                        International = false,
                                        IsFraud = false,
                                        LastDigits = "",
                                        Mid = item.idCliente,
                                        PaymentGatewayId = GatewayId,
                                        RefundDate = null,
                                        SaleOrigemId = null,
                                        SaleTypeName = productType2,
                                        SaleTypeId = saletype.SaleTypeId,
                                        StartedAt = cstTime,
                                        StatusReason = !string.IsNullOrEmpty(item.codResp) ? item.codResp : "-",
                                        TerminalNsu = item.nsuSitef,
                                        Tid = "",
                                        Terminal = new TerminalLogical()
                                        {
                                            LogicalNumber = item.idCliente,
                                            SeriaNumber = item.numPdv,
                                            TerminalType = item.tipo
                                        },
                                        Acquirer = new AcquirerModel()
                                        {
                                            AcquirerName = acquirerDb.Acquirer.Name

                                        },
                                        AquirerLogical = troncoFir,

                                    },
                                    GetStatusByGatewayCode(Convert.ToInt32(statusGateway.PaymentGatewayCode), Convert.ToInt32(isPix ? 2 : afiliationGateway.DefaultCode)), db, afiliationGateway.FindWithSerial, afiliationGateway.FindWithLogical, "GsurfService" + (_retroative ? " Reprocessar" : ""));

                                    if (sale != null)
                                    {
                                        InsertSale.Add(sale);
                                    }
                                    else
                                    {
                                        var teste = "";
                                    }

                                }

                                #endregion

                            }
                            else
                            {
                                if (saleGatewayExsts != null && saleExists == null)
                                {
                                    var sale = saleService.CreateSale(new SaleModel()
                                    {
                                        doc = item.idCliente,
                                        InstallmentQtd = Convert.ToInt32(item.numParcelas),
                                        AcquirerAmount = 0,
                                        AcquirerAntecipatedAmount = 0,
                                        AcquirerCodeId = null,
                                        AcquirerConfirmed = false,
                                        AcquirerPayDate = null,
                                        AcquirerTransactionKey = item.nsuHost,
                                        Amount = amountSale,
                                        AcquirersId = acquirerDb.AcquirerId,
                                        AuthorizationCode = !string.IsNullOrEmpty(item.codAutorizacao) ? item.codAutorizacao : "-",
                                        AuthorizedAmount = amountSale,
                                        AuthorizedDate = cstTime,
                                        BrandId = brandDb.BrandId,
                                        CaptureMode = item.modoEntrada,
                                        CapturedAmount = amountSale,
                                        CardExpirationDate = "",
                                        GatewayStatusId = statusGateway.GatewayStatusId,
                                        CardNumber = item.documento,
                                        TransactionDate = cstTime,
                                        CashbackAmount = 0,
                                        FinishedAt = cstTime,
                                        FirstDigits = "",
                                        HolderName = "",
                                        International = false,
                                        IsFraud = false,
                                        LastDigits = "",
                                        Mid = item.idCliente,
                                        PaymentGatewayId = GatewayId,
                                        RefundDate = null,
                                        SaleOrigemId = null,
                                        SaleTypeName = productType2,
                                        SaleTypeId = saletype.SaleTypeId,
                                        StartedAt = cstTime,
                                        StatusReason = !string.IsNullOrEmpty(item.codResp) ? item.codResp : "-",
                                        TerminalNsu = item.nsuSitef,
                                        Tid = "",
                                        Terminal = new TerminalLogical()
                                        {
                                            LogicalNumber = item.idCliente,
                                            SeriaNumber = item.numPdv,
                                            TerminalType = item.tipo
                                        },
                                        Acquirer = new AcquirerModel()
                                        {
                                            AcquirerName = acquirerDb.Acquirer.Name

                                        },
                                        AquirerLogical = troncoFir,

                                    },
                                    GetStatusByGatewayCode(Convert.ToInt32(statusGateway.PaymentGatewayCode), Convert.ToInt32(isPix ? 2 : afiliationGateway.DefaultCode)), db, afiliationGateway.FindWithSerial, afiliationGateway.FindWithLogical, "GsurfService" + (_retroative ? " Reprocessar" : ""));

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
                                    if (!_retroative)
                                    {
                                        var transaction = salesdbList.FirstOrDefault(t => t.AcquirerNsu == item.nsuHost && t.Nsu == item.nsuSitef);
                                        var saleTrans = new Sale();
                                        var aucod = item.codAutorizacao == null ? "-" : item.codAutorizacao;

                                        if (acquirerDb.AcquirerId == 1)
                                            saleTrans = salesSdbList.FirstOrDefault(t => t.TerminalNsu == item.nsuSitef && t.AcquirerTransactionKey == item.nsuHost && t.AcquirerMerchantCodeId == troncoFir.AcquirerMerchantCodeId);
                                        else
                                            saleTrans = salesSdbList.FirstOrDefault(t => t.TerminalNsu == item.nsuSitef && t.AcquirerTransactionKey == item.nsuHost && t.AuthorizationCode == aucod);

                                        var status = GetStatus(item.estado);


                                        var salstatus = GetStatusByGatewayCode(Convert.ToInt32(statusGateway.PaymentGatewayCode), Convert.ToInt32(isPix ? 2 : afiliationGateway.DefaultCode));

                                        if (saleTrans != null)
                                        {
                                            if (transaction.GatewayStatusId != (int)status && saleTrans.SaleStatusId != salstatus)
                                            {
                                                if (transaction != null)
                                                {
                                                    transaction.GatewayStatusId = statusGateway.GatewayStatusId; //(int)status;

                                                    if (saleTrans != null)
                                                    {
                                                        if (saleTrans.SaleStatusId != 5 && saleTrans.SaleStatusId != 9)
                                                        {
                                                            if (string.IsNullOrEmpty(productType2))
                                                                if (salstatus == 1)
                                                                    saleTrans.SaleStatusId = salstatus;

                                                            #region installments

                                                            var installments = dbSaleInstallment.Where(s => s.SaleId == saleTrans.SaleId).ToList();

                                                            foreach (var parcel in installments)
                                                            {
                                                                if (parcel.SaleStatusId != 5 && parcel.SaleStatusId != 9)
                                                                {
                                                                    parcel.SaleStatusId = salstatus;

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
                                                                            Description = $"Alterado por GsurfService" + (_retroative ? " Reprocessar" : "")
                                                                        };
                                                                        insertHistoryStatus.Add(historial);
                                                                    }
                                                                }
                                                            }

                                                            #endregion

                                                            updateSale.Add(saleTrans);
                                                        }
                                                    }

                                                    UpdatePaymentGateway.Add(transaction);
                                                }
                                            }
                                        }
                                    }
                                }
                            }

                        }
                        else
                        if (item.infoTransacao.Contains("Estorno"))
                        {
                            Console.WriteLine($"{_message} - {count}/{TotalElements} - NSU: ");

                            var transaction = salesdbList.FirstOrDefault(t => t.AcquirerNsu == item.NsuHostOriginal);
                            var saleTrans = new Sale();
                            var aucod = item.codAutorizacao == null ? "-" : item.codAutorizacao;
                            saleTrans = salesSdbList.FirstOrDefault(t =>  t.AcquirerTransactionKey == item.NsuHostOriginal );


                            var status = GetStatus(item.estado);
                            //if (!string.IsNullOrEmpty(item.nsuHost))
                            //    if (item.nsuHost.Contains("001144887423"))
                            //    {

                            //    }
                            //    else
                            //        continue;

                            var salstatus = 4;

                            if (saleTrans != null)
                            {
                                if (transaction.GatewayStatusId != (int)status && saleTrans.SaleStatusId != salstatus)
                                {
                                    if (transaction != null)
                                    {
                                        transaction.GatewayStatusId = (int)status; //(int)status;

                                        if (saleTrans != null)
                                        {
                                            if (saleTrans.SaleStatusId != 5 && saleTrans.SaleStatusId != 9)
                                            {

                                                #region installments

                                                var installments = dbSaleInstallment.Where(s => s.SaleId == saleTrans.SaleId).ToList();

                                                foreach (var parcel in installments)
                                                {

                                                    if (parcel.SaleStatusId != 5 && parcel.SaleStatusId != 9)
                                                    {
                                                        saleTrans.SaleStatusId = salstatus;

                                                        parcel.SaleStatusId = salstatus;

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
                                                                Description = $"Alterado por GsurfService" + (_retroative ? " Reprocessar" : "")
                                                            };
                                                            insertHistoryStatus.Add(historial);
                                                        }
                                                    }
                                                }

                                                #endregion

                                                updateSale.Add(saleTrans);
                                            }
                                        }

                                        UpdatePaymentGateway.Add(transaction);
                                    }
                                }
                            }

                     
                        }
                        else
                            Console.WriteLine($"{_message} - {count}/{TotalElements} - NSU: ");


                    }
                    InsertPaymentGateway = InsertPaymentGateway.Distinct().ToList();

                    Console.WriteLine($"{_message} - Salvando Gateways");

                    db.BulkInsert(InsertPaymentGateway, o => o.AllowDuplicateKeys = true);
                    InsertSale = InsertSale.Distinct().ToList();
                    count = 1;
                    TotalElements = InsertSale.Count;
                    foreach (var item in InsertSale)
                    {

                        Console.WriteLine($"{_message} - {count++}/{TotalElements} - Atribuindo Gateway a Sale");

                        var gatewayTransaction = new PaymentGatewayTransaction();
                        var aucod = item.AuthorizationCode == "-" ? null : item.AuthorizationCode;

                        if (item.AcquirersId == 1)
                            gatewayTransaction = InsertPaymentGateway.FirstOrDefault(t => t.AcquirerMerchantCodeId == item.AcquirerMerchantCodeId && t.AcquirerNsu == item.AcquirerTransactionKey && t.Nsu == item.TerminalNsu);
                        else
                            gatewayTransaction = InsertPaymentGateway.FirstOrDefault(t => t.AuthorizationCode == aucod && t.AcquirerNsu == item.AcquirerTransactionKey && t.Nsu == item.TerminalNsu);

                        if (gatewayTransaction == null)
                        {
                            if (item.AcquirersId == 1)
                                gatewayTransaction = salesdbList.FirstOrDefault(t => t.AcquirerMerchantCodeId == item.AcquirerMerchantCodeId && t.AcquirerNsu == item.AcquirerTransactionKey && t.Nsu == item.TerminalNsu);
                            else
                                gatewayTransaction = salesdbList.FirstOrDefault(t => t.AuthorizationCode == aucod && t.AcquirerNsu == item.AcquirerTransactionKey && t.Nsu == item.TerminalNsu);
                        }


                        if (gatewayTransaction == null)
                        {
                            if (item.AcquirersId == 1)
                                gatewayTransaction = db.PaymentGatewayTransaction
                                    .FirstOrDefault(t => DbFunctions.TruncateTime(item.TransactionDate) == DbFunctions.TruncateTime(t.Date) && t.AcquirerMerchantCodeId == item.AcquirerMerchantCodeId && t.AcquirerNsu == item.AcquirerTransactionKey && t.Nsu == item.TerminalNsu);
                            else
                                gatewayTransaction = db.PaymentGatewayTransaction.FirstOrDefault(t => DbFunctions.TruncateTime(item.TransactionDate) == DbFunctions.TruncateTime(t.Date) && t.AuthorizationCode == aucod && t.AcquirerNsu == item.AcquirerTransactionKey && t.Nsu == item.TerminalNsu);
                        }

                        if (gatewayTransaction != null)
                            item.GatewayTransactionId = gatewayTransaction.GatewayTransactionId;
                    }
                    Console.WriteLine($"{_message} - Salvando Sales");

                    db.BulkInsert(InsertSale, o =>
                    {
                        o.IncludeGraph = true;

                    });

                    Console.WriteLine($"{_message} - Atualizando Gateway");
                    db.BulkUpdate(UpdatePaymentGateway, o => o.AllowDuplicateKeys = true);

                    Console.WriteLine($"{_message} - Atualizando Sales");
                    db.BulkUpdate(updateSale, o => o.AllowDuplicateKeys = true);

                    Console.WriteLine($"{_message} - Atualizando SaleInstallments");
                    db.BulkUpdate(updateSaleInstallment, o => o.AllowDuplicateKeys = true);

                    Console.WriteLine($"{_message} - Atualizando Status");
                    db.BulkInsert(insertHistoryStatus, o =>
                    {
                        o.IncludeGraph = true;
                        o.UnsafeMode = true;
                    });

                    trans.Commit();



                    statusResponse.Clear();
                    tronco.Clear();
                    gatewayStatus.Clear();
                    saletypes.Clear();
                    salesdbList.Clear();
                    salesSdbList.Clear();
                    dbSaleInstallment.Clear();
                    brands.Clear();
                    acquirerPayment.Clear();

                    InsertPaymentGateway.Clear();
                    insertHistoryStatus.Clear();
                    UpdatePaymentGateway.Clear();
                    updateSaleInstallment.Clear();
                    updateSale.Clear();
                    InsertSale.Clear();

                    Console.WriteLine($"{_message} - FIM");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"{_message} - {dataBase.Name}");
                    Console.WriteLine($"{_message} - {ex.Message}");
                    Console.WriteLine($"{_message} - {ex.Source}");
                    Console.WriteLine($"{_message} - {ex.StackTrace}");
                    Console.WriteLine($"{_message} - {ex.Data}");

                    if (ex.InnerException != null)
                    {
                        Console.WriteLine($"{_message} - {ex.InnerException?.Message}");
                        Console.WriteLine($"{_message} - {ex.InnerException?.StackTrace}");
                        Console.WriteLine($"{_message} - {ex.InnerException?.InnerException}");
                        Console.WriteLine($"{_message} - {ex.InnerException?.Data}");
                        Console.WriteLine($"{_message} - {ex.InnerException?.Source}");
                    }

                    trans.Rollback();

                    //Console.Read();
                }
            }

            Running = false;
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
                    status = 20;
                    break;
                case 3:
                    status = 7;
                    break;
                case 4:
                    status = 7;
                    break;
                case 5:
                    status = 4;
                    break;
            }

            return status;
        }

        public StatusEnun GetStatus(string messageCode)
        {
            var status = new StatusEnun();

            switch (messageCode)
            {
                case "CONFIRMADA_BACK_OFFICE":
                case "CONFIRMADA_ADMINISTRATIVO":
                case "CONFIRMADA_PDV":
                    status = StatusEnun.Confirmada;
                    break;

                case "AGUARDANDO_RESPOSTA_HOST":
                case "PENDENTE":
                case "DESCONHECIDO":
                case "PENDENTE_ENVIO_HOST_OFFLINE":
                    status = StatusEnun.Pendente;
                    break;

                case "CANCELADA_BACK_OFFICE":
                case "CANCELADA_ADMINISTRATIVA":
                case "CANCELADA_PDV":
                case "CANCELADA_TIMEOUT_HOST":
                    status = StatusEnun.Cancelada;
                    break;
                case "ESTORNADA":
                case "ESTORNADA_PARCIAL":
                case "DESFAZIMENTO_PENDENCIA_VISA":
                    status = StatusEnun.Estornada;
                    break;
                case "NEGADA":
                case "NEGADA_OFFLINE":
                    status = StatusEnun.Negada;
                    break;
            }

            return status;
        }


        public void getDupli()
        {
            var db = new SplitData.SplitDataEntities();

            db.Database.CommandTimeout = 0;
            Console.WriteLine("iniciando");

            var lstNsu = new List<string>() { "000010165185", "000010169149", "000010177761", "000010331165", "000011082563", "000011301113", "000011308477", "000011320533", "000011328683", "000011348925", "000011367365", "000011369251", "000011403137", "000011405117", "000011409293", "000011432609", "000011433369", "000011451165", "000011468701", "000011496269", "000011512247", "000011568025", "000011776411", "000011796247", "000011909963", "000011925519", "000011931981", "000011937899", "000011951859", "000011951931", "000012149551", "000012149899", "000012263841", "000012337069", "000012337575", "000012337701", "000012338181", "000012339129", "000012382823", "000012404145", "000012461089", "000012498441", "000012513589", "000012545101", "000012551823", "000012556517", "000012562189", "000012624973", "000012645265", "000012652627", "000012652911", "000012655559", "000012657407", "000012660971", "000012661967", "000012675299", "000012690935", "000012703327", "000012704721", "000012712297", "000012712601", "000012720523", "000012733345", "000012743257", "000012767071", "000012768289", "000012776011", "000012796045", "000012819637", "000012898233", "000012918345", "000013000043", "000013006489", "000013026129", "000013034243", "000013054087", "000013106001", "000013147633", "000013189471", "000013209481", "000013618971", "000013632385", "000013817551", "000013921233", "000013923097", "000013928979", "000013937909", "000013946931", "000013955801", "000013955865", "000013958783", "000013959291", "000013970899", "000013979889", "000014003697", "000014023731", "000014024581", "000014033101", "000014044509", "000014044739", "000014064335", "000014065803", "000014257489", "000014261685", "000014261711", "000014264235", "000014267515", "000014267555", "000014279555", "000014315931", "000014322821", "000014323641", "000014365975", "000014379925", "000014381769", "000014383047", "000014389899", "000014413067", "000014438649", "000014439575", "000014454737", "000014466021", "000014501463", "000014531395", "000014536159", "000014537927", "000014539351", "000014546469", "000014644425", "000014645113", "000014652451", "000014693125", "000014697167", "000014731377", "000014746547", "000014802807", "000014816669", "000014856137", "000015018371", "000015038387", "000015057223", "000015091077", "000015386919", "000015453407", "000015501177", "000015513523", "000015513553", "000015557265", "000015572461", "000015576309", "000015576501", "000015599033", "000015601145", "000015622823", "000015748443", "000015854953", "000015899415", "000016002103", "000016008813", "000016012097", "000016026111", "000016038947", "000016056435", "000016074829", "000016134397", "000016150257", "000016156319", "000016251801", "000016393433", "000016461147", "000016498867", "000016576411", "000016646861", "000016708677", "000016734691", "000016758363", "000017015597", "000017051515", "000017065255", "000017097933", "000017195221", "000017234287", "000017263103", "000017313199", "000017328203", "000017332465", "000017341119", "000017456629", "000017478717", "000017627307", "000017658989", "000017664895", "000017874207", "000018739925", "000018945593", "000019104735", "000019104835", "000019136271", "000019176207", "000019232567", "000019240059", "000019266221", "000019292305", "000019318033", "000019445837", "000019580375", "000019749499", "000019754667", "000020218071", "000020260165", "000125023571", "000125045425", "000125091661", "000125166859", "000125167563", "000125631063", "000125641217", "000125925573", "000125978939", "000126100255", "000126149405", "000126171277", "000126206373", "000126211335", "000126223307", "000126227179", "000126231337", "000126232265", "000126241295", "000126244967", "000126245125", "000126246623", "000126270937", "000126270957", "000126301713", "000126316909", "000126332531", "000126340521", "000126376291", "000126412433", "000126418149", "000126494319", "000126512481", "000126520703", "000126558555", "000126558577", "000126578335", "000126666405", "000126683147", "000126703495", "000126717187", "000126761595", "000126779863", "000126809839", "000126829371", "000126926175", "000126961837", "000126967833", "000127019311", "000127032661", "000127064119", "000127081879", "000127084957", "000127088333", "000127096515", "000127116193", "000127129975", "000127162335", "000127163709", "000127317775", "000127357197", "000127368823", "000127377029", "000127382977", "000127405949", "000127417923", "000127440595", "000127446511", "000127449325", "000127474495", "000127500341", "000127513453", "000127534963", "000127537079", "000127537117", "000127547469", "000127547475", "000127549597", "000127553933", "000127555795", "000127567747", "000127572081", "000127577561", "000127784241", "000127794025", "000127804533", "000127828533", "000127830391", "000127890257", "000127906045", "000127932555", "000127946275", "000127972119", "000128208703", "000128240625", "000128255921", "000128255951", "000128263779", "000128289773", "000128343071", "000128347005", "000128349095", "000128392027", "000128432969", "000128604111", "000128608907", "000128616113", "000128636013", "000128644619", "000128702981", "000128706983", "000128744183", "000128752005", "000128935173", "000128965225", "000129045747", "000129051523", "000129107561", "000129107563", "000129117473", "000129129457", "000129174379", "000129425293", "000129471791", "000129485383", "000129525363", "000129561327", "000129794649", "000129796203", "000129818049", "000129830503", "000129850641", "000129860265", "000129863401", "000129868545", "000129919977", "000129943021", "000129957763", "000129965899", "000129967035", "000129987691", "000130042941", "000130113813", "000130128731", "000130130439", "000130132461", "000130159705", "000130190227", "000130201607", "000130206213", "000130251489", "000130272431", "000130294923", "000130442589", "000130594491", "000130802213", "000130869147", "000130879131", "000130898867", "000130898899", "000130908807", "000131129753", "000131141757", "000131154223", "000131159693", "000131171701", "000131293299", "000131296019", "000131320953", "000131332799", "000131341047", "000131347237", "000131349265", "000131359033", "000131377263", "000131392549", "000131396693", "000131460477", "000131468717", "000131480935", "000131845795", "000132263767", "000132311613", "000132323579", "000132345379", "000132345487", "000132373191", "000132387185", "000132616245", "000132672135", "000132712121", "000132796067", "000132818743", "000132832803", "000132862621", "000132930427", "000133747785", "000134114599", "000134196425", "000134378855", "000134730205", "000250475067", "000250502817", "000250521805", "000250547871", "000250596581", "000250596695", "000250617201", "000250629083", "000250676437", "000250693953", "000250709175", "000251065003", "000251077671", "000251130911", "000251144781", "000251145575", "000251353027", "000251363829", "000251366973", "000251367879", "000251373033", "000251393243", "000251407371", "000251437773", "000251449149", "000251475219", "000251671845", "000251680637", "000251690719", "000251705997", "000251714547", "000251721787", "000251725151", "000251729089", "000251732589", "000251758615", "000251995373", "000252035343", "000252057307", "000252089545", "000252099441", "000252121661", "000252134915", "000252139805", "000252187879", "000252191183", "000252454385", "000252886887", "000252895255", "000252897395", "000252899571", "000252901959", "000252929631", "000252949889", "000252971619", "000253129039", "000253130481", "000253131559", "000253134225", "000253138845", "000253143055", "000253143373", "000253150917", "000253157735", "000253163075", "000253169431", "000253171695", "000253174567", "000253178561", "000253179137", "000253179961", "000253184383", "000253188407", "000253189585", "000253195157", "000253195237", "000253201361", "000253202689", "000253208631", "000253216071", "000253252465", "000253265497", "000253275681", "000253276889", "000253278937", "000253287589", "000253289081", "000253289515", "000253289883", "000253311879", "000253323099", "000253329939", "000253334691", "000253347503", "000253347687", "000253349793", "000253351297", "000253351373", "000253351741", "000253357303", "000253362567", "000253363021", "000253363363", "000253363513", "000253373193", "000253377525", "000253403271", "000253417419", "000253447085", "000253479939", "000253516543", "000253521735", "000253551177", "000253678137", "000253792907", "000253844447", "000253848567", "000253873807", "000253882447", "000253882631", "000253904515", "000253913797", "000253914523", "000253914543", "000253919819", "000253926449", "000253935709", "000253939961", "000253950533", "000253952341", "000253955537", "000253956403", "000253964989", "000253970985", "000253986213", "000253987897", "000253990871", "000253992191", "000254006117", "000254200591", "000254218305", "000254220785", "000254221017", "000254238579", "000254238969", "000254270863", "000254276187", "000254282231", "000254315081", "000254316507", "000254424913", "000254502261", "000254502897", "000254546095", "000254558139", "000254657151", "000254690871", "000254708105", "000254718913", "000254760719", "000254958535", "000254981507", "000254994095", "000255007183", "000255019357", "000255025287", "000255029143", "000255029481", "000255039927", "000255135339", "000255378821", "000255386197", "000255398493", "000255410705", "000255418183", "000255436469", "000255440049", "000255458757", "000255465257", "000255466427", "000255467159", "000255478365", "000255478437", "000255479131", "000255489051", "000255498191", "000255502133", "000255502921", "000255510009", "000255518055", "000255526573", "000255538633", "000255544381", "000255547261", "000255593169", "000255615883", "000255643623", "000255695755", "000255808235", "000255833769", "000255834245", "000255845007", "000255882591", "000255946147", "000256002591", "000256030577", "000256144257", "000256264125", "000256264207", "000256381337", "000256464401", "000256474285", "000256517051", "000256532469", "000256540631", "000256556335", "000256632417", "000256652607", "000256668333", "000256686669", "000256694079", "000257113005", "000257165413", "000257178097", "000257183979", "000257221217", "000257274785", "000257526731", "000257618157", "000258359489", "000375525841", "000375540413", "000375642357", "000375715933", "000376068309", "000376079453", "000376095423", "000376101235", "000376129325", "000376132335", "000376142259", "000376159307", "000376355525", "000376386389", "000376387751", "000376387841", "000376388151", "000376393247", "000376395985", "000376431451", "000376438045", "000376445483", "000376671493", "000376683619", "000376687987", "000376693709", "000376701467", "000376707369", "000376711485", "000376713985", "000376740011", "000376743305", "000376743673", "000376979655", "000376988047", "000377004489", "000377016529", "000377022373", "000377029653", "000377030467", "000377048505", "000377049217", "000377096107", "000377121103", "000377126881", "000377152489", "000377165115", "000377171133", "000377176061", "000377409787", "000377417241", "000377417973", "000377419803", "000377433731", "000377471731", "000377497597", "000377629499", "000377669153", "000377677617", "000377689269", "000377689291", "000377735401", "000377737449", "000377767033", "000377777503", "000377813273", "000377815863", "000377824053", "000377825185", "000377835677", "000377840701", "000377846529", "000377859185", "000377863749", "000377880123", "000377880623", "000377886141", "000377889751", "000377894555", "000377898371", "000377899935", "000377935817", "000377936837", "000377936847", "000377941547", "000377962225", "000377962703", "000378111967", "000378114425", "000378119851", "000378121629", "000378122437", "000378129659", "000378130563", "000378142127", "000378146153", "000378154355", "000378157525", "000378157889", "000378163427", "000378164665", "000378164689", "000378169327", "000378171629", "000378187313", "000378194627", "000378198151", "000378206389", "000378209797", "000378209929", "000378224139", "000378225231", "000378244515", "000378249677", "000378250637", "000378260003", "000378267381", "000378267701", "000378305293", "000378305747", "000378305929", "000378306623", "000378323255", "000378323655", "000378329471", "000378341227", "000378378011", "000378388447", "000378404445", "000378411795", "000378411943", "000378441469", "000378441573", "000378477059", "000378478343", "000378481439", "000378505279", "000378506225", "000378718057", "000378720557", "000378730999", "000378746009", "000378750865", "000378758479", "000378766109", "000378870029", "000378874355", "000379235809", "000379482985", "000379483041", "000379535841", "000379537013", "000379592429", "000379615761", "000379622535", "000379673897", "000379677903", "000379691611", "000379699819", "000379903001", "000379912529", "000379940451", "000379944203", "000379944255", "000379946695", "000379978363", "000379998141", "000379998279", "000379998613", "000380002757", "000380014087", "000380092517", "000380106395", "000380170333", "000380344365", "000380368181", "000380371697", "000380742049", "000380765905", "000380819523", "000380831473", "000380886945", "000380950617", "000380978689", "000381045683", "000381095881", "000381136125", "000381155707", "000381157905", "000381181497", "000381203835", "000381231711", "000381237259", "000381243103", "000381681481", "000381850307", "000381890999", "000382140943", "000382444167", "000382448953", "000382463303", "000382521043", "000382533893", "000382537085", "000382565099", "000382565197", "000382573633", "000382822303", "000382832071", "000382876491", "000382911905", "000383170489", "000383223535", "000383224011", "000383242481", "000383270235", "000383287437", "000383288267", "000383664257", "000383794001", "000501707409", "000501723319", "000502129529", "000502204939", "000502236685", "000502249353", "000502402413", "000502565997", "000502605853", "000502609399", "000502689239", "000502835511", "000502868405", "000502869431", "000502869713", "000502872907", "000502898809", "000502913049", "000502933033", "000502939395", "000502942837", "000502983615", "000502987141", "000502988751", "000503000983", "000503011209", "000503017519", "000503025445", "000503039391", "000503040857", "000503053527", "000503060269", "000503060859", "000503083129", "000503252151", "000503261633", "000503321079", "000503343551", "000503348025", "000503395523", "000503438805", "000503474583", "000503689911", "000503815587", "000503986873", "000504018811", "000504063457", "000504166541", "000504278945", "000504302217", "000504338173", "000505026455", "000505054379", "000505070205", "000505092295", "000505124057", "000505144139", "000505387533", "000505409421", "000505410873", "000505510535", "000505711113", "000505874629", "000505929717", "000506057347", "000506093935", "000506278333", "000506348325", "000506349005", "000506361999", "000506362597", "000506370505", "000506387141", "000506397123", "000506397387", "000506399867", "000506405357", "000506410717", "000506431577", "000506441923", "000506443231", "000506449859", "000506469023", "000506470399", "000506483965", "000506484233", "000506496751", "000506515665", "000506516233", "000506517321", "000506545571", "000506561881", "000506656767", "000506754337", "000506798019", "000506828239", "000506856011", "000506915043", "000507068663", "000507160439", "000507469299", "000507571829", "000507725671", "000507773179", "000507787749", "000507793037", "000507795659", "000507795821", "000507803663", "000507810869", "000507862735", "000508549721", "000508743903", "000508781675", "000508807047", "000508847213", "000508861311", "000508874749", "000508879363", "000508883155", "000508888825", "000508891075", "000508900971", "000508903473", "000508904485", "000508909499", "000508918183", "000508929191", "000508932987", "000508952183", "000508970943", "000508976943", "000509567653", "000509657041", "000509691647", "000509868591", "000509869215", "000509949995", "000509964461", "000510002293", "000510075725", "000510313073", "000510313631", "000510333605", "000510650507", "000510734417", "000510744205", "000510792071", "000511272871", "000511388979", "000511454607", "000511466627", "000511590415", "000625309637", "000626863583", "000626931999", "000626943989", "000626949235", "000626959917", "000626968953", "000627022853", "000627226767", "000627294049", "000627310393", "000627344191", "000627359435", "000627368187", "000627370271", "000627372069", "000627587615", "000627652697", "000627652709", "000627671167", "000627673123", "000627715003", "000627716797", "000627736847", "000627749297", "000627753473", "000627765275", "000627792795", "000627800953", "000627817373", "000628116935", "000628181793", "000628203623", "000628203689", "000628507067", "000628548905", "000628629833", "000628835807", "000628879621", "000628881679", "000629069153", "000629089045", "000629119173", "000629173013", "000629238911", "000629295459", "000629301563", "000629422907", "000629450747", "000629464861", "000629488583", "000629496671", "000629518495", "000629699629", "000629753803", "000629841421", "000629841713", "000629855495", "000629881717", "000629885527", "000630120685", "000630129611", "000630149727", "000630155915", "000630222519", "000630225803", "000630236201", "000630263725", "000630265855", "000630266357", "000630305147", "000630305445", "000630321663", "000630330607", "000630441475", "000630509927", "000630526687", "000630534437", "000630541075", "000630557037", "000630572981", "000630575159", "000630590547", "000630591477", "000630624043", "000630633001", "000630680319", "000630682301", "000630686205", "000630687797", "000630738081", "000630809243", "000630831379", "000630937351", "000631066825", "000631116363", "000631116601", "000631122811", "000631142619", "000631162477", "000631541259", "000631561949", "000631581449", "000631635131", "000631654629", "000631716047", "000631774205", "000631786505", "000631846947", "000631858605", "000631868605", "000631869123", "000631893217", "000631895177", "000631908499", "000631909067", "000631922631", "000631946481", "000631976773", "000631984591", "000631986925", "000632023619", "000632053635", "000632079481", "000632149275", "000632171139", "000632185009", "000632308899", "000632430357", "000632446475", "000632494167", "000632498063", "000632994621", "000633012429", "000633014255", "000633016327", "000633036477", "000633064897", "000633076227", "000633104023", "000633122023", "000633129677", "000633785583", "000633850997", "000633852955", "000633865851", "000633951533", "000634103231", "000634110215", "000634116433", "000634128333", "000634132621", "000634134319", "000634230713", "000634744917", "000634952345", "000635006457", "000635163175", "000635343237", "000635353679", "000635386791", "000635514167", "000635514727", "000636000131", "000636176163", "000750265665", "000750319739", "000750401709", "000750419659", "000750421671", "000750431643", "000751788529", "000751802171", "000751810415", "000752033043", "000752051027", "000752077989", "000752078757", "000752088683", "000752090843", "000752091003", "000752105933", "000752114759", "000752133961", "000752140931", "000752200459", "000752214557", "000752282391", "000752282749", "000752306669", "000752308531", "000752312397", "000752336285", "000752360469", "000752406311", "000752410201", "000752410337", "000752415965", "000752422109", "000752423851", "000752658591", "000752661057", "000752661825", "000752674147", "000752696365", "000752707155", "000752710039", "000752711553", "000752717357", "000752721917", "000752732827", "000752763009", "000752789761", "000752798821", "000752804293", "000752804491", "000752812955", "000752813889", "000752820251", "000752821121", "000752829145", "000752844403", "000752868195", "000753066791", "000753068723", "000753094635", "000753097649", "000753104657", "000753117079", "000753121645", "000753125757", "000753134977", "000753165381", "000753214789", "000753291447", "000753296189", "000753348055", "000753402059", "000753413261", "000753421033", "000753443211", "000753460895", "000753461117", "000753514709", "000753516959", "000753528443", "000753530893", "000753546773", "000753566479", "000753576821", "000753612605", "000753804701", "000753807293", "000753822785", "000753822789", "000753824709", "000753832621", "000753833345", "000753839365", "000753840565", "000753840921", "000753866561", "000753870995", "000753871943", "000753878941", "000753881157", "000753886509", "000753886889", "000753889895", "000753890983", "000753914609", "000753926373", "000753926973", "000753928307", "000753954779", "000753954979", "000753963501", "000753968223", "000754003287", "000754054149", "000754055985", "000754068709", "000754123225", "000754338433", "000754405809", "000754427825", "000754447869", "000754455287", "000754467623", "000754504239", "000754504271", "000754533877", "000754535987", "000754541951", "000754543399", "000754555953", "000754557003", "000754557641", "000754576907", "000754578917", "000754582889", "000754583601", "000754597791", "000754599995", "000754610917", "000754617115", "000754620849", "000754621609", "000754626777", "000754628859", "000754628965", "000754631329", "000754633209", "000754640797", "000754646665", "000754646907", "000754845211", "000754850037", "000754868455", "000754872247", "000754873807", "000754881903", "000754882749", "000754884417", "000754888685", "000754893851", "000754900083", "000754901999", "000754902157", "000754904449", "000754919489", "000754919903", "000754924525", "000754925965", "000754945825", "000754948499", "000754952267", "000754959415", "000755085817", "000755112539", "000755113797", "000755151845", "000755160541", "000755163291", "000755168641", "000755193841", "000755204831", "000755253677", "000755258429", "000755260145", "000755261545", "000755279563", "000755280291", "000755295347", "000755295813", "000755297461", "000755297669", "000755300303", "000755337949", "000755348229", "000755351811", "000755379843", "000755412907", "000755423703", "000755586265", "000755590003", "000755590141", "000755597641", "000755598057", "000755612271", "000755612673", "000755617771", "000755626285", "000755637923", "000755647753", "000755659927", "000755671913", "000755674193", "000755676463", "000755677809", "000755691503", "000755703925", "000755704033", "000755716441", "000755719391", "000755727179", "000755749283", "000755752699", "000755765427", "000755775057", "000755779689", "000755785239", "000755795397", "000756023953", "000756035769", "000756040945", "000756043073", "000756090743", "000756098337", "000756103747", "000756113901", "000756119613", "000756148947", "000756152347", "000756156427", "000756206533", "000756207165", "000756216333", "000756252629", "000756258063", "000756263067", "000756288261", "000756292361", "000756292731", "000756293467", "000756306139", "000756307559", "000756316541", "000756321529", "000756346503", "000756372111", "000756427225", "000756458077", "000756495617", "000756516343", "000756519333", "000756685489", "000756734273", "000756825021", "000756849443", "000756887325", "000756903083", "000756923133", "000757101791", "000757149185", "000757157273", "000757327791", "000757407387", "000757419237", "000757457013", "000757479051", "000757501155", "000757513215", "000757530911", "000757599351", "000757670583", "000757692613", "000757694399", "000757730073", "000757804029", "000757856099", "000758161489", "000758161581", "000758529213", "000758533197", "000758537313", "000758540171", "000758574195", "000758583019", "000758620633", "000759048681", "000759074389", "000759558229", "000875231423", "000875315177", "000875411127", "000876732423", "000876776279", "000876807893", "000877298749", "000877714879", "000877751905", "000877789913", "000877791985", "000877803851", "000877813399", "000877827807", "000877829845", "000877843573", "000877869329", "000877875363", "000877879187", "000877895239", "000877895755", "000878107563", "000878115711", "000878116149", "000878118195", "000878119709", "000878142251", "000878151701", "000878157737", "000878166081", "000878175447", "000878201397", "000878207437", "000878240893", "000878245779", "000878252693", "000878284755", "000878321139", "000878360759", "000878423469", "000878423961", "000878443591", "000878449691", "000878459737", "000878478423", "000878524663", "000878543681", "000878573693", "000878586827", "000878604489", "000878604781", "000878606639", "000878609807", "000878617423", "000878618265", "000878620535", "000878621363", "000878628655", "000878635295", "000878640233", "000878820307", "000878824227", "000878826287", "000878830227", "000878838421", "000878840255", "000878842385", "000878855161", "000878915081", "000879010875", "000879048867", "000879476937", "000879518925", "000879531323", "000879580305", "000879587111", "000879611191", "000879615975", "000879616879", "000879642615", "000879642831", "000879684367", "000879706719", "000879937117", "000879986911", "000879988581", "000879998845", "000880030713", "000880032687", "000880067051", "000880067845", "000880092199", "000880095829", "000880110833", "000880159947", "000880204783", "000880233223", "000880251129", "000880280359", "000880317351", "000880361327", "000880373279", "000880375223", "000880378819", "000880381005", "000880382991", "000880387061", "000880400975", "000880401099", "000880406543", "000880416377", "000880422747", "000880426501", "000880431087", "000880434543", "000880435051", "000880436769", "000880442455", "000880450407", "000880452481", "000880452959", "000880488781", "000880623895", "000880717683", "000880718667", "000880722543", "000880741689", "000880761111", "000880764513", "000880773705", "000880813211", "000880825311", "000880834323", "000880854343", "000880862149", "000880863889", "000880898847", "000880906029", "000880923005", "000881110237", "000881158115", "000881181483", "000881185827", "000881239487", "000881255943", "000881275609", "000881308753", "000881309857", "000881498809", "000881508429", "000881545987", "000881547049", "000881552151", "000881561501", "000881575907", "000881592661", "000881658155", "000881658907", "000881692213", "000881692823", "000881716063", "000881717035", "000881738887", "000881744681", "000881749449", "000881765771", "000881768879", "000881778801", "000881799043", "000881820581", "000881925593", "000881932239", "000881932617", "000881946711", "000881947759", "000881951507", "000881952365", "000881954773", "000881962533", "000881965047", "000881979403", "000881988345", "000881991717", "000881995031", "000882006557", "000882008175", "000882008891", "000882018863", "000882021687", "000882023161", "000882039945", "000882197779", "000882223535", "000882258111", "000882268161", "000882350239", "000882390237", "000882518273", "000882536405", "000882558185", "000882590375", "000882604067", "000882634235", "000882646023", "000882689777", "000882711461", "000882878471", "000883351279", "000883375943", "000883614163", "000883614611", "000883619247", "000883622865", "000883630395", "000883635099", "000883639017", "000883692147", "000883704169", "000883710617", "000883716391", "000883740245", "000883748371", "000883783951", "000884043321", "000884061699", "000884105059", "000884356369", "000884374501" };
            var resume = new List<string>();
            resume.Add($"EC;DATA;VALOR TOTAL;TOTAL VENDAS;TOTAL VENDAS A COBRAR;");

            var date = new DateTime(2023, 03, 23);
            var allSales = db.SaleInstallment.AsNoTracking().Include(x => x.Sale)
                .Where(x => lstNsu.Contains(x.Sale.AcquirerTransactionKey) && x.Sale.TransactionDate > date
                //&& x.Sale.ClientMerchantId == "11791"
                )
            .Select(x => new { x.Sale.TransactionDate, x.SaleId, x.Sale.ClientMerchantId, x.Sale.AcquirerTransactionKey, x.Sale.AuthorizationCode, x.GrossAmount, x.NetAmount, x.AntecipatedAmount, x.SaleStatusId })
            .ToList()
            .GroupBy(x => new { x.ClientMerchantId, x.TransactionDate.Value.Date })
            //.Select(x=> new { 
            //    x.Key,
            //    Bruto = x.ToList().Sum(xx=>xx.GrossAmount),
            //    Valorliquido = x.ToList().Where(xx=>xx.SaleStatusId==5).Select(xx=>xx.NetAmount).DefaultIfEmpty(0).Sum(),
            //    ValorAntecipado = x.ToList().Where(xx=>xx.SaleStatusId==9).Select(xx=>xx.NetAmount).DefaultIfEmpty(0).Sum(),
            //})
            .OrderBy(x => x.Key.Date).ThenBy(x => x.Key.ClientMerchantId)
            .ToList();

            foreach (var item in allSales)
            {

                var allEcFromDay = item.ToList();


                var groupbyNsu = allEcFromDay.GroupBy(x => new { x.AcquirerTransactionKey, x.AuthorizationCode }).ToList();

                if (groupbyNsu.Count > 1)
                {

                    var allNsuDpulicate = groupbyNsu.ToList();
                    int first = 0;

                    var total = 0m;
                    var totalDupli = 0;
                    var totalDuplies = 0;

                    foreach (var duplicated in allNsuDpulicate)
                    {
                        var duplicate = duplicated.ToList();
                        totalDupli += duplicate.Count();

                        var toRemove = duplicate.Select(x => x.SaleId).Distinct().ToList();
                        duplicate.RemoveAll(x => x.SaleId == toRemove.FirstOrDefault());

                        totalDuplies += duplicate.Count();
                        var antecipado = duplicate.Where(x => x.SaleStatusId == 9).ToList();
                        var pago = duplicate.Where(x => x.SaleStatusId == 5).ToList();

                        if (antecipado.Any())
                            total += antecipado.Sum(x => x.AntecipatedAmount).Value;


                        if (pago.Any())
                            total += pago.Sum(x => x.NetAmount).Value;



                    }
                    resume.Add($"{item.Key.ClientMerchantId};{item.Key.Date};{total};{totalDupli};{totalDuplies};");
                }
                else
                {

                }
            }
            int co = 1;
            var name = $@"D:\duplicado_{co}.csv";
            while (File.Exists(string.Format(@"D:\duplicado_{0}.csv", co++)))
            {
                name = $@"D:\duplicado_{co}.csv";
            }







            File.WriteAllLines(name, resume);



        }
    }
}
