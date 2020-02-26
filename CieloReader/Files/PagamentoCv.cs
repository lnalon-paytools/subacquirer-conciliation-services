using BaseReader.Edi;
using BaseReader.EDI;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using BaseReader.Edi.Enuns;
using BaseReader.Models;
using BaseReader.Context;

namespace CieloReader.Files
{
    [FileType("4", "CIELO04", "PAGAMENTO COM CV")]
    public class PagamentoCv : AbstractTypeFile, ITypeFile
    {
        public void AddLine(List<RecordEdi> Lines)
        {
            this.Lines = Lines;
        }

        public RecordEdi GetTrailler()
        {
            var header = this.Lines.FirstOrDefault(l => l.TypeRecord == TypeRecordEdi.TreTrailler);

            return header;
        }

        public RecordEdi GetHeader()
        {
            var header = this.Lines.FirstOrDefault(l => l.TypeRecord == TypeRecordEdi.TreHeader);

            return header;
        }

        //public PagamentoCv()
        //{
        //    if (DetalheRo == null)
        //    {
        //        DetalheRo = new List<DetalheRoEdiCielo>();
        //    }

        //    if (DetalheCv == null)
        //    {
        //        DetalheCv = new List<DetalheCvEdiCielo>();
        //    }

        //    if (ListVendaCvPFuturoItem == null)
        //    {
        //        ListVendaCvPFuturoItem = new List<VendaCvPFuturoItem>();
        //    }
        //}

        ///// <summary>
        ///// Tabela D - Tipo 0 - Header
        ///// </summary>
        //public HeaderEdiCielo Header { get; set; }

        ///// <summary>
        ///// Tabela J - Tipo 6 - Detalhe dos ROs da data antecipada
        ///// </summary>
        //public List<DetalheRoEdiCielo> DetalheRo { get; set; }

        ///// <summary>
        ///// Tabela F - Tipo 2 - Detalhe do comprovante de venda (CV)
        ///// </summary>
        //public List<DetalheCvEdiCielo> DetalheCv { get; set; }

        ///// <summary>
        ///// Tabela M Trailer
        ///// </summary>
        //public TrailerEdiCielo Trailer { get; set; }

        //public List<VendaCvPFuturoItem> ListVendaCvPFuturoItem { get; set; }
        //public void Compile(Client client, Acquirer acquirer, System.IO.FileInfo fileInfo, EdiMailbox mailBox, EdiEstablishment ediEstablishment)
        //{
        //    //vendas - pagamentos
        //    var rosvenda2e = DetalheRo.Where(r => r.TipoTransação.TransactionTypeId == 1).ToList();

        //    //ajsutes a credito
        //    var rosvenda2e1 = DetalheRo.Where(r => r.TipoTransação.TransactionTypeId == 2).ToList();

        //    foreach (var item in rosvenda2e1)
        //    {
        //        var teste = "";
        //    }

        //    //ajuste a debito
        //    var rosvenda2e2 = DetalheRo.Where(r => r.TipoTransação.TransactionTypeId == 3).ToList();
        //    var SaleAdjustmentList = new List<SaleAdjustment>();

        //    foreach (var item in rosvenda2e2)
        //    {
        //        var gddgdhs1 = DetalheCv.Where(c => c.NumeroRo == item.NumeroRo && c.NumeroUnicoTransacao.Substring(0, 22) == item.NumeroUnicoRo.Substring(0, 22)).ToList();

        //        if(item.NumeroUnicoRo == "1421312603555640000000")
        //        {
        //            var teteteyeu = "";
        //        }

        //        //grava o ajjuste
        //        var saleAjust = new SaleAdjustment();
        //        saleAjust.SaleAdjustmentsId = Guid.NewGuid();
        //        saleAjust.OriginAdjustmentTypesId = item.OrigemAjuste.OriginAdjustmentTypesId;
        //        saleAjust.Date = DateTime.ParseExact(item.DataApresentação, "yyMMdd", CultureInfo.InvariantCulture);
        //        saleAjust.GrossAdjustmentValue = Convert.ToDecimal(item.SinalValorBruto + item.ValorBruto) / 100;
        //        saleAjust.NetAdjustmentValue = Convert.ToDecimal(item.SinalValorLiquido + item.ValorLiquido) / 100;

