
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
            _gSurfApiService = new GSurfReader.Api.GSurfApiService();
            CompanyId = companyId;
            Token = token;
            LastDate = lastDate;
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
            db.Database.CommandTimeout = 0;

            using (var trans = db.Database.BeginTransaction())
            {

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

                    var salesdbList = db.PaymentGatewayTransaction.Where(t => t.Date.Value.Year == LastDate.Year && t.Date.Value.Month == LastDate.Month && t.Date.Value.Day == LastDate.Day && t.PaymentGatewayId == GatewayId).ToList();
                    var salesSdbList = db.Sale.Include(x => x.SaleInstallment).Where(t => t.TransactionDate.Value.Year == LastDate.Year && t.TransactionDate.Value.Month == LastDate.Month && t.TransactionDate.Value.Day == LastDate.Day).ToList();
                    var dbSaleInstallment = salesSdbList.SelectMany(x => x.SaleInstallment).ToList();

                    var brands = db.Brand.AsNoTracking().ToList();
                    var acquirerPayment = baseDb.AcquirerPaymentGateway.AsNoTracking().Include(x => x.Acquirer).ToList();

                    var InsertPaymentGateway = new List<SplitData.PaymentGatewayTransaction>();
                    var UpdatePaymentGateway = new List<SplitData.PaymentGatewayTransaction>();
                    var updateSaleInstallment = new List<SplitData.SaleInstallment>();
                    var updateSale = new List<SplitData.Sale>();
                    var InsertSale = new List<SplitData.Sale>();

                    var TotalElements = elements.transacoes.Count;
                    int count = 0;

                    foreach (var item in elements.transacoes)
                    {
                        var dateA = DateTime.ParseExact(item.dataTrn, "yyyyMMdd", new CultureInfo("pt-BR"));
                        count++;
                        if (!string.IsNullOrEmpty(item.nsuHost) && item.infoTransacao != "Abertura Pdv" && !item.infoTransacao.Contains("Estorno") && dateA.Date == LastDate.Date)
                        {
                            Console.WriteLine($"{_message} - {count}/{TotalElements} - NSU: {item.nsuHost}");



                            if (item.nsuHost == "000340132862")
                            {

                            }
                            //else
                            //    continue;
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
                            {
                                continue;
                            }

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
                            {
                                if (acquirerDb.AcquirerId != 16)
                                {
                                    continue;
                                }
                            }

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
                                    GetStatusByGatewayCode(Convert.ToInt32(statusGateway.PaymentGatewayCode), Convert.ToInt32(afiliationGateway.DefaultCode)), db, afiliationGateway.FindWithSerial, afiliationGateway.FindWithLogical);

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
                                    GetStatusByGatewayCode(Convert.ToInt32(statusGateway.PaymentGatewayCode), Convert.ToInt32(isPix ? 2: afiliationGateway.DefaultCode)), db, afiliationGateway.FindWithSerial, afiliationGateway.FindWithLogical);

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

                                  
                                            var salstatus = GetStatusByGatewayCode(Convert.ToInt32(statusGateway.PaymentGatewayCode), Convert.ToInt32(isPix?2: afiliationGateway.DefaultCode));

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
                                gatewayTransaction = db.PaymentGatewayTransaction.FirstOrDefault(t => t.Date.Value.Year == item.TransactionDate.Value.Year && t.Date.Value.Month == item.TransactionDate.Value.Month && t.Date.Value.Day == item.TransactionDate.Value.Day && t.AcquirerMerchantCodeId == item.AcquirerMerchantCodeId && t.AcquirerNsu == item.AcquirerTransactionKey && t.Nsu == item.TerminalNsu);
                            else
                                gatewayTransaction = db.PaymentGatewayTransaction.FirstOrDefault(t => t.Date.Value.Year == item.TransactionDate.Value.Year && t.Date.Value.Month == item.TransactionDate.Value.Month && t.Date.Value.Day == item.TransactionDate.Value.Day && t.AuthorizationCode == aucod && t.AcquirerNsu == item.AcquirerTransactionKey && t.Nsu == item.TerminalNsu);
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

        void RunRetroactive()
        {
            var saleService = new SplitCommon.Services.SaleService();
            var baseDb = new BaseReader.Context.new_conciliationEntities();
            baseDb.Database.CommandTimeout = 0;

            var dataBase = baseDb.Company.FirstOrDefault(c => c.Code == CompanyId);

            var connectionString = $"metadata=res://*/Model.csdl|res://*/Model.ssdl|res://*/Model.msl;provider=System.Data.SqlClient;provider connection string=\"data source=bcpag-br-so.database.windows.net;initial catalog={dataBase.DefaultDatabase};user id=bcpag;password=#KFnOLTU3dZw;MultipleActiveResultSets=True;App=PhoebusService\"";
            var db = new SplitData.SplitDataEntities(connectionString);
            db.Database.CommandTimeout = 0;


            lock (this)
            {
                using (var trans = db.Database.BeginTransaction())
                {
                    //try
                    //{
                    var elements = _gSurfApiService.SearchPayments(Token, LastDate);

                    var afiliationGateway = baseDb.AfiliationGateway.FirstOrDefault(g => g.PaymentGatewayid == GatewayId && g.CompanyId == CompanyId);
                    var statusResponse = db.AcquirerHostResponse.ToList();
                    var ids = elements.transacoes.Select(s => s.nsuHost).ToList();
                    var gatewayStatus = db.GatewayStatus.ToList();
                    var saletypes = baseDb.SaleType.ToList();
                    var salesdbList = db.PaymentGatewayTransaction.Where(t => ids.Contains(t.AcquirerNsu) && t.PaymentGatewayId == GatewayId).ToList();
                    var salesSdbList = db.Sale.Where(t => ids.Contains(t.AcquirerTransactionKey)).ToList();
                    var idInstallment = salesSdbList.Select(s => s.SaleId);
                    var dbSaleInstallment = db.SaleInstallment.Where(t => idInstallment.Contains(t.SaleId)).ToList();

                    var brands = db.Brand.ToList();
                    var acquirerPayment = baseDb.AcquirerPaymentGateway.Include("Acquirer").ToList();
                    var tronco = db.AcquirerMerchantCode.ToList();

                    var insertBuck = new List<SplitData.PaymentGatewayTransaction>();
                    var insertBuckUpdate = new List<SplitData.PaymentGatewayTransaction>();
                    var updateSaleInstallment = new List<SplitData.SaleInstallment>();
                    var updateSale = new List<SplitData.Sale>();
                    var listSale = new List<SplitData.Sale>();

                    foreach (var item in elements.transacoes)
                    {
                        if (item.nsuHost == "000044919916")
                        {
                            var teste = "";
                        }


                        if (!string.IsNullOrEmpty(item.nsuHost) && item.infoTransacao != "Abertura Pdv" && !item.infoTransacao.Contains("Estorno"))
                        {
                            Console.WriteLine($"{item.nsuHost}");

                            var time = DateTime.ParseExact(item.horaTrn, "HHmmss", CultureInfo.InvariantCulture);
                            var date = DateTime.ParseExact(item.dataTrn, "yyyyMMdd", new CultureInfo("pt-BR"));
                            var amountSale = Convert.ToDecimal(item.valor) / 100;
                            var transactionStatus = GetStatus(item.estado);
                            var cstTime = date + time.TimeOfDay;

                            //var hashCache = $"{CompanyId}-{item.nsuHost}-{date:MM/dd/yyyy}";

                            //HubContext.Clients.All.addMessage("server", item.nsuHost);
                            //HubContext.Clients.All.addMessage("server", item.estado);
                            //HubContext.Clients.All.addMessage("server", date + time.TimeOfDay);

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

                            var brandDb = brands.FirstOrDefault(b =>
                                brandSplit.Contains(b.Name.ToLower()) && b.Active == true);

                            if (brandDb == null)
                            {
                                brandDb = brands.FirstOrDefault(b =>
                                    b.Name.ToLower() == item.produto.ToLower() && b.Active == true);
                            }


                            if (brandDb == null)
                            {
                                brandDb = brands.FirstOrDefault(b => b.Name.ToLower() == "outras" && b.Active == true);
                            }

                            if (brandDb == null)
                            {
                                continue;
                            }

                            var productType = "";

                            if (item.produto.ToLower().Contains("voucher") || item.infoTransacao.ToLower().Contains("voucher"))
                            {
                                continue;
                            }

                            switch (item.infoTransacao)
                            {
                                case "Credito Parcelado":
                                    productType = "credit";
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

                            if (productType == "voucher")
                            {
                                continue;
                            }

                            if (item.infoTransacao == "Desfazimento Eletronico")
                            {
                                continue;
                            }

                            var acquirerDb = acquirerPayment.FirstOrDefault(a =>
                                a.PaymentGatewayid == GatewayId && a.Code == item.descrRede);

                            if (acquirerDb == null)
                            {
                                continue;
                            }


                            var troncoFir = tronco.Where(t => t.Logical == item.codLojaSitef && t.Code == item.codEstabelecimento).FirstOrDefault();

                            if (troncoFir == null)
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
                            //var saleExists = salesSdbList.FirstOrDefault(t => t.AcquirersId == acquirerDb.AcquirerId && t.AuthorizationCode == aucod &&  t.AcquirerTransactionKey == item.nsuHost && t.TransactionDate.Value.Year == date.Date.Year && t.TransactionDate.Value.Month == date.Date.Month && t.TransactionDate.Value.Day == date.Date.Day);

                            if (item.nsuHost == "000044919916")
                            {
                                var teste = "";
                            }
                            int? intNull = null;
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

                                insertBuck.Add(transaction);

                                #region Sale

                                if (saleExists == null)
                                {
                                    var sale = saleService.CreateSale(new SaleModel()
                                    {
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
                                    GetStatusByGatewayCode(Convert.ToInt32(statusGateway.PaymentGatewayCode), Convert.ToInt32(afiliationGateway.DefaultCode)), db, afiliationGateway.FindWithSerial, afiliationGateway.FindWithLogical);

                                    if (sale != null)
                                    {
                                        listSale.Add(sale);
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
                                #region Sale
                                if (saleExists == null)
                                {
                                    var sale = saleService.CreateSale(new SaleModel()
                                    {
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
                                    GetStatusByGatewayCode(Convert.ToInt32(statusGateway.PaymentGatewayCode), Convert.ToInt32(afiliationGateway.DefaultCode)), db, afiliationGateway.FindWithSerial, afiliationGateway.FindWithLogical);

                                    if (sale != null)
                                    {
                                        listSale.Add(sale);
                                    }
                                    else
                                    {
                                        var teste = "";
                                    }

                                }
                                #endregion

                            }

                        }
                    }

                    db.BulkInsert(insertBuck, o => o.AllowDuplicateKeys = true);

                    foreach (var item in listSale)
                    {
                        var gatewayTransaction = insertBuck.FirstOrDefault(t =>
                            t.AcquirerNsu == item.AcquirerTransactionKey && t.Nsu == item.TerminalNsu && t.AcquirerMerchantCodeId == item.AcquirerMerchantCodeId);

                        var aucod = item.AuthorizationCode == "-" ? null : item.AuthorizationCode;

                        if (item.AcquirersId == 1)
                            gatewayTransaction = insertBuck.FirstOrDefault(t => t.AcquirerMerchantCodeId == item.AcquirerMerchantCodeId && t.AcquirerNsu == item.AcquirerTransactionKey && t.Nsu == item.TerminalNsu);
                        else
                            gatewayTransaction = insertBuck.FirstOrDefault(t => t.AuthorizationCode == aucod && t.AcquirerNsu == item.AcquirerTransactionKey && t.Nsu == item.TerminalNsu);

                        if (gatewayTransaction == null)
                        {

                            gatewayTransaction = salesdbList.FirstOrDefault(t =>
                                                        t.AcquirerNsu == item.AcquirerTransactionKey && t.Nsu == item.TerminalNsu && item.AuthorizationCode == "-" ? t.AuthorizationCode == null : t.AuthorizationCode == item.AuthorizationCode && t.AcquirerMerchantCodeId == item.AcquirerMerchantCodeId);

                        }

                        item.GatewayTransactionId = gatewayTransaction.GatewayTransactionId;
                    }

                    db.BulkInsert(listSale, o =>
                    {
                        o.IncludeGraph = true;

                    });

                    db.BulkUpdate(insertBuckUpdate, o => o.AllowDuplicateKeys = true);
                    db.BulkUpdate(updateSale, o => o.AllowDuplicateKeys = true);
                    db.BulkUpdate(updateSaleInstallment, o => o.AllowDuplicateKeys = true);

                    trans.Commit();

                    Console.WriteLine($"RUN:{CompanyId} -{elements.transacoes.Count}");
                    Console.WriteLine($"Total gateway inserido: {insertBuck.Count}");
                    Console.WriteLine($"Total vendas inserida: {listSale.Count}");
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
    }
}
