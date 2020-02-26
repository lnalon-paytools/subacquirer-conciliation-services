using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CardtrueModel;
using ConsoleAppTesteCielo.AcquirersLayouts.Cielo.Detalhes;
using ConsoleAppTesteCielo.AcquirersLayouts.Cielo.Tipos;
using System.Runtime.Caching;
using NodaTime.Text;
using NodaTime;
using System.IO;
using System.IO.Compression;

namespace ConsoleAppTesteCielo.AcquirersLayouts.Cielo.Reconciliation
{
    public class ReconciliationSales
    {
        public List<SummaryOperation> ImportSummaryOperations(List<DetalheRoEdiCielo> listRo, Client client, CardtrueModel.File file, Acquirer acquirer)
        {
            var ctx = new CardtrueEntities();
            var listSummaryOperation = new List<SummaryOperation>();
            var listSummaryOperationTransaction = new List<SummaryOperationTransaction>();

            foreach (var ro in listRo)
            {
                if (!listSummaryOperation.Any(s => s.UniqueCode == ro.NumeroUnicoRo))
                {
                    var acquirerCode = acquirer.AcquirersId.ToString();
                    var establishmentsId = ctx.Establishment.Where(e => e.AcquirersId == acquirerCode && e.Code == ro.EstabelecimentoSubmissor).FirstOrDefault();

                    var summaryOperations = new SummaryOperation
                    {
                        SummaryOperationsId = Guid.NewGuid(),
                        UniqueCode = ro.NumeroUnicoRo,
                        ClientId = client.ClientId,
                        FileId = file.FileId,
                        ProductTypeId = ro.IdentificadorProduto == null ? (int?)null : ro.IdentificadorProduto.ProductTypeId,
                        FlagId = ro.CodigoBandeira == null ? (int?)null : ro.CodigoBandeira.BrandId,
                        Date = DateTime.ParseExact(ro.DataApresentação, "yyMMdd", CultureInfo.InvariantCulture),
                        DatePayment = null,
                        StatusPaymentTypesId = ro.StatusPagamento.StatusPaymentTypesId,
                        ParcelNumber = ro.Parcela == 0 ? 1 : ro.Parcela,
                        //EstablishmentCodeCentralizer = ,
                        GrossValue = Convert.ToDecimal(ro.SinalValorBruto + ro.ValorBruto) / 100,
                        //OriginAdjustmentCode = ro.OrigemAjuste,
                        Code = ro.NumeroRo,
                        BankId = ro.Banco == null ? null : ro.Banco.BankId,
                        TransactionTypeId = ro.TipoTransação.TransactionTypeId,
                        SummaryOperationParentsId = null,
                        //EstablishmentsId = establishmentsId.EstablishmentsId,
                    };

                    listSummaryOperation.Add(summaryOperations);

                    foreach (var item in ro.CamposEDI)
                    {
                        var transaction = new SummaryOperationTransaction
                        {
                            Property = item.DescricaoCampo,
                            Value = item.ValorNatural == null ? "" : item.ValorNatural.ToString(),
                            SummaryOperationsId = summaryOperations.SummaryOperationsId
                        };

                        listSummaryOperationTransaction.Add(transaction);
                    }
                }
            }

            ctx.BulkInsert(listSummaryOperation);
            ctx.BulkInsert(listSummaryOperationTransaction);

            return listSummaryOperation;
        }