        //        SaleAdjustmentList.Add(saleAjust);
        //    }

        //    //pacote cielo - despesas
        //    var rosvenda2e3 = DetalheRo.Where(r => r.TipoTransação.TransactionTypeId == 4).ToList();
        //    var listExpances = new List<SummaryOperation>();

        //    foreach (var ro in rosvenda2e3)
        //    {
        //        var summaryOperations = new SummaryOperation
        //        {
        //            SummaryOperationsId = Guid.NewGuid(),
        //            UniqueCode = ro.NumeroUnicoRo,
        //            ClientId = client.ClientId,
        //            //FileId = file.FileId,
        //            ProductTypeId = ro.IdentificadorProduto == null ? (int?)null : ro.IdentificadorProduto.ProductTypeId,
        //            FlagId = ro.CodigoBandeira == null ? (int?)null : ro.CodigoBandeira.BrandId,
        //            Date = DateTime.ParseExact(ro.DataApresentação, "yyMMdd", CultureInfo.InvariantCulture),
        //            DatePayment = ro.DataPrevistaPagamento,
        //            StatusPaymentTypesId = ro.StatusPagamento.StatusPaymentTypesId,
        //            ParcelNumber = ro.Parcela == 0 ? 1 : ro.Parcela,
        //            //EstablishmentCodeCentralizer = ,
        //            GrossValue = Convert.ToDecimal(ro.SinalValorBruto + ro.ValorBruto) / 100,
        //            OriginAdjustmentCode = ro.OrigemAjuste.OriginAdjustmentCode,
        //            Code = ro.NumeroRo,
        //            BankId = ro.Banco == null ? null : ro.Banco.BankId,
        //            TransactionTypeId = ro.TipoTransação.TransactionTypeId,
        //            SummaryOperationParentsId = null,
        //            //EstablishmentsId = establishmentsId.EstablishmentsId,
        //        };

        //        listExpances.Add(summaryOperations);
        //    }

        //    //reagendamento
        //    var rosvenda2e4 = DetalheRo.Where(r => r.TipoTransação.TransactionTypeId == 5).ToList();

        //    foreach (var item in rosvenda2e4)
        //    {
        //        var teste = "";
        //    }

        //    //intance
        //    var context = new CardtrueEntities();
        //    var reconciliation = new ReconciliationSales();

        //    //datas
        //    #region fuso horario
        //    var cardtrueTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time");
        //    var clientTimeZone = TimeZoneInfo.FindSystemTimeZoneById(client.Timezone.Identifier);
        //    var acquirersTimeZone = TimeZoneInfo.FindSystemTimeZoneById(acquirer.Timezone.Identifier);
        //    #endregion

        //    //import file
        //    var file = reconciliation.ImportFile(Header, fileInfo, client, mailBox, Trailer, ediEstablishment);

        //    //import payments
        //    var listaSaleSaleReceiving = new List<SaleReceiving>();

        //    foreach (var item in rosvenda2e)
        //    {
        //        var gddgdhs1 = DetalheCv.Where(c => c.NumeroRo == item.NumeroRo && c.NumeroUnicoTransacao.Substring(0, 22) == item.NumeroUnicoRo.Substring(0, 22)).ToList();

        //        //recebimento
        //        var saleReceiving = new SaleReceiving();
        //        saleReceiving.SaleReceivingId = Guid.NewGuid();
        //        saleReceiving.GrossValue = Convert.ToDecimal(item.SinalValorBruto + item.ValorBruto) / 100;
        //        saleReceiving.NetValue = Convert.ToDecimal(item.SinalValorLiquido + item.ValorLiquido) / 100;
        //        saleReceiving.GrossValueAnticipated = Convert.ToDecimal(item.SinalValorBrutoAntecipado + item.ValorBrutoAntecipado) / 100;
        //        saleReceiving.FinancialProductIdentifier = item.IdentificadorProdutoFinanceiro;
        //        saleReceiving.StatusPaymentTypesId = item.StatusPagamento.StatusPaymentTypesId;
        //        saleReceiving.BankId = item.Banco.BankId;
        //        saleReceiving.BankBrach = item.Agência;
        //        saleReceiving.BankAccount = item.ContaCorrente;
        //        saleReceiving.DateReceived = DateTime.ParseExact(item.DataEnvioParaBanco, "yyMMdd", CultureInfo.InvariantCulture);

