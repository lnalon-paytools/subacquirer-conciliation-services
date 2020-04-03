using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdiqReaderClient;
using AdiqReaderClient.Models;
using BaseReader.Bus;
using BaseReader.Context;
using BaseReader.Edi;
using BaseReader.Helpers;
using BaseReader.Models;
using BaseReader.Services;
using GlobalReader.Lines;
using GlobalReader.Models;
using Microsoft.Rest;
using MongoDB.Driver;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RollbarDotNet;
using SplitCommon.Models;
using Exception = System.Exception;

namespace GlobalReader.Files
{
    [FileType("001.7e", "GLOBAL", 1013, "EXTRATO ELETR GLOBAL PAYMENTS")]
    public class GlobalExtratEletr : AbstractTypeFile, ITypeFile
    {
        public HeaderEdiGlobal Header { get; set; }
        public List<RegistroCvEdiGlobal> Cvs { get; set; }
        public List<RegistroCancelamentoEdiGlobal> Cancelations { get; set; }
        public List<RegistroAjEdiGlobal> Ajustments { get; set; }
        public TrailerEdiGlobal Trailer { get; set; }

        public GlobalExtratEletr(List<RecordEdi> lines) : base(lines)
        {
            Header = GetRecord<HeaderEdiGlobal>();
            Trailer = GetRecord<TrailerEdiGlobal>();
            Cvs = GetRecords<RegistroCvEdiGlobal>();
            Cancelations = GetRecords<RegistroCancelamentoEdiGlobal>();
            Ajustments = GetRecords<RegistroAjEdiGlobal>();
        }

