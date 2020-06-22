using BaseReader.Edi;
using BaseReader.EDI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using BaseReader.Edi.Enuns;
using CieloReader.Lines;
using CieloReader.Models;
using Newtonsoft.Json.Linq;
using EntityFramework.Utilities;
using BaseReader.Models;
using BaseReader.Context;
using BaseReader.Helpers;
using BaseReader.Services;
using CieloReader.Types;

namespace CieloReader.Files
{
    /// <summary>
    /// Conferir se todas as vendas realizadas foram recebidas pela Cielo.
    /// Vendas concluídas no dia anterior, ajustes e transações rejeitadas, com a previsão de pagamento.
    /// Todos os planos parcelados da venda realizadas no dia anterior
    /// Obs.: A previsão de pagamento é enviada somente para a primeira parcela e, caso seja alterada por causa de ajustes, os registros de reagendamento e aceleração das parcelasenvolvidas serão apresentados.
    /// Conciliação:Conferir se todas as vendas realizadas foram recebidas pela Cielo.
    /// </summary>
    [FileType("CIELO03", "CIELO03", 2, "VENDA COM CV + PARCELADO FUTURO")]
    public class Venda : AbstractTypeFile, ITypeFile
    {
        public HeaderEdiCielo Header { get; set; }
        public List<DetalheRoEdiCielo> Ros { get; set; }
        public List<DetalheCvEdiCielo> Cvs { get; set; }
        public TrailerEdiCielo Trailer { get; set; }


        public Venda(List<RecordEdi> lines) : base(lines)
        {
            Header = GetRecord<HeaderEdiCielo>();
            Trailer = GetRecord<TrailerEdiCielo>();
            Cvs = GetRecords<DetalheCvEdiCielo>();
            Ros = GetRecords<DetalheRoEdiCielo>();
        }

        public void Import()
        {
            throw new NotImplementedException();
        }

        public void Import(string merchantId, WebhookModel webhookModel)
        {
            throw new NotImplementedException();
        }

        public void Import(new_conciliationEntities db)
        {
            throw new NotImplementedException();
        }

        public void Import(new_conciliationEntities db, Importer importer)
        {
            throw new NotImplementedException();
        }