        //        if (!string.IsNullOrEmpty(item.DataEnvioParaBanco))
        //        {
        //            saleReceiving.SendDate = DateTime.ParseExact(item.DataEnvioParaBanco, "yyMMdd", CultureInfo.InvariantCulture);
        //        }

        //        listaSaleSaleReceiving.Add(saleReceiving);

        //        foreach (var cv in gddgdhs1)
        //        {
        //            var sle = new VendaCvPFuturoItem();
        //            sle.Ro = item;
        //            sle.SaleReceiving = saleReceiving;
        //            sle.Sale = cv;

        //            ListVendaCvPFuturoItem.Add(sle);
        //        }

        //        //import sales
        //        //var salesss = reconciliation.ImportSales(ListVendaCvPFuturoItem, client, file, acquirer, cardtrueTimeZone, clientTimeZone, acquirersTimeZone);

        //        //ajustment
        //        context = new CardtrueEntities();
        //        context.BulkMerge(SaleAdjustmentList);

        //        //receiving
        //        context = new CardtrueEntities();
        //        context.BulkMerge(listaSaleSaleReceiving);

        //        //import expance
        //        //reconciliation.ImportExpensesPayment(listExpances, client, file, acquirer, cardtrueTimeZone, clientTimeZone, acquirersTimeZone);

        //        //payments
        //        //reconciliation.ImportSalesPayment(ListVendaCvPFuturoItem, client, file, acquirer, cardtrueTimeZone, clientTimeZone, acquirersTimeZone);

        //        //make a imported
        //        context = new CardtrueEntities();
        //        file.Imported = true;
        //        file.ImportedDate = TimeZoneInfo.ConvertTime(DateTime.Now, TimeZoneInfo.Local, clientTimeZone);
        //        file.ImportedDateUTC = DateTime.UtcNow;

        //        //save
        //        context.Entry(file).State = EntityState.Modified;
        //        context.SaveChanges();
        //    }
        //}

        //public void RenderDashBoardIndicator()
        //{
        //    var context = new CardtrueEntities();

        //    var query = context.SaleReceiving.Where(p => p.StatusPaymentTypesId == 4)
        //        //var query = context.SalesParcelReceiving.Include("Sale").Include("SalesParcel").Where(p => p.SalesParcel.StatusPaymentTypesId == 4)
        //    .GroupBy(l => new
        //    {
        //        l.DateReceived.Value.Day,
        //        l.DateReceived.Value.Month,
        //        l.DateReceived.Value.Year,
        //    })
        //    .Select(lg => new
        //    {
        //        Key = lg.Key,
        //        Total = lg.Count(),
        //        ReceivingValue = lg.Sum(w => w.NetValue),
        //        SalesReceivingQtd = lg.Select(y => y.SalesParcelReceivings).Count(),
        //        Year = lg.Key.Year,
        //        Month = lg.Key.Month,
        //        Day = lg.Key.Day,
        //        AffiliatesId = 15
        //    });

        //    var lista = query.ToList();

        //    if (lista.Any())
        //    {
        //        var day = query.Min(m => m.Day);
        //        var year = query.Min(m => m.Year);
        //        var month = query.Min(m => m.Month);

        //        var daym = query.Max(m => m.Day);
        //        var yearm = query.Max(m => m.Year);
        //        var monthm = query.Max(m => m.Month);

        //        var min = new DateTime(year, month, day);
        //        //var max = new DateTime(yearm, monthm, daym);
        //        DateTime testData;

        //        if (!DateTime.TryParse(string.Format("{0}/{1}/{2}", yearm, monthm, day), out testData))
        //        {
        //            var days = DateTime.DaysInMonth(yearm, monthm);
        //            //max = new DateTime(yearm, monthm, days);
        //        };

        //        var dashResult = context.DashboardIndicator.Where(t => t.Date >= min && t.Date <= testData).ToList();

        //        var dashIndicatorList = new List<DashboardIndicator>();

        //        foreach (var item in query)
        //        {
        //            var teste = dashResult.FirstOrDefault(t => t.Date == new DateTime(item.Year, item.Month, item.Day) && t.AffiliatesId == Convert.ToInt32(item.AffiliatesId)) ?? new DashboardIndicator();