        public CardtrueModel.File ImportFile(HeaderEdiCielo header, System.IO.FileInfo fileInfo, Client client, EdiMailbox mailBox, TrailerEdiCielo trailer, EdiEstablishment ediEstablishment)
        {
            var ctx = new CardtrueEntities();
            var file = ctx.File.FirstOrDefault(f => f.Name.Equals(fileInfo.Name) && f.Imported == false && f.ImportedDate == null) ?? new CardtrueModel.File();

            if (file.FileId == 0)
            {
                file.Van = header.Van;
                file.AcquirerNameOnFile = header.EmpresaAdquirente;
                file.BytesLenght = fileInfo.Length;
                file.ClientId = client.ClientId;
                file.EdiMailboxId = mailBox.EdiMailboxId;
                file.FileVersion = header.VersãoLayout.ToString();
                file.MovementDate = header.PeriodoFinal;
                file.Name = fileInfo.Name;
                file.ProcessingDate = header.DataProcessamento;
                file.ProcessingDateUTC = header.DataProcessamento;
                file.MovementDate = header.PeriodoFinal;
                file.MovementDateUTC = header.PeriodoFinal;
                file.Sequence = header.Sequência;
                file.RegistrationDate = DateTime.Now;
                file.RegistrationDateUTC = DateTime.UtcNow;
                file.TotalRecords = trailer.TotalRegistro;
                file.Imported = false;
                file.EDIEstablishmentsId = ediEstablishment.EDIEstablishmentsId;

                var fileSystem = System.IO.File.ReadAllBytes(fileInfo.FullName);

                using (MemoryStream memory = new MemoryStream())
                {
                    using (GZipStream gzip = new GZipStream(memory, CompressionMode.Compress, true))
                    {
                        gzip.Write(fileSystem, 0, fileSystem.Length);
                    }

                    file.FileBin = memory.ToArray();
                    file.GzipLenght = file.FileBin.Length;
                }

                if (file.FileId == 0)
                {
                    ctx.File.Add(file);
                }

                ctx.SaveChanges();
            }

            return file;
        }