        public void Import(new_conciliationEntities db, Importer importer, int fileId)
        {
            ////var saleStatus = new List<string>()
            ////{
            ////    "01",
            ////    ""
            ////};

            //var vendasList1 = Ros.Where(a => a.Model.TipoTransacao == "02").ToList();

            //var vendasList2 = Ros.Where(a => a.Model.TipoTransacao == "03").ToList();

            //var vendasList3 = Ros.Where(a => a.Model.TipoTransacao == "04").ToList();

            //var vendasList4 = Ros.Where(a => a.Model.TipoTransacao == "05").ToList();


            //var vendasList = Ros.Where(a => a.Model.TipoTransacao == "01").ToList();

            //foreach (var ro in vendasList)
            //{
            //    var transactions = Cvs.Where(t => t.Model.NumeroRo == ro.Model.NumeroRo).ToList();
            //    var transactionsRo = Ros.Where(t => t.Model.NumeroRo == ro.Model.NumeroRo).ToList();

            //    foreach (var venda in transactions)
            //    {
            //        var testeParcelas = Cvs.Where(y => y.Model.NumeroUnicoTransacao.Substring(0, 15) == venda.Model.NumeroUnicoTransacao.Substring(0, 15)).ToList();
            //        var testeParcelasro = Ros.Where(y => y.Model.NumeroUnicoRo.Substring(0, 15) == venda.Model.NumeroUnicoTransacao.Substring(0, 15)).ToList();

            //        var parcela = Cvs.Where(t => t.Model.Nsu == venda.Model.Nsu).ToList();
            //    }
            //}





            //var fileService = new FileService();
            //var merchantService = new MerchantService();

            //if (Header.Model.EstabelecimentoMatriz != null)
            //{
            //    var companyId = Header.Model.EstabelecimentoMatriz.CompanyId;

            //    // Conta corrente
            //    var account = db.Account.FirstOrDefault(a => a.CompanyId == companyId);

            //    var merchantFile = new MerchantFile()
            //    {
            //        FileId = fileId,
            //        //FileVersion = Header.Model.VersaoLayout,
            //        //MovementDate = Header.Model.DataProcessamento,
            //        //Sequence = Convert.ToInt32(Header.Model.Sequencia),
            //        //TotalRecords = Trailer.Model.TotalRegistros,
            //        //AffiliationId = Header.Model.EstabelecimentoMatriz.AffiliationId,
            //        CompanyId = companyId
            //    };

            //    db.MerchantFile.Add(merchantFile);
            //    db.SaveChanges();

            //    var teste = Ros.Where(r => r.Model.Parcela == "01").ToList();

            //    foreach (var resumo in teste)
            //    {
            //        var vendas = Cvs.Where(c => c.Model.NumeroRo == resumo.Model.NumeroRo).ToList();

            //        foreach (var item in vendas)
            //        {
            //            var tax = merchantService.GetAffiliationTax(Header.Model.EstabelecimentoMatriz.AffiliationId, resumo.Model.CodigoBandeira.BrandId, companyId, item.Model.TotalParcelas, item.Model.TotalParcelas);

            //            var saleAmount = 0.00m;

            //            if (tax.Rate == 0)
            //            {
            //                tax.Rate = resumo.Model.TaxaComissao;
            //            }

            //            if (item.Model.ValorCompra != 0)
            //            {
            //                saleAmount = item.Model.ValorTotalVendaParcelado == 0 ? item.Model.ValorCompra : item.Model.ValorTotalVendaParcelado;
            //            }
            //            else
            //            {
            //                saleAmount = item.Model.ValorCompra;
            //            }

            //            var searchAmount = TaxHelper.CalculateNetAMount(saleAmount, resumo.Model.TaxaComissao);
            //            var originalamount = TaxHelper.ApplyTax(saleAmount, tax.Rate);

            //            //TODO:CADASTRAR A TAXA QUE VEM DO ARUQIVO

            //            var clientTransaction = db.ClientTransaction.FirstOrDefault(t => t.Nsu == item.Model.Nsu);

            //            var sale = new Sale()
            //            {
            //                //SaleId = Guid.NewGuid(),
            //                //OrderId = "",
            //                //CardNumber = item.Model.NumeroCartao.Number,
            //                //IssueDate = item.Model.DataVendaAjuste.ToUniversalTime(),
            //                //ParcelQtd = item.Model.TotalParcelas,
            //                //Expiration = resumo.Model.DataPrevistaPagamento,
            //                //TaxCouponNumber = "",
            //                //UniqueTransactionNumber = Guid.NewGuid(),
            //                //NsuDoc = item.Model.Nsu.ToString(),
            //                //Tid = item.Model.Tid,

            //                //// Valor original caluclado pelo cadastro.
            //                //OriginalGrossValue = originalamount.GrossAmount,
            //                //OriginalTax = originalamount.Tax,
            //                //OriginalValueTax = originalamount.TaxAmount,
            //                //OriginalValueLiquid = originalamount.NetAmount,

            //                //// Valor recebido pela adquirente
            //                //GrossValueReceived = searchAmount.GrossAmount,
            //                //ReceivedTax = searchAmount.Tax,
            //                //ValueTaxReceived = searchAmount.TaxAmount,
            //                //LiquidValueReceived = searchAmount.NetAmount,
            //                //CurrencyId = 1,
            //                //Reconciled = false,
            //                //AuthorizationCode = item.Model.CodigoAutorizacao,
            //                //AntecipationPlan = "",
            //                //Rejected = "",
            //                //PayValue = 0,
            //                //ImportDate = DateTime.UtcNow,
            //                //CaptureLocalDateTime = item.Model.DataVendaAjuste.ToUniversalTime(),
            //                //CancellationCharges = 0,
            //                //Cancellations = 0,
            //                //Captures = 1,
            //                //ChargebackRefunds = 0,
            //                //Chargebacks = 0,
            //                //Payments = 0,
            //                //AdjustedAmount = 0,
            //                //CompanyId = companyId,
            //                //BinId = item.Model.NumeroCartao.Bin?.BinId,
            //                //MerchantFileId = merchantFile.MerchantFileId,
            //                //TransactionId = clientTransaction?.TransactionId,
            //                //AcquirerId = 6,
            //                //BrandId = resumo.Model.CodigoBandeira.BrandId,
            //                //CaptureMethodId = resumo.Model.MeioCaptura.CaptureMethodId,
            //                //TypeSaleId = 1,
            //                //AffiliationId = Header.Model.EstabelecimentoMatriz.AffiliationId,
            //                //ImporterId = importer.ImporterId,
            //                //LastPaymentDate = null,
            //                //LastStatusId = 1,
            //                //PaymentGatewayid = 1,
            //                //TerminalId = 1,
            //                //ProductTypeId = 1,
            //                //ResumeNumber = item.Model.NumeroRo,
            //                //AccelerationIdentifier = ""
            //            };

            //            var parcles = Cvs.Where(p => p.Model.Nsu == item.Model.Nsu).ToList();

            //            var amountinst = ReturnInstallmentAmount(saleAmount, item.Model.TotalParcelas);

            //            var j = 0;
            //            for (int i = 1; i < item.Model.TotalParcelas + 1; i++)
            //            //foreach (var parcels in parcles)
            //            {
            //                var amountP = amountinst[j];
            //                var searchAmountP = TaxHelper.SearchTax(Convert.ToDecimal(amountP), (Convert.ToDecimal(amountP) - resumo.Model.ValorComissao));
            //                var originalamountP = TaxHelper.ApplyTax(Convert.ToDecimal(amountP), tax.Rate);

            //                sale.SaleInstallment.Add(new SaleInstallment()
            //                {
            //                    CompanyId = companyId,
            //                    Expiration = resumo.Model.DataPrevistaPagamento,
            //                    InstallmentNumber = i,
            //                    IssueDate = item.Model.DataVendaAjuste.ToUniversalTime(),
            //                    NsuDocInstallment = "",
            //                    OriginalGrossValue = originalamountP.GrossAmount,
            //                    OriginalTax = originalamountP.Tax,
            //                    OriginalValueTax = originalamountP.TaxAmount,
            //                    OriginalValueLiquid = originalamountP.NetAmount,
            //                    GrossValueReceived = searchAmountP.GrossAmount,
            //                    ReceivedTax = searchAmountP.Tax,
            //                    ValueTaxReceived = searchAmountP.TaxAmount,
            //                    LiquidValueReceived = searchAmountP.NetAmount,
            //                    PayAmount = 0,
            //                    PaymentDate = null,
            //                    PrevisionPaymentDate = resumo.Model.DataPrevistaPagamento,
            //                    StatusId = (int)StatusEnum.Agendado
            //                });

            //                i++;
            //            }

            //            //sale.Expiration = sale.SaleInstallment.Max(d => d.Expiration);
            //            //sale. = sale.SaleInstallment.Max(d => d.Expiration);

            //            db.Sale.Add(sale);

            //            #region Conta corrente
            //            account.WaitingFunds += sale.LiquidValueReceived;
            //            #endregion


            //            var metadata = item.Model.ListProperties();

            //            foreach (var meta in metadata)
            //            {
            //                var metaData = new SaleMetadata()
            //                {
            //                    CompanyId = companyId,
            //                    Name = meta.Key,
            //                };

            //                if (meta.Value != null)
            //                {
            //                    metaData.Value = meta.Value.ToString();
            //                }

            //                sale.SaleMetadata.Add(metaData);
            //            }

            //            Console.WriteLine(item.Model.Nsu);
            //        }


            //        //db.SaveChanges();

            //    }
            //}
            //else
            //{
            //    fileService.UnprocessedFiles(1);
            //}

        }

        static ArrayList ReturnInstallmentAmount(decimal valor, int parcelas)
        {
            ArrayList varParcelas = new ArrayList();

            //decimal valor = 97.28m;
            //int parcelas = 3;
            int quantidadeDeDecimais = 2;

            //divide sempre arredondando para baixo
            decimal pow = (decimal)Math.Pow(10, quantidadeDeDecimais);
            decimal valorParcelas = Math.Truncate(valor / parcelas * pow) / pow;

            //pega o valor da ultima parcela
            decimal valorUltimaParcela = valor - (valorParcelas * (parcelas - 1));

            varParcelas.Add(valorUltimaParcela);

            for (int i = 0; i < parcelas - 1; i++)
            {
                varParcelas.Add(valorParcelas);
            }

            return varParcelas;
        }
    }

    public class ComprovanteVenda
    {
        public List<DetalheRoEdiCielo> Parcelas { get; set; }
        public List<DetalheCvEdiCielo> Vendas { get; set; }
        public DetalheRoEdiCielo Ro { get; set; }

        public ComprovanteVenda()
        {
            Parcelas = new List<DetalheRoEdiCielo>();
            Vendas = new List<DetalheCvEdiCielo>();
        }
    }
}