        //            //if (item.Year == 2015 && item.Month == 09 && item.Day == 02)
        //            //{
        //            //    var testess = "";
        //            //}

        //            var receivingValue = item.ReceivingValue;

        //            if (teste.ReceivingValue != null)
        //            {
        //                receivingValue += teste.ReceivingValue;
        //            }

        //            var salesReceivingQtd = item.SalesReceivingQtd;

        //            if (teste.SalesReceivingQtd != null)
        //            {
        //                salesReceivingQtd += Convert.ToInt32(teste.SalesReceivingQtd);
        //            }

        //            //var parcels = context.SalesParcelReceiving.Where(t=>t.SaleReceivingId.Equals(item.s))

        //            var dash = new DashboardIndicator
        //            {
        //                AffiliatesId = Convert.ToInt32(item.AffiliatesId),
        //                SalesPendencyQtd = teste.SalesPendencyQtd ?? 0,
        //                SalesPendencyValue = teste.SalesPendencyValue ?? 0,
        //                SalesCanceledQtd = teste.SalesCanceledQtd ?? 0,
        //                SalesCanceledValue = teste.SalesCanceledValue ?? 0,
        //                SalesQtd = teste.SalesQtd ?? 0,
        //                SalesValue = teste.SalesValue ?? 0,
        //                ChargebackQtd = teste.ChargebackQtd ?? 0,
        //                ChargebackValue = teste.ChargebackValue ?? 0,
        //                Date = new DateTime(item.Year, item.Month, item.Day),
        //                SalesReceivingQtd = Convert.ToInt32(salesReceivingQtd),
        //                ReceivingValue = Convert.ToDecimal(receivingValue),
        //                ClientId = 2025
        //            };

        //            dashIndicatorList.Add(dash);
        //        }

        //        try
        //        {
        //            context.BulkMerge(dashIndicatorList);
        //        }
        //        catch (Exception ex)
        //        {
        //            string json = JsonConvert.SerializeObject(dashIndicatorList);

        //            var sw = new System.IO.StreamWriter(@"J:\Conciliacao\pagar.me\logsJson\" + Guid.NewGuid() + ".json", true);
        //            sw.WriteLine(json);
        //            sw.Close();
        //        }
        //    }
        //}

        //public void RenderDashBoardIndicatorP()
        //{
        //    var context = new CardtrueEntities();

        //    var query = context.SalesParcel.Where(p => p.StatusPaymentTypesId == 4 && p.Expiration != null)
        //        //var query = context.SalesParcelReceiving.Include("Sale").Include("SalesParcel").Where(p => p.SalesParcel.StatusPaymentTypesId == 4)
        //    .GroupBy(l => new
        //    {
        //        l.Expiration.Value.Day,
        //        l.Expiration.Value.Month,
        //        l.Expiration.Value.Year
        //    })
        //    .Select(lg => new
        //    {
        //        Key = lg.Key,
        //        Total = lg.Count(),
        //        ReceivingValue = lg.Sum(w => w.PayValue),
        //        SalesReceivingQtd = lg.Count(),
        //        Year = lg.Key.Year,
        //        Month = lg.Key.Month,
        //        Day = lg.Key.Day,
        //        AffiliatesId = 15,
        //    });

        //    var lista = query.ToList();

        //    if (lista.Any())
        //    {
        //        var day = query.Min(m => m.Day);
        //        var year = query.Min(m => m.Year);
        //        var month = query.Min(m => m.Month);

        //        var daym = query.Max(m => m.Day);
        //        var yearm = query.Max(m => m.Year);
        //        var monthm = query.Max(m => m.Month);

        //        var min = new DateTime(year, month, day);
        //        //var max = new DateTime(yearm, monthm, daym);
        //        DateTime testData;

        //        if (!DateTime.TryParse(string.Format("{0}/{1}/{2}", yearm, monthm, day), out testData))
        //        {
        //            var days = DateTime.DaysInMonth(yearm, monthm);
        //            //max = new DateTime(yearm, monthm, days);
        //        };

        //        var dashResult = context.DashboardIndicator.Where(t => t.Date >= min && t.Date <= testData).ToList();

        //        var dashIndicatorList = new List<DashboardIndicator>();