        public List<Sale> ImportSales(List<VendaCvPFuturoItem> sales, Client client, CardtrueModel.File file, Acquirer acquirer, TimeZoneInfo cardtrueTimeZone, TimeZoneInfo clientTimeZone, TimeZoneInfo acquirersTimeZone)
        {
            var ctx = new CardtrueEntities();
            ctx.Configuration.LazyLoadingEnabled = false;

            var listSale = new List<Sale>();
            var listSalesParcel = new List<SalesParcel>();
            var listSalesParcelupdate = new List<SalesParcel>();
            var listSaleTransaction = new List<SaleTransaction>();

            var nsuS = sales.Where(t => t.Sale.NsuDoc != "").Select(t => t.Sale.NsuDoc).ToList();
            var tidS = sales.Where(t => t.Sale.Tid != "").Select(t => t.Sale.Tid).ToList();

            var nsus = ctx.Sale.Where(f => nsuS.Contains(f.NsuDoc) || tidS.Contains(f.Tid)).ToList();

            foreach (var cv in sales)
            {
                //Console.WriteLine(cv.Sale.NsuDoc);
                var teste = nsus.Where(s => s.Tid == cv.Sale.Tid && s.NsuDoc == cv.Sale.NsuDoc).FirstOrDefault();

                if (teste == null && listSale.Where(c => c.Tid == cv.Sale.Tid && c.NsuDoc == cv.Sale.NsuDoc).FirstOrDefault() == null)
                //if(true)
                {
                    #region Affiliates

                    #endregion
                    var ro = cv.Ro;

                    var sale = new Sale();
                    sale.SalesId = Guid.NewGuid();
                    sale.FileId = file.FileId;
                    sale.AffiliatesId = 4;
                    sale.OrderId = cv.Sale.ReferenciaCodigoPedido;
                    //sale.SalesClientsId = ;
                    sale.CardNumber = cv.Sale.NúmeroCartãoTruncado;
                    sale.ParcelQtd = cv.Sale.TotalParcelas;
                    sale.TaxCouponNumber = cv.Sale.NumeroNotaFiscal;
                    sale.UniqueTransactionNumber = cv.NumeroUnicoTransacao;
                    sale.NsuDoc = cv.Sale.NsuDoc;
                    sale.Tid = cv.Sale.Tid;
                    sale.ClientId = client.ClientId;
                    sale.CurrencyId = client.CurrencyId;
                    sale.Reconciled = true;
                    sale.AuthorizationCode = cv.Sale.CódigoAutorização;
                    sale.AntecipationPlan = ro.Filler;
                    sale.PayValue = 0;
                    sale.ImportDate = DateTime.Now;
                    sale.UniqueTransactionNumber = cv.Sale.NumeroUnicoTransacao;
                    sale.SalesParcels = new List<SalesParcel>();

                    #region values
                    //sale.OriginalGrossValue = GrossValueReceived;
                    //sale.OriginalTax = ;
                    //sale.OriginalValueTax = ;
                    //sale.OriginalValueLiquid = ;

                    var grossValueReceived = 0.0m;
                    var valueTax = ro.TaxaComissão / 100;

                    if (cv.Sale.Parcela == 1)
                    {
                        grossValueReceived = cv.Sale.ValorCompraValor / 100;
                    }
                    else
                    {
                        grossValueReceived = cv.Sale.ValorTotalVendaParceladoLoja / 100;
                    }

                    var valueTaxReceived = ((grossValueReceived * valueTax) / 100);


                    sale.GrossValueReceived = grossValueReceived;
                    sale.ReceivedTax = valueTax;
                    sale.ValueTaxReceived = valueTaxReceived;
                    sale.LiquidValueReceived = (sale.GrossValueReceived - sale.ValueTaxReceived);
                    #endregion

                    //parcelas
                    //#region Parcelas
                    for (int i = 1; i < cv.Sale.TotalParcelas + 1; i++)
                    {
                        var parcel = new SalesParcel();
                        parcel.SalesParcelId = Guid.NewGuid();
                        parcel.SalesId = sale.SalesId;
                        parcel.Parcel = i;

                        #region Dates
                        {
                            var pattern = LocalDateTimePattern.CreateWithInvariantCulture("dd/MM/yyyy HH:mm:ss");
                            var parseResult = pattern.Parse(cv.Sale.DataVenda.ToString("dd/MM/yyyy HH:mm:ss"));
                            var localDateTime = parseResult.Value;
                            var timeZone = DateTimeZoneProviders.Bcl[acquirersTimeZone.Id];
                            var timeZonec = DateTimeZoneProviders.Bcl[clientTimeZone.Id];
                            var zonedDateTime = localDateTime.InZoneLeniently(timeZone);
                            var seattleNow = new ZonedDateTime(zonedDateTime.ToInstant(), timeZonec);

                            parcel.Expiration = DateTime.Now;
                            parcel.ExpirationUTC = DateTime.Now;
                            parcel.IssueDate = seattleNow.ToDateTimeUnspecified();
                            parcel.IssueDateUTC = seattleNow.ToDateTimeUtc();
                        }
                        #endregion

                        var grossValueReceivedParcel = 0.0m;

                        if (cv.Sale.TotalParcelas > 1)
                        {
                            if (i == 1)
                            {
                                grossValueReceivedParcel = cv.Sale.ValorCompraValor / 100;
                            }
                            else
                            {
                                grossValueReceivedParcel = cv.Sale.ValorProximaParcela / 100; ;
                            }
                        }
                        else
                        {
                            grossValueReceivedParcel = cv.Sale.ValorTotalVendaParceladoLoja / 100; ;
                        }

                        var valueTaxReceivedParcel = ((grossValueReceivedParcel * valueTax) / 100);

                        #region Values
                        //parcel.OriginalGrossValue
                        //parcel.OriginalTax
                        //parcel.OriginalValueTax
                        //parcel.OriginalValueLiquid
                        parcel.GrossValueReceived = grossValueReceivedParcel;
                        parcel.ReceivedTax = valueTax;
                        parcel.ValueTaxReceived = valueTaxReceivedParcel;
                        parcel.LiquidValueReceived = (parcel.GrossValueReceived - parcel.ValueTaxReceived);
                        #endregion

                        parcel.StatusPaymentTypesId = cv.Ro.StatusPagamento.StatusPaymentTypesId;
                        parcel.PayValue = 0;

                        //insert
                        sale.SalesParcels.Add(parcel);
                        listSalesParcel.Add(parcel);

                    }
                    //#endregion

                    #region Dates
                    {
                        var pattern = LocalDateTimePattern.CreateWithInvariantCulture("dd/MM/yyyy HH:mm:ss");
                        var parseResult = pattern.Parse(cv.Sale.DataVenda.ToString("dd/MM/yyyy HH:mm:ss"));
                        var localDateTime = parseResult.Value;
                        var timeZone = DateTimeZoneProviders.Bcl[acquirersTimeZone.Id];
                        var timeZonec = DateTimeZoneProviders.Bcl[clientTimeZone.Id];
                        var zonedDateTime = localDateTime.InZoneLeniently(timeZone);
                        var seattleNow = new ZonedDateTime(zonedDateTime.ToInstant(), timeZonec);

                        sale.IssueDate = seattleNow.ToDateTimeUnspecified();
                        sale.IssueDateUTC = seattleNow.ToDateTimeUtc();
                        sale.Expiration = DateTime.Now;
                        sale.ExpirationUTC = DateTime.Now;
                    }
                    #endregion

                    //produto para poder pegar as taxas conforme parcelas e bandeira
                    if (ro.IdentificadorProduto != null)
                    {
                        sale.ProductTypeId = ro.IdentificadorProduto.ProductTypeId;
                    }

                    //busca o estabelecimento
                    var acquirerCode = acquirer.AcquirersId.ToString();
                    var establishmentsId = ctx.Establishment.Where(e => e.AcquirersId == acquirerCode && e.Code == ro.EstabelecimentoSubmissor).FirstOrDefault();

                    if (establishmentsId != null)
                    {
                        sale.EstablishmentsId = establishmentsId.EstablishmentsId;
                    }

                    //sale.EstablishmentsMachinesId = ;
                    sale.FlagId = ro.CodigoBandeira.BrandId;
                    sale.AcquirersId = acquirer.AcquirersId;

                    if (ro.MeioCaptura != null)
                    {
                        sale.CaptureMediaId = ro.MeioCaptura.CaptureMediaId;
                    }



                    #region TypeSale
                    //var tsypeSale = ctx.TypeSale.Where(p => p.Identificator.Equals(ro.Filler)).FirstOrDefault();

                    //if (tsypeSale != null)
                    //{
                    //    sale.TypeSaleId = tsypeSale.TypeSaleId;
                    //}
                    #endregion

                    if (!string.IsNullOrEmpty(ro.DataApresentação))
                    {
                        sale.PresentationDate = DateTime.ParseExact(ro.DataApresentação, "yyMMdd", CultureInfo.InvariantCulture);
                        sale.PresentationDateUTC = DateTime.ParseExact(ro.DataApresentação, "yyMMdd", CultureInfo.InvariantCulture);
                    }

                    if (ro.ValorRejeitado != 0)
                    {
                        sale.Rejected = cv.Ro.ValorRejeitado.ToString();
                    }

                    //sale transaction
                    listSaleTransaction.AddRange(cv.Sale.CamposEDI.Select(item => new SaleTransaction()
                    {
                        Property = item.DescricaoCampo,
                        Value = item.ValorNatural == null ? "" : item.ValorNatural.ToString(),
                        SalesId = sale.SalesId
                    }));

                    listSale.Add(sale);
                }
            }

            //insere todas vendas da adquirente
            ctx.BulkInsert(listSale);
            ctx.BulkInsert(listSaleTransaction);
            ctx.BulkInsert(listSalesParcel);

            //concilia com as vendas do cliente
            ClientTransaction(listSale);

            return listSale;
        }