        public void Import(new_conciliationEntities db)
        {
            db.Database.CommandTimeout = 0;
            var affiliationAcquirer = db.AcquirerAffiliation.FirstOrDefault(f => f.Code == Header.Model.IdentificacaoDestinario);

            var dataBase = db.Company.FirstOrDefault(c => c.Code == affiliationAcquirer.CompanyId);
            var connectionString = $"metadata=res://*/Model.csdl|res://*/Model.ssdl|res://*/Model.msl;provider=System.Data.SqlClient;provider connection string=\"data source=veripag-split-br-so.database.windows.net;initial catalog={dataBase.DefaultDatabase};user id=veripag;password=JaiQfOc^yM3p;MultipleActiveResultSets=True;App=GlobalImport\"";
            var companyDb = new SplitData.SplitDataEntities(connectionString);

            Console.WriteLine("CONCILIANDO - " + dataBase.Name);

            var tipoLiquidacao = Cvs.GroupBy(g => new { g.Model.TipoLancamento }).Select(s => new { s.Key.TipoLancamento, total = s.Count() }).ToList();

            var salesNsu = Cvs.Select(s => s.Model.NsuHostTransacao).ToList();



            var sales = companyDb.Sale.Where(s => salesNsu.Contains(s.AcquirerTransactionKey)).ToList();
            var salesgateway = companyDb.PaymentGatewayTransaction.Where(s => salesNsu.Contains(s.AcquirerNsu)).ToList();
            var salesAcquirer = companyDb.SaleAcquirer.Where(s => salesNsu.Contains(s.AcquirerTransactionKey)).ToList();
            var saleIds = sales.Select(s => s.SaleId).ToList();
            var salesInstallments = companyDb.SaleInstallment.Where(s => saleIds.Contains(s.SaleId)).ToList();

            var salesNsuCancaltion = Cancelations.Select(s => s.Model.NsuHostTransacaoOriginal).ToList();
            var salesNsuAjustment = Ajustments.Select(s => s.Model.NsuHostTransacaoOriginal).ToList();
            var salesAjustmentsCancelation = companyDb.Sale.Where(s => salesNsuCancaltion.Contains(s.AcquirerTransactionKey) || salesNsuAjustment.Contains(s.AcquirerTransactionKey)).ToList();
            var saleIdsCancelation = salesAjustmentsCancelation.Select(s => s.SaleId).ToList();
            var salesInstallmentsCancelation = companyDb.SaleInstallment.Where(s => saleIdsCancelation.Contains(s.SaleId)).ToList();

            var listSaleInsert = new List<SplitData.SaleAcquirer>();

            var listSaleUpdate = new List<SplitData.Sale>();
            var listSalInsert = new List<SplitData.Sale>();
            var listSaleAcquirerUpdate = new List<SplitData.SaleAcquirer>();
            var listSaleInstallmentUpdate = new List<SplitData.SaleInstallment>();
            var listSaleInstallmenPaymenttUpdate = new List<SplitData.SaleInstallment>();

            var saleService = new SplitCommon.Services.SaleService();

            #region Acquirer sale débito
            Console.WriteLine("VENDA ADQUIRENTE DE DÉBITO - " + dataBase.Name);

            foreach (var item in Cvs.Where(c => c.Model.TipoLancamento == "1" && c.Model.TipoProduto.SaleTypeId == 1 && c.Model.NumeroParcela == 1).ToList())
            {
                //if (item.Model.NsuHostTransacao == "000016381918")
                //{
                //    var teste = "";
                //}
                //else
                //{
                //   // continue;
                //}


                if (!salesAcquirer.Any(a => a.AcquirerTransactionKey == item.Model.NsuHostTransacao))
                {
                    Console.WriteLine(item.Model.NsuHostTransacao);

                    var acquirerSale = new SplitData.SaleAcquirer()
                    {
                        InstallmentQtd = item.Model.NumeroTotalParcelas,
                        AcquirerTransactionKey = item.Model.NsuHostTransacao,
                        AcquirersId = 1013,
                        Amount = item.Model.ValorBrutoVenda,
                        AntecipationFee = 0,
                        BrandId = item.Model.CodigoBandeira.BrandId,
                        Fee = item.Model.ValorDesconto,
                        GenerateSale = false,
                        Mid = item.Model.IdentificacaoLoja,
                        NetAmount = item.Model.ValorLiquidoVenda,
                        SerialNumber = item.Model.NumeroTerminal,
                        StatusReason = "",
                        Tid = item.Model.NumeroTerminal,
                        TransactionDate = item.Model.DataTransacao
                    };

                    var sale = sales.FirstOrDefault(s => s.AcquirerTransactionKey == item.Model.NsuHostTransacao && (s.TransactionDate.Value.Year == item.Model.DataTransacao.Date.Year && s.TransactionDate.Value.Month == item.Model.DataTransacao.Date.Month && s.TransactionDate.Value.Day == item.Model.DataTransacao.Date.Day));

                    if (sale != null)
                    {
                        acquirerSale.GenerateSale = true;
                    }

                    listSaleInsert.Add(acquirerSale);
                }
            }

            #endregion

            #region Acquirer sale crédito
            Console.WriteLine("VENDA ADQUIRENTE DE CRÉDITO - " + dataBase.Name);

            foreach (var item in Cvs.Where(c => c.Model.TipoLancamento == "0" && c.Model.TipoProduto.SaleTypeId == 2 && c.Model.NumeroParcela == 1).ToList())
            {
                //if (item.Model.NsuHostTransacao == "000016381918")
                //{
                //    var teste = "";
                //}
                //else
                //{
                //   // continue;
                //}

                if (!salesAcquirer.Any(a => a.AcquirerTransactionKey == item.Model.NsuHostTransacao))
                {
                    Console.WriteLine(item.Model.NsuHostTransacao);

                    var acquirerSale = new SplitData.SaleAcquirer()
                    {
                        InstallmentQtd = item.Model.NumeroTotalParcelas,
                        AcquirerTransactionKey = item.Model.NsuHostTransacao,
                        AcquirersId = 1013,
                        Amount = item.Model.ValorBrutoVenda,
                        AntecipationFee = 0,
                        BrandId = item.Model.CodigoBandeira.BrandId,
                        Fee = item.Model.ValorDesconto,
                        GenerateSale = false,
                        Mid = item.Model.IdentificacaoLoja,
                        NetAmount = item.Model.ValorLiquidoVenda,
                        SerialNumber = item.Model.NumeroTerminal,
                        StatusReason = "",
                        Tid = item.Model.NumeroTerminal,
                        TransactionDate = item.Model.DataTransacao
                    };

                    var sale = sales.FirstOrDefault(s => s.AcquirerTransactionKey == item.Model.NsuHostTransacao && (s.TransactionDate.Value.Year == item.Model.DataTransacao.Date.Year && s.TransactionDate.Value.Month == item.Model.DataTransacao.Date.Month && s.TransactionDate.Value.Day == item.Model.DataTransacao.Date.Day));

                    if (sale != null)
                    {
                        acquirerSale.GenerateSale = true;
                    }

                    listSaleInsert.Add(acquirerSale);
                }
            }

            #endregion

            companyDb.BulkInsert(listSaleInsert);


            listSaleInsert.AddRange(salesAcquirer);


            #region Autorização de débito

            Console.WriteLine("AUTORIZAÇÃO DE DÉBITO - " + dataBase.Name);

            foreach (var item in Cvs.Where(c => c.Model.TipoLancamento == "1" && c.Model.TipoProduto.SaleTypeId == 1 && c.Model.NumeroParcela == 1).ToList())
            {
                if (item.Model.NsuHostTransacao == "200060126746")
                {
                    var teste = "";
                }
                else
                {
                    // continue;
                }

                Console.WriteLine(item.Model.NsuHostTransacao);

                var parcels = Cvs.Where(p => p.Model.NsuHostTransacao == item.Model.NsuHostTransacao).ToList();

                var sale = sales.FirstOrDefault(s => s.AcquirerTransactionKey == item.Model.NsuHostTransacao && (s.TransactionDate.Value.Year == item.Model.DataTransacao.Date.Year && s.TransactionDate.Value.Month == item.Model.DataTransacao.Date.Month && s.TransactionDate.Value.Day == item.Model.DataTransacao.Date.Day));

                if (sale != null)
                {
                    var installments = salesInstallments.Where(i => i.SaleId == sale.SaleId).ToList();

                    sale.AcquirerAmount = item.Model.ValorLiquidoVenda;
                    sale.CardNumber = !string.IsNullOrEmpty(item.Model.NumeroCartao) ? item.Model.NumeroCartao.Replace("X", "*") : "";

                    #region Spread

                    sale.Spread = Convert.ToDecimal(sale.AcquirerAmount - sale.NetAmount);

                    #endregion

                    #region Autorização

                    if (sale.SaleStatusId == 1 || sale.SaleStatusId == 16)
                    {
                        sale.SaleStatusId = 2;
                    }

                    #endregion

                    #region Acquirersale

                    var acquierSale = listSaleInsert.FirstOrDefault(t => t.AcquirerTransactionKey == item.Model.NsuHostTransacao);
                    sale.SaleAcquirerId = acquierSale.SaleAcquirerId;

                    #endregion

                    #region parcelas

                    foreach (var installment in installments)
                    {
                        var adiqIntallment = parcels.FirstOrDefault(i => i.Model.NumeroParcela == installment.InstalmentNumber);

                        installment.AcquirerAmount = item.Model.NumeroTotalParcelas == 1 ? item.Model.ValorLiquidoVenda : item.Model.ValorLiquidoParcela;
                        installment.AcquirerAntecipatedAmount = 0;
                        installment.AcquirerPrevisionDate = adiqIntallment.Model.DataLancamento;

                        #region Autorização

                        if (installment.SaleStatusId == 1 || installment.SaleStatusId == 16)
                        {
                            installment.SaleStatusId = 2;
                        }

                        #endregion

                        listSaleInstallmentUpdate.Add(installment);
                    }

                    #endregion

                    listSaleUpdate.Add(sale);
                }
                else
                {
                    if (affiliationAcquirer.GenerateSale && !listSalInsert.Any(a => a.AcquirerTransactionKey == item.Model.NsuHostTransacao))
                    {
                        var acquierSale = listSaleInsert.FirstOrDefault(t => t.AcquirerTransactionKey == item.Model.NsuHostTransacao);
                        var saleGateway = salesgateway.FirstOrDefault(s => s.AcquirerNsu == item.Model.NsuHostTransacao && (s.Date.Value.Year == item.Model.DataTransacao.Date.Year && s.Date.Value.Month == item.Model.DataTransacao.Date.Month && s.Date.Value.Day == item.Model.DataTransacao.Date.Day));

                        var saleModel = new SaleModel()
                        {
                            SaleAcquirerId = acquierSale.SaleAcquirerId,
                            InstallmentQtd = item.Model.NumeroTotalParcelas,
                            AcquirerAmount = item.Model.ValorLiquidoVenda,
                            InstallmentAcquirerAmount = item.Model.NumeroTotalParcelas == 1 ? item.Model.ValorLiquidoVenda : item.Model.ValorLiquidoParcela,
                            AcquirerAntecipatedAmount = 0,
                            AcquirerCodeId = null,
                            AcquirerConfirmed = false,
                            AcquirerPayDate = null,
                            AcquirerTransactionKey = item.Model.NsuHostTransacao,
                            Amount = item.Model.ValorBrutoVenda,
                            AcquirersId = 1013,
                            AuthorizationCode = item.Model.CodigoAutorizacao,
                            AuthorizedAmount = item.Model.ValorBrutoVenda,
                            AuthorizedDate = item.Model.DataTransacao,
                            BrandId = item.Model.CodigoBandeira.BrandId,
                            CaptureMode = item.Model.MeioCaptura,
                            CapturedAmount = item.Model.ValorBrutoVenda,
                            CardExpirationDate = "",
                            GatewayStatusId = saleGateway?.GatewayStatusId,
                            CardNumber = item.Model.NumeroCartao,
                            TransactionDate = item.Model.DataTransacao + item.Model.HorarioTransacao,
                            CashbackAmount = 0,
                            FinishedAt = item.Model.DataTransacao,
                            FirstDigits = "",
                            HolderName = "",
                            International = false,
                            IsFraud = false,
                            LastDigits = "",
                            Mid = item.Model.IdentificacaoLoja,
                            PaymentGatewayId = saleGateway?.PaymentGatewayId,
                            RefundDate = null,
                            SaleOrigemId = null,
                            SaleTypeId = item.Model.TipoProduto.SaleTypeId,
                            StartedAt = item.Model.DataTransacao,
                            StatusReason = saleGateway == null ? "-" : saleGateway.ResponseCode,
                            TerminalNsu = item.Model.NsuHostTransacao,
                            Tid = "",
                            Terminal = new TerminalLogical()
                            {
                                LogicalNumber = item.Model.NumeroTerminal,
                                SeriaNumber = item.Model.NumeroTerminal,
                                TerminalType = ""
                            },
                            Acquirer = new AcquirerModel()
                            {
                                AcquirerName = ""

                            },
                        };

                        saleModel.InstallmentPrevision = new List<InstallmentPrevision>();
                        foreach (var installmentPrevision in parcels)
                        {
                            saleModel.InstallmentPrevision.Add(new InstallmentPrevision()
                            {
                                InstallmentNumber = installmentPrevision.Model.NumeroParcela,
                                PrevisionDate = installmentPrevision.Model.DataLancamento
                            });
                        }

                        var saleGenerated = saleService.CreateSale(saleModel, 2, companyDb, false, true);

                        if (saleGenerated != null)
                        {
                            listSalInsert.Add(saleGenerated);
                        }
                    }
                }
            }
            #endregion

            #region Autorização de crédito

            Console.WriteLine("AUTORIZAÇÃO DE CRÉDITO - " + dataBase.Name);

            foreach (var item in Cvs.Where(c => c.Model.TipoLancamento == "0" && c.Model.TipoProduto.SaleTypeId == 2 && c.Model.NumeroParcela == 1).ToList())
            {
                if (item.Model.NsuHostTransacao == "200060126746")
                {
                    var teste = "";
                }
                else
                {
                    //continue;
                }

                Console.WriteLine(item.Model.NsuHostTransacao);

                var parcels = Cvs.Where(p => p.Model.NsuHostTransacao == item.Model.NsuHostTransacao).ToList();

                var sale = sales.FirstOrDefault(s => s.AcquirerTransactionKey == item.Model.NsuHostTransacao && (s.TransactionDate.Value.Year == item.Model.DataTransacao.Date.Year && s.TransactionDate.Value.Month == item.Model.DataTransacao.Date.Month && s.TransactionDate.Value.Day == item.Model.DataTransacao.Date.Day));

                if (sale != null)
                {
                    var installments = salesInstallments.Where(i => i.SaleId == sale.SaleId).ToList();

                    sale.AcquirerAmount = item.Model.ValorLiquidoVenda;
                    sale.CardNumber = !string.IsNullOrEmpty(item.Model.NumeroCartao) ? item.Model.NumeroCartao.Replace("X", "*") : "";

                    #region Spread

                    sale.Spread = Convert.ToDecimal(sale.AcquirerAmount - sale.NetAmount);

                    #endregion

                    #region Autorização

                    if (sale.SaleStatusId == 1 || sale.SaleStatusId == 16)
                    {
                        sale.SaleStatusId = 2;
                    }

                    #endregion

                    #region Acquirersale

                    var acquierSale =
                        listSaleInsert.FirstOrDefault(t => t.AcquirerTransactionKey == item.Model.NsuHostTransacao);
                    if (acquierSale != null)
                    {
                        sale.SaleAcquirerId = acquierSale.SaleAcquirerId;
                    }

                    #endregion

                    #region parcelas

                    foreach (var installment in installments)
                    {
                        var adiqIntallment =
                            parcels.FirstOrDefault(i => i.Model.NumeroParcela == installment.InstalmentNumber || i.Model.NumeroParcela == 1);

                        installment.AcquirerAmount = item.Model.NumeroTotalParcelas == 1
                            ? item.Model.ValorLiquidoVenda
                            : item.Model.ValorLiquidoParcela;
                        installment.AcquirerAntecipatedAmount = 0;
                        installment.AcquirerPrevisionDate = adiqIntallment.Model.DataLancamento;

                        #region Autorização

                        if (installment.SaleStatusId == 1 || installment.SaleStatusId == 16)
                        {
                            installment.SaleStatusId = 2;
                        }

                        #endregion

                        listSaleInstallmentUpdate.Add(installment);
                    }

                    #endregion

                    listSaleUpdate.Add(sale);
                }
                else
                {
                    if (affiliationAcquirer.GenerateSale && !listSalInsert.Any(a => a.AcquirerTransactionKey == item.Model.NsuHostTransacao))
                    {
                        var acquierSale = listSaleInsert.FirstOrDefault(t => t.AcquirerTransactionKey == item.Model.NsuHostTransacao);
                        var saleGateway = salesgateway.FirstOrDefault(s => s.AcquirerNsu == item.Model.NsuHostTransacao && (s.Date.Value.Year == item.Model.DataTransacao.Date.Year && s.Date.Value.Month == item.Model.DataTransacao.Date.Month && s.Date.Value.Day == item.Model.DataTransacao.Date.Day));

                        var saleModel = new SaleModel()
                        {
                            SaleAcquirerId = acquierSale.SaleAcquirerId,
                            InstallmentQtd = item.Model.NumeroTotalParcelas,
                            AcquirerAmount = item.Model.ValorLiquidoVenda,
                            InstallmentAcquirerAmount = item.Model.NumeroTotalParcelas == 1 ? item.Model.ValorLiquidoVenda : item.Model.ValorLiquidoParcela,
                            AcquirerAntecipatedAmount = 0,
                            AcquirerCodeId = null,
                            AcquirerConfirmed = false,
                            AcquirerPayDate = null,
                            AcquirerTransactionKey = item.Model.NsuHostTransacao,
                            Amount = item.Model.ValorBrutoVenda,
                            AcquirersId = 1013,
                            AuthorizationCode = item.Model.CodigoAutorizacao,
                            AuthorizedAmount = item.Model.ValorBrutoVenda,
                            AuthorizedDate = item.Model.DataTransacao + item.Model.HorarioTransacao,
                            BrandId = item.Model.CodigoBandeira.BrandId,
                            CaptureMode = item.Model.MeioCaptura,
                            CapturedAmount = item.Model.ValorBrutoVenda,
                            CardExpirationDate = "",
                            GatewayStatusId = saleGateway?.GatewayStatusId,
                            CardNumber = item.Model.NumeroCartao,
                            TransactionDate = item.Model.DataTransacao,
                            CashbackAmount = 0,
                            FinishedAt = item.Model.DataTransacao,
                            FirstDigits = "",
                            HolderName = "",
                            International = false,
                            IsFraud = false,
                            LastDigits = "",
                            Mid = item.Model.IdentificacaoLoja,
                            PaymentGatewayId = saleGateway?.PaymentGatewayId,
                            RefundDate = null,
                            SaleOrigemId = null,
                            SaleTypeId = item.Model.TipoProduto.SaleTypeId,
                            StartedAt = item.Model.DataTransacao,
                            StatusReason = saleGateway == null ? "-" : saleGateway.ResponseCode,
                            TerminalNsu = item.Model.NsuHostTransacao,
                            Tid = "",
                            Terminal = new TerminalLogical()
                            {
                                LogicalNumber = item.Model.NumeroTerminal,
                                SeriaNumber = item.Model.NumeroTerminal,
                                TerminalType = ""
                            },
                            Acquirer = new AcquirerModel()
                            {
                                AcquirerName = ""

                            }
                        };
                        saleModel.InstallmentPrevision = new List<InstallmentPrevision>();
                        foreach (var installmentPrevision in parcels)
                        {
                            saleModel.InstallmentPrevision.Add(new InstallmentPrevision()
                            {
                                InstallmentNumber = installmentPrevision.Model.NumeroParcela,
                                PrevisionDate = installmentPrevision.Model.DataLancamento
                            });
                        }

                        var saleGenerated = saleService.CreateSale(saleModel, 2, companyDb, false, true);

                        if (saleGenerated != null)
                        {
                            listSalInsert.Add(saleGenerated);
                        }
                    }
                }
            }
            #endregion

            sales = companyDb.Sale.Where(s => salesNsu.Contains(s.AcquirerTransactionKey)).ToList();
            //salesgateway = companyDb.PaymentGatewayTransaction.Where(s => salesNsu.Contains(s.AcquirerNsu)).ToList();
            salesAcquirer = companyDb.SaleAcquirer.Where(s => salesNsu.Contains(s.AcquirerTransactionKey)).ToList();
            saleIds = sales.Select(s => s.SaleId).ToList();
            salesInstallments = companyDb.SaleInstallment.Where(s => saleIds.Contains(s.SaleId)).ToList();

            #region Pagamentos crédito

            Console.WriteLine("PAGAMENTOS CRÉDITO - " + dataBase.Name);

            foreach (var item in Cvs.Where(c => (c.Model.TipoLancamento == "1" || c.Model.TipoLancamento == "2") && c.Model.TipoProduto.SaleTypeId == 2).ToList())
            {
                Console.WriteLine(item.Model.NsuHostTransacao);

                var sale = sales.FirstOrDefault(s => s.AcquirerTransactionKey == item.Model.NsuHostTransacao && (s.TransactionDate.Value.Year == item.Model.DataTransacao.Date.Year && s.TransactionDate.Value.Month == item.Model.DataTransacao.Date.Month && s.TransactionDate.Value.Day == item.Model.DataTransacao.Date.Day));
                if (sale != null)
                {
                    var installments = salesInstallments.FirstOrDefault(i =>
                        i.SaleId == sale.SaleId && i.InstalmentNumber == item.Model.NumeroParcela);

                    var saleacquirer = salesAcquirer.FirstOrDefault(s =>
                        s.AcquirerTransactionKey == item.Model.NsuHostTransacao &&
                        (s.TransactionDate.Year == item.Model.DataTransacao.Date.Year &&
                         s.TransactionDate.Month == item.Model.DataTransacao.Date.Month &&
                         s.TransactionDate.Day == item.Model.DataTransacao.Date.Day));

                    if (saleacquirer != null)
                    {
                        saleacquirer.AntecipationFee += item.Model.ValorLiquidoAntecipado;

                        listSaleAcquirerUpdate.Add(saleacquirer);
                    }

                    if (installments != null)
                    {
                        installments.AcquirerPaymentDate = item.Model.DataLancamento;
                        installments.AcquirerAntecipatedAmount = item.Model.ValorLiquidoAntecipado;

                        listSaleInstallmenPaymenttUpdate.Add(installments);
                    }

                   
                }

            }
            #endregion

            #region Pagamentos débito

            Console.WriteLine("PAGAMENTOS DÉBITO - " + dataBase.Name);

            foreach (var item in Cvs.Where(c => c.Model.TipoLancamento == "1" && c.Model.TipoProduto.SaleTypeId == 1).ToList())
            {
                Console.WriteLine(item.Model.NsuHostTransacao);

                var sale = sales.FirstOrDefault(s => s.AcquirerTransactionKey == item.Model.NsuHostTransacao && (s.TransactionDate.Value.Year == item.Model.DataTransacao.Date.Year && s.TransactionDate.Value.Month == item.Model.DataTransacao.Date.Month && s.TransactionDate.Value.Day == item.Model.DataTransacao.Date.Day));
                if (sale != null)
                {
                    var installments = salesInstallments.FirstOrDefault(i => i.SaleId == sale.SaleId && i.InstalmentNumber == item.Model.NumeroParcela);

                    var saleacquirer = salesAcquirer.FirstOrDefault(s => s.AcquirerTransactionKey == item.Model.NsuHostTransacao && (s.TransactionDate.Year == item.Model.DataTransacao.Date.Year && s.TransactionDate.Month == item.Model.DataTransacao.Date.Month && s.TransactionDate.Day == item.Model.DataTransacao.Date.Day));
                    if (saleacquirer != null)
                    {
                        saleacquirer.AntecipationFee += item.Model.ValorLiquidoAntecipado;

                        listSaleAcquirerUpdate.Add(saleacquirer);
                    }

                    installments.AcquirerPaymentDate = item.Model.DataLancamento;
                    installments.AcquirerAntecipatedAmount = item.Model.ValorLiquidoAntecipado;

                    listSaleInstallmenPaymenttUpdate.Add(installments);
                }
            }
            #endregion

            var listSaleCancelationUpdate = new List<SplitData.Sale>();
            var listSaleCancelationInstallmentUpdate = new List<SplitData.SaleInstallment>();

            #region Cancelamentos

            Console.WriteLine("CANCELAMENTOS - " + dataBase.Name);


            var teste333 = Cancelations.Where(t => t.Model.NsuHostTransacaoOriginal == "24041320000158" || t.Model.NsuHostTransacao == "24041320000158").ToList();

            foreach (var item in Cancelations)
            {
                if (item.Model.NsuHostTransacao == "500056987530" || item.Model.NsuHostTransacaoOriginal == "500056987530")
                {
                    var teste = "";
                }
                else
                {
                    // continue;
                }

                Console.WriteLine(item.Model.NsuHostTransacaoOriginal);

                var sale = salesAjustmentsCancelation.FirstOrDefault(s => s.AcquirerTransactionKey == item.Model.NsuHostTransacaoOriginal && (s.TransactionDate.Value.Year == item.Model.DataTransacaoOriginal.Date.Year && s.TransactionDate.Value.Month == item.Model.DataTransacaoOriginal.Date.Month && s.TransactionDate.Value.Day == item.Model.DataTransacaoOriginal.Date.Day));
                if (sale != null)
                {
                    var installments = salesInstallmentsCancelation.Where(i => i.SaleId == sale.SaleId).ToList();

                    if (sale.SaleStatusId == 1 || sale.SaleStatusId == 16 || sale.SaleStatusId == 2)
                    {
                        sale.SaleStatusId = 4;

                        listSaleCancelationUpdate.Add(sale);
                    }

                    foreach (var installment in installments)
                    {
                        if (installment.SaleStatusId == 2 || installment.SaleStatusId == 16 || installment.SaleStatusId == 1)
                        {
                            installment.SaleStatusId = 4;

                            listSaleCancelationInstallmentUpdate.Add(installment);
                        } 
                    }
                }

            }
            #endregion


            #region Ajustes

            Console.WriteLine("AJUSTES - " + dataBase.Name);

            foreach (var item in Ajustments.Where(a => a.Model.TipoAjuste == "2"))
            {
                Console.WriteLine(item.Model.NsuHostTransacaoOriginal);

                var sale = salesAjustmentsCancelation.FirstOrDefault(s => s.AcquirerTransactionKey == item.Model.NsuHostTransacaoOriginal && (s.TransactionDate.Value.Year == item.Model.DataTransacaoAj.Date.Year && s.TransactionDate.Value.Month == item.Model.DataTransacaoAj.Date.Month && s.TransactionDate.Value.Day == item.Model.DataTransacaoAj.Date.Day));
                if (sale != null)
                {
                    var installments = salesInstallmentsCancelation.Where(i => i.SaleId == sale.SaleId).ToList();

                    if (sale.SaleStatusId == 1 || sale.SaleStatusId == 16 || sale.SaleStatusId == 2)
                    {
                        sale.SaleStatusId = 4;
                    }

                    foreach (var installment in installments)
                    {
                        if (installment.SaleStatusId == 2 || installment.SaleStatusId == 16 ||
                            installment.SaleStatusId == 1)
                        {
                            installment.SaleStatusId = 4;
                        }

                        listSaleCancelationInstallmentUpdate.Add(installment);
                    }

                    listSaleCancelationUpdate.Add(sale);
                }
                else
                {
                    var teste = "";
                }
            }
            #endregion

            companyDb.BulkInsert(listSalInsert, o =>
            {
                o.IncludeGraph = true;
                o.UnsafeMode = true;
            });

            companyDb.BulkUpdate(listSaleUpdate, o => o.AllowDuplicateKeys = true);
            companyDb.BulkUpdate(listSaleInstallmentUpdate, o => o.AllowDuplicateKeys = true);
            companyDb.BulkUpdate(listSaleInstallmenPaymenttUpdate, o => o.AllowDuplicateKeys = true);
            companyDb.BulkUpdate(listSaleAcquirerUpdate, o => o.AllowDuplicateKeys = true);

            companyDb.BulkUpdate(listSaleCancelationInstallmentUpdate, o => o.AllowDuplicateKeys = true);
            companyDb.BulkUpdate(listSaleCancelationUpdate, o => o.AllowDuplicateKeys = true);


        }
    }


}