        //        foreach (var item in query)
        //        {
        //            var teste = dashResult.FirstOrDefault(t => t.Date == new DateTime(item.Year, item.Month, item.Day) && t.AffiliatesId == Convert.ToInt32(item.AffiliatesId)) ?? new DashboardIndicator();

        //            //if (item.Year == 2015 && item.Month == 09 && item.Day == 02)
        //            //{
        //            //    var testess = "";
        //            //}

        //            var receivingValue = item.ReceivingValue;

        //            if (teste.ReceivingValue != null)
        //            {
        //                receivingValue += teste.ReceivingValue;
        //            }

        //            var salesReceivingQtd = item.SalesReceivingQtd;

        //            if (teste.SalesReceivingQtd != null)
        //            {
        //                salesReceivingQtd += Convert.ToInt32(teste.SalesReceivingQtd);
        //            }

        //            //var parcels = context.SalesParcelReceiving.Where(t=>t.SaleReceivingId.Equals(item.s))

        //            var dash = new DashboardIndicator
        //            {
        //                ID = teste.ID,
        //                AffiliatesId = Convert.ToInt32(item.AffiliatesId),
        //                SalesPendencyQtd = teste.SalesPendencyQtd ?? 0,
        //                SalesPendencyValue = teste.SalesPendencyValue ?? 0,
        //                SalesCanceledQtd = teste.SalesCanceledQtd ?? 0,
        //                SalesCanceledValue = teste.SalesCanceledValue ?? 0,
        //                SalesQtd = teste.SalesQtd ?? 0,
        //                SalesValue = teste.SalesValue ?? 0,
        //                ChargebackQtd = teste.ChargebackQtd ?? 0,
        //                ChargebackValue = teste.ChargebackValue ?? 0,
        //                Date = new DateTime(item.Year, item.Month, item.Day),
        //                SalesReceivingQtd = Convert.ToInt32(salesReceivingQtd),
        //                ReceivingValue = Convert.ToDecimal(receivingValue),
        //                ClientId = 2025
        //            };

        //            dashIndicatorList.Add(dash);
        //        }

        //        try
        //        {
        //            context.BulkMerge(dashIndicatorList);
        //        }
        //        catch (Exception)
        //        {
        //            string json = JsonConvert.SerializeObject(dashIndicatorList);

        //            var sw = new System.IO.StreamWriter(@"J:\Conciliacao\pagar.me\logsJson\" + Guid.NewGuid() + ".json", true);
        //            sw.WriteLine(json);
        //            sw.Close();
        //        }
        //    }
        //}

        //public void RenderDashBoardIndicatorCanceledCk()
        //{
        //    //var context = new CardtrueEntities();

        //    //var query = context.SaleReceiving.Where(p => p.OriginAdjustmentTypesId != 17 || p.OriginAdjustmentTypesId != 51 || p.OriginAdjustmentTypesId != 12)
        //    //    //var query = context.SalesParcelReceiving.Include("Sale").Include("SalesParcel").Where(p => p.SalesParcel.StatusPaymentTypesId == 4)
        //    //.GroupBy(l => new
        //    //{
        //    //    l.DateReceived.Value.Day,
        //    //    l.DateReceived.Value.Month,
        //    //    l.DateReceived.Value.Year,
        //    //})
        //    //.Select(lg => new
        //    //{
        //    //    Key = lg.Key,
        //    //    Total = lg.Count(),
        //    //    ChargebackValue = lg.Sum(w => w.NetValue),
        //    //    ChargebackQtd = lg.Select(y => y.SalesParcelReceivings).Count(),
        //    //    Year = lg.Key.Year,
        //    //    Month = lg.Key.Month,
        //    //    Day = lg.Key.Day,
        //    //    AffiliatesId = 2
        //    //});

        //    //var lista = query.ToList();

        //    //if (lista.Any())
        //    //{
        //    //    var day = query.Min(m => m.Day);
        //    //    var year = query.Min(m => m.Year);
        //    //    var month = query.Min(m => m.Month);

        //    //    var daym = query.Max(m => m.Day);
        //    //    var yearm = query.Max(m => m.Year);
        //    //    var monthm = query.Max(m => m.Month);

        //    //    var min = new DateTime(year, month, day);
        //    //    //var max = new DateTime(yearm, monthm, daym);
        //    //    DateTime testData;