        public void ImportSalesPayment(List<VendaCvPFuturoItem> sales, Client client, CardtrueModel.File file, Acquirer acquirer, TimeZoneInfo cardtrueTimeZone, TimeZoneInfo clientTimeZone, TimeZoneInfo acquirersTimeZone)
        {
            var ctx = new CardtrueEntities();
            ctx.Configuration.LazyLoadingEnabled = false;

            var listSale = new List<Sale>();
            var listSalesParcel = new List<SalesParcel>();
            var lsitSalesParcelReceiving = new List<SalesParcelReceiving>();

            var nsuS = sales.Where(t => t.Sale.NsuDoc != "").Select(t => t.Sale.NsuDoc).ToList();
            var tidS = sales.Where(t => t.Sale.Tid != "").Select(t => t.Sale.Tid).ToList();

            //var nsus = ctx.Sale.Where(f => nsuS.Contains(f.NsuDoc) || tidS.Contains(f.Tid)).ToList();

            var parcels = ctx.SalesParcel.Include("Sale").Where(p => nsuS.Contains(p.Sale.NsuDoc) && tidS.Contains(p.Sale.Tid)).ToList();

            foreach (var cv in sales)
            {

                var parcel = parcels.Where(p => p.Parcel == cv.Sale.Parcela && p.Sale.NsuDoc == cv.Sale.NsuDoc && p.Sale.Tid == cv.Sale.Tid).FirstOrDefault();

                if (parcel != null)
                {
                    parcel.StatusPaymentTypesId = cv.Ro.StatusPagamento.StatusPaymentTypesId;

                    var grossValueReceived = 0.0m;

                    parcel.PayValue = Convert.ToDecimal(cv.Sale.SinalValorCompra + cv.Sale.ValorCompraValor) / 100;

                    listSalesParcel.Add(parcel);

                    var parcelReceving = new SalesParcelReceiving();
                    parcelReceving.SalesParcelId = parcel.SalesParcelId;
                    parcelReceving.SalesId = parcel.SalesId;
                    parcelReceving.SaleReceivingId = cv.SaleReceiving.SaleReceivingId;

                    lsitSalesParcelReceiving.Add(parcelReceving);
                }
            }

            ctx = new CardtrueEntities();
            ctx.BulkUpdate(listSalesParcel.Distinct().ToList());

            ctx = new CardtrueEntities();
            ctx.BulkMerge(lsitSalesParcelReceiving);
        }