        //    //    if (!DateTime.TryParse(string.Format("{0}/{1}/{2}", yearm, monthm, day), out testData))
        //    //    {
        //    //        var days = DateTime.DaysInMonth(yearm, monthm);
        //    //        //max = new DateTime(yearm, monthm, days);
        //    //    };

        //    //    var dashResult = context.DashboardIndicator.Where(t => t.Date >= min && t.Date <= testData).ToList();

        //    //    var dashIndicatorList = new List<DashboardIndicator>();

        //    //    foreach (var item in query)
        //    //    {
        //    //        var teste = dashResult.FirstOrDefault(t => t.Date == new DateTime(item.Year, item.Month, item.Day) && t.AffiliatesId == Convert.ToInt32(item.AffiliatesId)) ?? new DashboardIndicator();

        //    //        //if (item.Year == 2015 && item.Month == 09 && item.Day == 02)
        //    //        //{
        //    //        //    var testess = "";
        //    //        //}

        //    //        var receivingValue = item.ChargebackValue;

        //    //        if (teste.ReceivingValue != null)
        //    //        {
        //    //            receivingValue += teste.ChargebackValue;
        //    //        }

        //    //        var salesReceivingQtd = item.ChargebackQtd;

        //    //        if (teste.SalesReceivingQtd != null)
        //    //        {
        //    //            salesReceivingQtd += Convert.ToInt32(teste.ChargebackQtd);
        //    //        }

        //    //        //var parcels = context.SalesParcelReceiving.Where(t=>t.SaleReceivingId.Equals(item.s))

        //    //        var dash = new DashboardIndicator
        //    //        {
        //    //            AffiliatesId = Convert.ToInt32(item.AffiliatesId),
        //    //            SalesPendencyQtd = teste.SalesPendencyQtd ?? 0,
        //    //            SalesPendencyValue = teste.SalesPendencyValue ?? 0,
        //    //            SalesCanceledQtd = teste.SalesCanceledQtd ?? 0,
        //    //            SalesCanceledValue = teste.SalesCanceledValue ?? 0,
        //    //            SalesQtd = teste.SalesQtd ?? 0,
        //    //            SalesValue = teste.SalesValue ?? 0,
        //    //            ChargebackQtd = salesReceivingQtd,
        //    //            ChargebackValue = receivingValue,
        //    //            Date = new DateTime(item.Year, item.Month, item.Day),
        //    //            SalesReceivingQtd = teste.SalesReceivingQtd ?? 0,
        //    //            ReceivingValue = teste.ReceivingValue ?? 0,
        //    //            ClientId = 2025
        //    //        };

        //    //        dashIndicatorList.Add(dash);
        //    //    }

        //    //    try
        //    //    {
        //    //        context.BulkMerge(dashIndicatorList);
        //    //    }
        //    //    catch (Exception)
        //    //    {
        //    //        string json = JsonConvert.SerializeObject(dashIndicatorList);

        //    //        var sw = new System.IO.StreamWriter(@"J:\Conciliacao\pagar.me\logsJson\" + Guid.NewGuid() + ".json", true);
        //    //        sw.WriteLine(json);
        //    //        sw.Close();
        //    //    }
        //    //}
        //}

        //public void RenderDashBoardIndicatorCanceledCk1()
        //{
        //    //var context = new CardtrueEntities();

        //    //var query = context.SaleReceiving.Where(p => p.OriginAdjustmentTypesId == 17)
        //    //    //var query = context.SalesParcelReceiving.Include("Sale").Include("SalesParcel").Where(p => p.SalesParcel.StatusPaymentTypesId == 4)
        //    //.GroupBy(l => new
        //    //{
        //    //    l.DateReceived.Value.Day,
        //    //    l.DateReceived.Value.Month,
        //    //    l.DateReceived.Value.Year,
        //    //})
        //    //.Select(lg => new
        //    //{
        //    //    Key = lg.Key,
        //    //    Total = lg.Count(),
        //    //    ChargebackValue = lg.Sum(w => w.NetValue),
        //    //    ChargebackQtd = lg.Select(y => y.SalesParcelReceivings).Count(),
        //    //    Year = lg.Key.Year,
        //    //    Month = lg.Key.Month,
        //    //    Day = lg.Key.Day,
        //    //    AffiliatesId = 2
        //    //});

        //    //var lista = query.ToList();

        //    //if (lista.Any())
        //    //{
        //    //    var day = query.Min(m => m.Day);
        //    //    var year = query.Min(m => m.Year);
        //    //    var month = query.Min(m => m.Month);

        //    //    var daym = query.Max(m => m.Day);
        //    //    var yearm = query.Max(m => m.Year);
        //    //    var monthm = query.Max(m => m.Month);

        //    //    var min = new DateTime(year, month, day);
        //    //    //var max = new DateTime(yearm, monthm, daym);
        //    //    DateTime testData;

        //    //    if (!DateTime.TryParse(string.Format("{0}/{1}/{2}", yearm, monthm, day), out testData))
        //    //    {
        //    //        var days = DateTime.DaysInMonth(yearm, monthm);
        //    //        //max = new DateTime(yearm, monthm, days);
        //    //    };

        //    //    var dashResult = context.DashboardIndicator.Where(t => t.Date >= min && t.Date <= testData).ToList();

        //    //    var dashIndicatorList = new List<DashboardIndicator>();

        //    //    foreach (var item in query)
        //    //    {
        //    //        var teste = dashResult.FirstOrDefault(t => t.Date == new DateTime(item.Year, item.Month, item.Day) && t.AffiliatesId == Convert.ToInt32(item.AffiliatesId)) ?? new DashboardIndicator();

        //    //        //if (item.Year == 2015 && item.Month == 09 && item.Day == 02)
        //    //        //{
        //    //        //    var testess = "";
        //    //        //}

        //    //        var receivingValue = item.ChargebackValue;

        //    //        if (teste.ReceivingValue != null)
        //    //        {
        //    //            receivingValue += teste.SalesCanceledValue;
        //    //        }

        //    //        var salesReceivingQtd = item.ChargebackQtd;

        //    //        if (teste.SalesReceivingQtd != null)
        //    //        {
        //    //            salesReceivingQtd += Convert.ToInt32(teste.SalesCanceledQtd);
        //    //        }

        //    //        //var parcels = context.SalesParcelReceiving.Where(t=>t.SaleReceivingId.Equals(item.s))

        //    //        var dash = new DashboardIndicator
        //    //        {
        //    //            AffiliatesId = Convert.ToInt32(item.AffiliatesId),
        //    //            SalesPendencyQtd = teste.SalesPendencyQtd ?? 0,
        //    //            SalesPendencyValue = teste.SalesPendencyValue ?? 0,
        //    //            SalesCanceledQtd = salesReceivingQtd,
        //    //            SalesCanceledValue = receivingValue,
        //    //            SalesQtd = teste.SalesQtd ?? 0,
        //    //            SalesValue = teste.SalesValue ?? 0,
        //    //            ChargebackQtd = teste.ChargebackQtd ?? 0,
        //    //            ChargebackValue = teste.ChargebackValue ?? 0,
        //    //            Date = new DateTime(item.Year, item.Month, item.Day),
        //    //            SalesReceivingQtd = teste.SalesReceivingQtd ?? 0,
        //    //            ReceivingValue = teste.ReceivingValue ?? 0,
        //    //            ClientId = 2025
        //    //        };

        //    //        dashIndicatorList.Add(dash);
        //    //    }

        //    //    try
        //    //    {
        //    //        context.BulkMerge(dashIndicatorList);
        //    //    }
        //    //    catch (Exception)
        //    //    {
        //    //        string json = JsonConvert.SerializeObject(dashIndicatorList);

        //    //        var sw = new System.IO.StreamWriter(@"J:\Conciliacao\pagar.me\logsJson\" + Guid.NewGuid() + ".json", true);
        //    //        sw.WriteLine(json);
        //    //        sw.Close();
        //    //    }
        //    //}
        //}

        public void Import()
        {
            
        }

        public void Import(string merchantId, WebhookModel webhookModel)
        {
            throw new NotImplementedException();
        }

        public void Import(BatchFiles batchFile)
        {
            throw new NotImplementedException();
        }

        public void Import(BatchFiles batchFile, new_conciliationEntities db)
        {
            throw new NotImplementedException();
        }

        public PagamentoCv(List<RecordEdi> lines) : base(lines)
        {
        }
    }
}