        public void ImportAjustments(List<SaleAdjustment> saleAdjustment, Client client, CardtrueModel.File file, Acquirer acquirer, TimeZoneInfo cardtrueTimeZone, TimeZoneInfo clientTimeZone, TimeZoneInfo acquirersTimeZone)
        {
            var ctx = new CardtrueEntities();
            ctx.Configuration.LazyLoadingEnabled = false;

            var listAjustmentsInsert = new List<SaleAdjustment>();
            var listAjustmentSaleInsert = new List<SaleAdjustmentSale>();

            foreach (var adjustment in saleAdjustment)
            {
                var salesidsNsu = adjustment.SaleAdjustmentSales.Select(t => t.Sale.NsuDoc).ToList();
                var salesidsTids = adjustment.SaleAdjustmentSales.Select(t => t.Sale.Tid).ToList();

                var sales = ctx.Sale.Where(p => salesidsNsu.Contains(p.NsuDoc) && salesidsTids.Contains(p.Tid)).ToList();

                foreach (var sale in adjustment.SaleAdjustmentSales)
                {
                    var getSale = sales.Where(s => s.NsuDoc == sale.Sale.NsuDoc && s.Tid == sale.Sale.Tid).FirstOrDefault();

                    if (getSale != null)
                    {
                        sale.SalesId = getSale.SalesId;
                        listAjustmentSaleInsert.Add(sale);
                    }
                    else
                    {

                    }
                }

                listAjustmentsInsert.Add(adjustment);
            }

            ctx = new CardtrueEntities();
            ctx.BulkInsert(listAjustmentsInsert);
            ctx.BulkInsert(listAjustmentSaleInsert);
        }

        public void ImportExpenses(List<SummaryOperation> expenses, Client client, CardtrueModel.File file, Acquirer acquirer, TimeZoneInfo cardtrueTimeZone, TimeZoneInfo clientTimeZone, TimeZoneInfo acquirersTimeZone)
        {
            var ctx = new CardtrueEntities();
            var listExpense = new List<Expense>();

            foreach (var item in expenses)
            {
                var expense = new Expense();

                //expense.ExpensesId = 
                var originAdjustmentTypes = ctx.OriginAdjustmentType.Where(o => o.OriginAdjustmentCode == item.OriginAdjustmentCode).FirstOrDefault();

                expense.Description = originAdjustmentTypes.Description;
                expense.OriginAdjustmentTypesId = originAdjustmentTypes.OriginAdjustmentTypesId;
                expense.Date = item.Date;
                expense.GrossValue = item.GrossValue;
                expense.Number = item.UniqueCode;
                //expense.EstablishmentsMachinesId

                //busca o estabelecimento
                if (item.EstablishmentsId != null)
                {
                    expense.EstablishmentsId = item.EstablishmentsId;
                }

                //expense.SummaryOperationsId = item.SummaryOperationsId;

                //tipo de produto na despesa
                if (item.ProductTypeId != null)
                {
                    expense.ProductTypeId = item.ProductTypeId;
                }

                //tbandeira na despesa
                if (item.FlagId != null)
                {
                    expense.FlagId = item.FlagId;
                }

                if (item.StatusPaymentTypesId != null)
                {
                    expense.StatusPaymentTypesId = item.StatusPaymentTypesId;
                }

                expense.GrossValue = item.GrossValue;
                expense.DateUTC = item.Date;
                expense.TransactionTypeId = item.TransactionTypeId;

                listExpense.Add(expense);
            }

            ctx = new CardtrueEntities();
            ctx.BulkInsert(listExpense);
        }

        public void ImportExpensesPayment(List<SummaryOperation> expenses, Client client, CardtrueModel.File file, Acquirer acquirer, TimeZoneInfo cardtrueTimeZone, TimeZoneInfo clientTimeZone, TimeZoneInfo acquirersTimeZone)
        {
            var ctx = new CardtrueEntities();
            var listExpense = new List<Expense>();
            var listExpenseUpdate = new List<Expense>();


            var uniqueCode = expenses.Select(t => t.UniqueCode).ToList();

            var codes = ctx.Expense.Where(f => uniqueCode.Contains(f.Number)).ToList();

            foreach (var item in expenses)
            {
                var expense = new Expense();
                var teste = codes.Where(c => c.Number == item.UniqueCode).FirstOrDefault();

                if (teste != null)
                {

                    if (item.StatusPaymentTypesId != null)
                    {
                        teste.StatusPaymentTypesId = item.StatusPaymentTypesId;
                    }
                    //expense.Date = DateTime.Now;
                    //expense.PaymentDate = item.DatePayment;

                    listExpense.Add(teste);
                }
                else
                {
                    //var expense = new Expense();

                    //expense.ExpensesId = 
                    var originAdjustmentTypes = ctx.OriginAdjustmentType.Where(o => o.OriginAdjustmentCode == item.OriginAdjustmentCode).FirstOrDefault();

                    expense.Description = originAdjustmentTypes.Description;
                    expense.OriginAdjustmentTypesId = originAdjustmentTypes.OriginAdjustmentTypesId;
                    expense.Date = DateTime.Now;
                    expense.GrossValue = item.GrossValue;
                    expense.Number = item.UniqueCode;
                    //expense.EstablishmentsMachinesId

                    //busca o estabelecimento
                    if (item.EstablishmentsId != null)
                    {
                        expense.EstablishmentsId = item.EstablishmentsId;
                    }

                    //expense.SummaryOperationsId = item.SummaryOperationsId;

                    //tipo de produto na despesa
                    if (item.ProductTypeId != null)
                    {
                        expense.ProductTypeId = item.ProductTypeId;
                    }

                    //tbandeira na despesa
                    if (item.FlagId != null)
                    {
                        expense.FlagId = item.FlagId;
                    }

                    if (item.StatusPaymentTypesId != null)
                    {
                        expense.StatusPaymentTypesId = item.StatusPaymentTypesId;
                    }

                    expense.GrossValue = item.GrossValue;
                    expense.DateUTC = DateTime.Now;
                    expense.TransactionTypeId = item.TransactionTypeId;
                    expense.PaymentDate = DateTime.Now;

                    listExpenseUpdate.Add(expense);
                }
            }
            ctx = new CardtrueEntities();
            ctx.BulkUpdate(listExpense);

            ctx = new CardtrueEntities();
            ctx.BulkInsert(listExpenseUpdate);
        }

        public void ClientTransaction(List<Sale> listSale)
        {
            var ctx = new CardtrueEntities();

            foreach (var item in listSale)
            {
                var clienteTransactions = ctx.ClientTransactionPayment.Where(t => (t.TransactionCode == item.NsuDoc || t.TransactionCode == item.Tid)).FirstOrDefault();

                if (clienteTransactions != null)
                {
                    item.ClientTransactionPaymentId = clienteTransactions.ClientTransactionPaymentId;
                    item.ClientTransactionId = clienteTransactions.ClientTransactionId;

                }
            }

            ctx.BulkMerge(listSale);
        }
    }
}
