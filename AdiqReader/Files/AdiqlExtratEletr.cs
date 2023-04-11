using System;
using System.Collections.Generic;
using System.Linq;
using AdiqReader.Lines;
using BaseReader.Context;
using BaseReader.Edi;
using SplitCommon.Models;
using System.Data.Entity;
using System.Security.Cryptography.X509Certificates;
using SplitData;
using RestSharp;
using BaseReader.Ultility;
using BaseReader.Data.Models;
using System.Security.Cryptography;

namespace AdiqReader.Files
{
    [FileType("003.1", "ADIQ SOLUCOES PAGAMENTOS S.A", 1012, "EXTRATO ELETR BANCO BONSUCESSO")]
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
            //var connectionString = $"metadata=res://*/Model.csdl|res://*/Model.ssdl|res://*/Model.msl;provider=System.Data.SqlClient;provider connection string=\"data source=bcpag-br-so.database.windows.net;initial catalog={dataBase.DefaultDatabase};user id=bcpag;password=#KFnOLTU3dZw;MultipleActiveResultSets=True;App=AdiqService\"";
         //   var connectionString = $"metadata=res://*/Model.csdl|res://*/Model.ssdl|res://*/Model.msl;provider=System.Data.SqlClient;provider connection string=\"data source=bcpag-dev-br.database.windows.net;initial catalog={dataBase.DefaultDatabase};user id=bcpag;password=dev@brasilcash!@#123;MultipleActiveResultSets=True;App=AdiqService\"";
            ////var connectionString = $"metadata=res://*/Model.csdl|res://*/Model.ssdl|res://*/Model.msl;provider=System.Data.SqlClient;provider connection string=\"data source=bcpag-dev-br.database.windows.net;initial catalog=backoffice_140922_00;user id=bcpag;password=dev@brasilcash!@#123;MultipleActiveResultSets=True;App=AdiqService\"";
            var companyDb = new SplitData.SplitDataEntities();
            companyDb.Database.CommandTimeout = 0;

            var aaa = companyDb.Bank.AsNoTracking().FirstOrDefault();
            Console.WriteLine("CONCILIANDO - " + dataBase.Name);
            //Cvs = Cvs.Where(s => s.Model.NsuHostTransacao == "000761085315" || s.Model.NsuHostTransacao == "000755755190" )ToList();

            ///var tipoLiquidacao = Cvs.GroupBy(g => new { g.Model.TipoLancamento }).Select(s => new { s.Key.TipoLancamento, total = s.Count() }).ToList();
       
            var salesNsu = Cvs.Select(s => s.Model.NsuHostTransacao).ToList();
            var salesNsuCodigooPedido = Cvs.Select(s => s.Model.CodigoPedido).ToList();


            var sales = new List<SplitData.Sale>();
            var salesgateway = new List<SplitData.PaymentGatewayTransaction>();
            var salesAcquirer = new List<SplitData.SaleAcquirer>();
            var salesInstallments = new List<SplitData.SaleInstallment>();

            var start = 0;
            var Skip = 10000;
            var totalNsu = salesNsu.Count;

            while (start < totalNsu)
            {

                Console.WriteLine("Carregando listas");
                var nsus = salesNsu.Skip(start).Take(Skip);
                var codPedido = salesNsuCodigooPedido.Skip(start).Take(Skip);
                salesInstallments.AddRange(companyDb.SaleInstallment
                    .AsNoTracking()
                        .Include(x => x.Sale)
                        .Include(x => x.SaleStatusHistorical)
                .Where(x => nsus.Contains(x.Sale.AcquirerTransactionKey) || codPedido.Contains(x.Sale.AcquirerTransactionKey)).ToList());
                salesgateway.AddRange(companyDb.PaymentGatewayTransaction.AsNoTracking().Where(s => nsus.Contains(s.AcquirerNsu) || codPedido.Contains(s.AcquirerNsu)).ToList());
                salesAcquirer.AddRange(companyDb.SaleAcquirer.AsNoTracking().Where(s => nsus.Contains(s.AcquirerTransactionKey) || codPedido.Contains(s.AcquirerTransactionKey)).ToList());

                start += Skip;
            }

            sales = salesInstallments.Select(x => x.Sale).Distinct().ToList();
            
            var salesNsuCancaltion = Cancelations.Select(s => s.Model.NsuHostTransacao).ToList();
            var salesNsuAjustment = Ajustments.Select(s => s.Model.NsuHostTransacaoOriginal).ToList();
            var salesAjustmentsCancelation = companyDb.Sale.Include(x => x.SaleInstallment).Where(s => salesNsuCancaltion.Contains(s.AcquirerTransactionKey) || salesNsuAjustment.Contains(s.AcquirerTransactionKey)).ToList();

            var salesInstallmentsCancelation = salesAjustmentsCancelation.SelectMany(x => x.SaleInstallment).ToList();

            var listSaleAcquirerInsert = new List<SplitData.SaleAcquirer>();

            var listSaleUpdate = new List<SplitData.Sale>();
            var listSaleInsert = new List<SplitData.Sale>();
            var listSaleInstallmentUpdate = new List<SplitData.SaleInstallment>();
            var listSaleStatus = new List<SplitData.SaleStatusHistorical>();

            var saleService = new SplitCommon.Services.SaleService();

            #region Acquirer sale débito
            Console.WriteLine("VENDA ADQUIRENTE DE DÉBITO - " + dataBase.Name);

            foreach (var item in Cvs.Where(c => c.Model.TipoLancamento == "1" && c.Model.TipoProduto.SaleTypeId == 1 && c.Model.NumeroParcela == 1).ToList())
            {
                if (!salesAcquirer.Any(a => a.AcquirerTransactionKey == item.Model.NsuHostTransacao || a.AcquirerTransactionKey == item.Model.CodigoPedido))
                {
                    Console.WriteLine($"Vendas débito adquirente: {item.Model.NsuHostTransacao}");
                    var nsu = item.Model.NsuHostTransacao;

                    var saleByNsuHost = sales.FirstOrDefault(s => s.AcquirerTransactionKey == item.Model.NsuHostTransacao
              && s.AuthorizationCode.TrimEnd('0') == item.Model.CodigoAutorizacao.TrimEnd('0')
              && (s.TransactionDate.Value.Year == item.Model.DataTransacao.Date.Year && s.TransactionDate.Value.Month == item.Model.DataTransacao.Date.Month && s.TransactionDate.Value.Day == item.Model.DataTransacao.Date.Day));

                    var saleByCodPedido = sales.FirstOrDefault(s => s.AcquirerTransactionKey == item.Model.CodigoPedido
                        && s.AuthorizationCode.TrimEnd('0') == item.Model.CodigoAutorizacao.TrimEnd('0')
                        && (s.TransactionDate.Value.Year == item.Model.DataTransacao.Date.Year && s.TransactionDate.Value.Month == item.Model.DataTransacao.Date.Month && s.TransactionDate.Value.Day == item.Model.DataTransacao.Date.Day));

                    var sale = new SplitData.Sale();
                    sale = null;
                    if (item.Model.MeioCaptura == "5")
                    {
                        if (saleByNsuHost != null && saleByCodPedido != null)
                        {
                            if (item.Model.NsuHostTransacao == item.Model.CodigoPedido)
                                sale = saleByNsuHost;
                        }
                        else
                        if (saleByNsuHost != null && saleByCodPedido == null)
                            sale = saleByNsuHost;
                        else
                            if (saleByNsuHost == null && saleByCodPedido != null)
                            sale = saleByCodPedido;

                        if (item.Model.NsuHostTransacao.TrimStart('0').Length < item.Model.CodigoPedido.TrimStart('0').Length)
                            nsu = item.Model.CodigoPedido;
                    }
                    else
                    {
                        sale = sales.FirstOrDefault(s => s.AcquirerTransactionKey == item.Model.NsuHostTransacao
              && s.AuthorizationCode.TrimEnd('0') == item.Model.CodigoAutorizacao.TrimEnd('0')
              && (s.TransactionDate.Value.Year == item.Model.DataTransacao.Date.Year && s.TransactionDate.Value.Month == item.Model.DataTransacao.Date.Month && s.TransactionDate.Value.Day == item.Model.DataTransacao.Date.Day));

                    }

                    var acquirerSale = new SplitData.SaleAcquirer()
                    {
                        InstallmentQtd = item.Model.NumeroTotalParcelas,
                        AcquirerTransactionKey = nsu,
                        AcquirersId = 1012,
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

                    if (sale != null)
                        acquirerSale.GenerateSale = true;

                    listSaleAcquirerInsert.Add(acquirerSale);
                }
            }

            #endregion

            #region Acquirer sale crédito
            Console.WriteLine("VENDA ADQUIRENTE DE CRÉDITO - " + dataBase.Name);

            foreach (var item in Cvs.Where(c => c.Model.TipoLancamento == "0" && c.Model.TipoProduto.SaleTypeId == 2 && c.Model.NumeroParcela == 1).ToList())
            {

                if (!salesAcquirer.Any(a => a.AcquirerTransactionKey == item.Model.NsuHostTransacao || a.AcquirerTransactionKey == item.Model.CodigoPedido))
                {

                    Console.WriteLine($"Vendas crédito adquirente: {item.Model.NsuHostTransacao}");
                    var nsu = item.Model.NsuHostTransacao;
                    var sale = new SplitData.Sale();
                    sale = null;

                    if (item.Model.MeioCaptura == "5")
                    {
                        var saleByNsuHost = sales.FirstOrDefault(s => s.AcquirerTransactionKey == item.Model.NsuHostTransacao
            && s.AuthorizationCode.TrimEnd('0') == item.Model.CodigoAutorizacao.TrimEnd('0')
            && (s.TransactionDate.Value.Year == item.Model.DataTransacao.Date.Year && s.TransactionDate.Value.Month == item.Model.DataTransacao.Date.Month && s.TransactionDate.Value.Day == item.Model.DataTransacao.Date.Day));

                        var saleByCodPedido = sales.FirstOrDefault(s => s.AcquirerTransactionKey == item.Model.CodigoPedido
                            && s.AuthorizationCode.TrimEnd('0') == item.Model.CodigoAutorizacao.TrimEnd('0')
                            && (s.TransactionDate.Value.Year == item.Model.DataTransacao.Date.Year && s.TransactionDate.Value.Month == item.Model.DataTransacao.Date.Month && s.TransactionDate.Value.Day == item.Model.DataTransacao.Date.Day));


                        if (saleByNsuHost != null && saleByCodPedido != null)
                        {
                            if (item.Model.NsuHostTransacao == item.Model.CodigoPedido)
                                sale = saleByNsuHost;
                        }
                        else
                            if (saleByNsuHost != null && saleByCodPedido == null)
                            sale = saleByNsuHost;
                        else
                                if (saleByNsuHost == null && saleByCodPedido != null)
                            sale = saleByCodPedido;

                        if (item.Model.NsuHostTransacao.TrimStart('0').Length < item.Model.CodigoPedido.TrimStart('0').Length)
                            nsu = item.Model.CodigoPedido;
                    }
                    else
                    {
                        sale = sales.FirstOrDefault(s => s.AcquirerTransactionKey == item.Model.NsuHostTransacao
                && s.AuthorizationCode.TrimEnd('0') == item.Model.CodigoAutorizacao.TrimEnd('0')
                && (s.TransactionDate.Value.Year == item.Model.DataTransacao.Date.Year && s.TransactionDate.Value.Month == item.Model.DataTransacao.Date.Month && s.TransactionDate.Value.Day == item.Model.DataTransacao.Date.Day));
                    }

                    var acquirerSale = new SplitData.SaleAcquirer()
                    {
                        InstallmentQtd = item.Model.NumeroTotalParcelas,
                        AcquirerTransactionKey = item.Model.NsuHostTransacao,
                        AcquirersId = 1012,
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


                    if (sale != null)
                        acquirerSale.GenerateSale = true;

                    listSaleAcquirerInsert.Add(acquirerSale);
                }
            }

            #endregion

                Console.WriteLine("Salvando adquirente");
            if (listSaleInsert.Any())
                companyDb.BulkInsert(listSaleInsert);

            listSaleAcquirerInsert.AddRange(salesAcquirer);

            #region Autorização de débito


            Console.WriteLine("AUTORIZAÇÃO DE DÉBITO - " + dataBase.Name);

            foreach (var item in Cvs.Where(c => c.Model.TipoLancamento == "1" && c.Model.TipoProduto.SaleTypeId == 1 && c.Model.NumeroParcela == 1).ToList())
            {
                if (item.Model.NsuHostTransacao == "000043689186")
                {
                    var teste = "";
                }
                else
                {
                    // continue;
                }

                Console.WriteLine($"Venda débito: {item.Model.NsuHostTransacao}");

                var parcels = Cvs.Where(p => p.Model.NsuHostTransacao == item.Model.NsuHostTransacao).ToList();



                var sale = new SplitData.Sale();
                sale = null;
                if (item.Model.MeioCaptura == "5")
                {
                    var saleByNsuHost = sales.FirstOrDefault(s => s.AcquirerTransactionKey == item.Model.NsuHostTransacao
             && s.AuthorizationCode.TrimEnd('0') == item.Model.CodigoAutorizacao.TrimEnd('0')
             && (s.TransactionDate.Value.Year == item.Model.DataTransacao.Date.Year && s.TransactionDate.Value.Month == item.Model.DataTransacao.Date.Month && s.TransactionDate.Value.Day == item.Model.DataTransacao.Date.Day));


                    var saleByCodPedido = sales.FirstOrDefault(s => s.AcquirerTransactionKey == item.Model.CodigoPedido
                        && s.AuthorizationCode.TrimEnd('0') == item.Model.CodigoAutorizacao.TrimEnd('0')
                        && (s.TransactionDate.Value.Year == item.Model.DataTransacao.Date.Year && s.TransactionDate.Value.Month == item.Model.DataTransacao.Date.Month && s.TransactionDate.Value.Day == item.Model.DataTransacao.Date.Day));

                    if (saleByNsuHost != null && saleByCodPedido != null)
                    {
                        if (item.Model.NsuHostTransacao == item.Model.CodigoPedido)
                            sale = saleByNsuHost;
                        else
                        {
                            new SendEmail().Send(item.Model.NsuHostTransacao, item.Model.CodigoPedido);
                            continue;
                        }
                    }
                    else
                    if (saleByNsuHost != null && saleByCodPedido == null)
                        sale = saleByNsuHost;
                    if (saleByNsuHost == null && saleByCodPedido != null)
                        sale = saleByCodPedido;
                }
                else
                {
                    sale = sales.FirstOrDefault(s => s.AcquirerTransactionKey == item.Model.NsuHostTransacao
                && s.AuthorizationCode.TrimEnd('0') == item.Model.CodigoAutorizacao.TrimEnd('0')
                && (s.TransactionDate.Value.Year == item.Model.DataTransacao.Date.Year && s.TransactionDate.Value.Month == item.Model.DataTransacao.Date.Month && s.TransactionDate.Value.Day == item.Model.DataTransacao.Date.Day));


                }



                if (sale != null)
                {
                    var installments = salesInstallments.Where(i => i.SaleId == sale.SaleId).ToList();

                    sale.AcquirerAmount = item.Model.ValorLiquidoVenda;
                    if (sale.BrandId == 4000)
                        sale.AcquirerAmount = 0.19m;

                    sale.CardNumber = !string.IsNullOrEmpty(item.Model.NumeroCartao) ? item.Model.NumeroCartao.Replace("X", "*") : "";

                    #region Spread

                    sale.Spread = Convert.ToDecimal(sale.AcquirerAmount - sale.NetAmount);

                    #endregion

                    #region Autorização

                    if (sale.SaleStatusId == 1 || sale.SaleStatusId == 20)
                    {
                        sale.SaleStatusId = 2;
                    }

                    #endregion

                    #region Acquirersale

                    var acquierSale = listSaleInsert.FirstOrDefault(t => t.AcquirerTransactionKey == item.Model.NsuHostTransacao);
                    if (acquierSale != null)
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

                        if (installment.SaleStatusId == 1 || installment.SaleStatusId == 20 || installment.SaleStatusId == 2)
                        {
                            installment.SaleStatusId = 2;

                            if (installment.PrevisionPaymentDate < installment.AcquirerPrevisionDate)
                                installment.PrevisionPaymentDate = installment.AcquirerPrevisionDate;

                            if (!installment.SaleStatusHistorical.Any(x => x.SaleStatusId == installment.SaleStatusId) 
                                && !listSaleStatus.Any(x => x.InstallmentId == installment.InstallmentId && x.SaleStatusId == installment.SaleStatusId))
                            {
                                var historial = new SplitData.SaleStatusHistorical
                                {
                                    InstallmentId = installment.InstallmentId,
                                    SaleId = installment.SaleId,
                                    SaleStatusId = installment.SaleStatusId.Value,
                                    UpdateTime = DateTime.Now.ToBrazilDateTime(),
                                    Description = $"Alterado por AdiqService, arquivo {item.NameFile}"
                                };
                                listSaleStatus.Add(historial);
                            }

                        }

                        #endregion

                        listSaleInstallmentUpdate.Add(installment);
                    }

                    #endregion

                    listSaleUpdate.Add(sale);
                }
                else
                {
                    var nsu = item.Model.NsuHostTransacao;
                    if (item.Model.MeioCaptura == "5")
                    {
                        if (item.Model.NsuHostTransacao.TrimStart('0').Length < item.Model.CodigoPedido.TrimStart('0').Length)
                            nsu = item.Model.CodigoPedido;
                    }

                    if (affiliationAcquirer.GenerateSale && !listSaleInsert.Any(a => a.AcquirerTransactionKey == nsu))
                    {


                        var acquierSale = listSaleInsert.FirstOrDefault(t => t.AcquirerTransactionKey == nsu);
                        var saleGateway = salesgateway.FirstOrDefault(s => s.AcquirerNsu == nsu && (s.Date.Value.Year == item.Model.DataTransacao.Date.Year && s.Date.Value.Month == item.Model.DataTransacao.Date.Month && s.Date.Value.Day == item.Model.DataTransacao.Date.Day));

                        var saleModel = new SaleModel()
                        {
                            SaleAcquirerId = acquierSale?.SaleAcquirerId,
                            InstallmentQtd = item.Model.NumeroTotalParcelas,
                            AcquirerAmount = item.Model.ValorLiquidoVenda,
                            InstallmentAcquirerAmount = item.Model.NumeroTotalParcelas == 1 ? item.Model.ValorLiquidoVenda : item.Model.ValorLiquidoParcela,
                            AcquirerAntecipatedAmount = 0,
                            AcquirerCodeId = null,
                            AcquirerConfirmed = false,
                            AcquirerPayDate = null,
                            AcquirerTransactionKey = nsu,
                            Amount = item.Model.ValorBrutoVenda,
                            AcquirersId = 1012,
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
                            TerminalNsu = nsu,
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
                        if (saleModel.BrandId == 4000)
                            saleModel.AcquirerAmount = 0.19m;

                        saleModel.InstallmentPrevision = new List<InstallmentPrevision>();
                        foreach (var installmentPrevision in parcels)
                        {
                            saleModel.InstallmentPrevision.Add(new InstallmentPrevision()
                            {
                                InstallmentNumber = installmentPrevision.Model.NumeroParcela,
                                PrevisionDate = installmentPrevision.Model.DataLancamento
                            });
                        }

                        var saleGenerated = saleService.CreateSale(saleModel, 2, companyDb, false, true,"ADIQ");

                        if (saleGenerated != null)
                        {
                            listSaleInsert.Add(saleGenerated);
                        }
                    }
                }
            }

            #endregion

            #region Autorização de crédito

            Console.WriteLine("AUTORIZAÇÃO DE CRÉDITO - " + dataBase.Name);

            foreach (var item in Cvs.Where(c => (c.Model.TipoLancamento == "0" || c.Model.TipoLancamento == "1") && c.Model.TipoProduto.SaleTypeId == 2 && c.Model.NumeroParcela == 1).ToList())
            {
                if (item.Model.NsuHostTransacao == "0001032136239" || item.Model.CodigoPedido == "0001032136239"
                    || item.Model.NsuHostTransacao == "0001032136239" || item.Model.CodigoPedido == "0001032136239")
                {
                    var teste = "";
                }
                else
                {
                    //    continue;
                }

                Console.WriteLine($"Venda crédito: {item.Model.NsuHostTransacao}");

                var parcels = Cvs.Where(p => p.Model.NsuHostTransacao == item.Model.NsuHostTransacao).ToList();

                var saleByNsuHost = sales.FirstOrDefault(s => s.AcquirerTransactionKey == item.Model.NsuHostTransacao
                && s.AuthorizationCode.TrimEnd('0') == item.Model.CodigoAutorizacao.TrimEnd('0')
                && (s.TransactionDate.Value.Year == item.Model.DataTransacao.Date.Year && s.TransactionDate.Value.Month == item.Model.DataTransacao.Date.Month && s.TransactionDate.Value.Day == item.Model.DataTransacao.Date.Day));


                var saleByCodPedido = sales.FirstOrDefault(s => s.AcquirerTransactionKey == item.Model.CodigoPedido
                    && s.AuthorizationCode.TrimEnd('0') == item.Model.CodigoAutorizacao.TrimEnd('0')
                    && (s.TransactionDate.Value.Year == item.Model.DataTransacao.Date.Year && s.TransactionDate.Value.Month == item.Model.DataTransacao.Date.Month && s.TransactionDate.Value.Day == item.Model.DataTransacao.Date.Day));

                var sale = new SplitData.Sale();
                sale = null;
                if (item.Model.MeioCaptura == "5")
                {
                    if (saleByNsuHost != null && saleByCodPedido != null)
                    {
                        if (item.Model.NsuHostTransacao == item.Model.CodigoPedido)
                            sale = saleByNsuHost;
                        else
                        {
                            new SendEmail().Send(item.Model.NsuHostTransacao, item.Model.CodigoPedido);
                            continue;

                        }
                    }
                    else
                    if (saleByNsuHost != null && saleByCodPedido == null)
                        sale = saleByNsuHost;
                    else
                        if (saleByNsuHost == null && saleByCodPedido != null)
                        sale = saleByCodPedido;
                }
                else
                {
                    sale = sales.FirstOrDefault(s => s.AcquirerTransactionKey == item.Model.NsuHostTransacao
                 && s.AuthorizationCode.TrimEnd('0') == item.Model.CodigoAutorizacao.TrimEnd('0')
                 && (s.TransactionDate.Value.Year == item.Model.DataTransacao.Date.Year && s.TransactionDate.Value.Month == item.Model.DataTransacao.Date.Month && s.TransactionDate.Value.Day == item.Model.DataTransacao.Date.Day));

                }


                if (sale != null)
                {
                    var installments = salesInstallments.Where(i => i.SaleId == sale.SaleId).ToList();

                    sale.AcquirerAmount = item.Model.ValorLiquidoVenda;
                    sale.CardNumber = !string.IsNullOrEmpty(item.Model.NumeroCartao) ? item.Model.NumeroCartao.ToUpper().Replace("X", "*") : "";

                    #region Spread

                    sale.Spread = Convert.ToDecimal(sale.AcquirerAmount - sale.NetAmount);

                    #endregion

                    #region Autorização

                    if (sale.SaleStatusId == 1 || sale.SaleStatusId == 20)
                    {
                        sale.SaleStatusId = 2;
                    }

                    #endregion

                    #region Acquirersale

                    var acquierSale =
                        listSaleInsert.FirstOrDefault(t => t.AcquirerTransactionKey == item.Model.NsuHostTransacao);
                    if (acquierSale != null)
                        sale.SaleAcquirerId = acquierSale.SaleAcquirerId;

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

                        if (installment.SaleStatusId == 1 || installment.SaleStatusId == 20)
                        {
                            installment.SaleStatusId = 2;

                            if (!installment.SaleStatusHistorical.Any(x => x.SaleStatusId == installment.SaleStatusId) && !listSaleStatus.Any(x => x.InstallmentId == installment.InstallmentId && x.SaleStatusId == installment.SaleStatusId))
                            {
                                var historial = new SplitData.SaleStatusHistorical
                                {
                                    InstallmentId = installment.InstallmentId,
                                    SaleId = installment.SaleId,
                                    SaleStatusId = installment.SaleStatusId.Value,
                                    UpdateTime = DateTime.Now.ToBrazilDateTime(),
                                    Description = $"Alterado por AdiqService, arquivo {item.NameFile}"
                                };
                                listSaleStatus.Add(historial);
                            }
                        }
                        if (adiqIntallment.Model.TipoLancamento == "1" && adiqIntallment.Model.NumeroTotalParcelas == 1)
                        {
                            if (installment.PrevisionPaymentDate.Value.Date > adiqIntallment.Model.DataLancamento)
                            {
                                var totalDays = (adiqIntallment.Model.DataLancamento - adiqIntallment.Model.DataTransacao).TotalDays;
                                if (totalDays >= 2 && totalDays < 6)
                                    installment.PrevisionPaymentDate = adiqIntallment.Model.DataLancamento.ToBrazilDateTime();
                            }
                        }


                        #endregion

                        listSaleInstallmentUpdate.Add(installment);
                    }

                    #endregion

                    listSaleUpdate.Add(sale);
                }
                else
                {
                    var nsu = item.Model.NsuHostTransacao;
                    if (item.Model.MeioCaptura == "5")
                    {
                        if (item.Model.NsuHostTransacao.TrimStart('0').Length < item.Model.CodigoPedido.TrimStart('0').Length)
                            nsu = item.Model.CodigoPedido;
                    }

                    if (affiliationAcquirer.GenerateSale && !listSaleInsert.Any(a => a.AcquirerTransactionKey == nsu))
                    {
                        var acquierSale = listSaleInsert.FirstOrDefault(t => t.AcquirerTransactionKey == nsu);
                        var saleGateway = salesgateway.FirstOrDefault(s => s.AcquirerNsu == nsu && (s.Date.Value.Year == item.Model.DataTransacao.Date.Year && s.Date.Value.Month == item.Model.DataTransacao.Date.Month && s.Date.Value.Day == item.Model.DataTransacao.Date.Day));

                        var saleModel = new SaleModel()
                        {
                            SaleAcquirerId = acquierSale?.SaleAcquirerId,
                            InstallmentQtd = item.Model.NumeroTotalParcelas,
                            AcquirerAmount = item.Model.ValorLiquidoVenda,
                            InstallmentAcquirerAmount = item.Model.NumeroTotalParcelas == 1 ? item.Model.ValorLiquidoVenda : item.Model.ValorLiquidoParcela,
                            AcquirerAntecipatedAmount = 0,
                            AcquirerCodeId = null,
                            AcquirerConfirmed = false,
                            AcquirerPayDate = null,
                            AcquirerTransactionKey = nsu,
                            Amount = item.Model.ValorBrutoVenda,
                            AcquirersId = 1012,
                            AuthorizationCode= item.Model.CodigoAutorizacao,
                            AuthorizedAmount = item.Model.ValorBrutoVenda,
                            AuthorizedDate = item.Model.DataTransacao + item.Model.HorarioTransacao,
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
                            TerminalNsu = nsu,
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

                        var saleGenerated = saleService.CreateSale(saleModel, 2, companyDb, false, true,"ADIQ");

                        if (saleGenerated != null)
                        {
                            if (parcels.Count == 1)
                            {
                                var parcel = parcels.FirstOrDefault();
                                if (parcel.Model.NumeroTotalParcelas == 1 && parcel.Model.TipoLancamento == "1")
                                {
                                    var parcelC = saleGenerated.SaleInstallment.FirstOrDefault();

                                    if (parcelC.PrevisionPaymentDate > parcel.Model.DataLancamento)
                                    {
                                        var totalDays = (parcel.Model.DataLancamento - parcel.Model.DataTransacao).TotalDays;
                                        if (totalDays >= 2 && totalDays < 6)
                                            parcelC.PrevisionPaymentDate = parcel.Model.DataLancamento.ToBrazilDateTime();
                                    }

                                }

                            }
                            listSaleInsert.Add(saleGenerated);
                        }
                    }
                }
            }
            #endregion


            Console.WriteLine("Salvando vendas");
            if (listSaleInsert.Any())
                companyDb.BulkInsert(listSaleInsert, o =>
            {
                o.IncludeGraph = true;
                o.UnsafeMode = true;
            });

            Console.WriteLine("Atualizando vendas");
            if (listSaleUpdate.Any())
                companyDb.BulkUpdate(listSaleUpdate, o => o.AllowDuplicateKeys = true);

            Console.WriteLine("Atualizando parcelas");
            if (listSaleInstallmentUpdate.Any())
                companyDb.BulkUpdate(listSaleInstallmentUpdate, o => o.AllowDuplicateKeys = true);

            Console.WriteLine($" Salvando status");
            if (listSaleStatus.Any())
                companyDb.BulkInsert(listSaleStatus, o =>
            {
                o.IncludeGraph = true;
                o.UnsafeMode = true;
            });

            companyDb = new SplitData.SplitDataEntities();

            companyDb.Database.CommandTimeout = 0;
            start = 0;
            Skip = 10000;
            totalNsu = salesNsu.Count;
            while (start < totalNsu)
            {

                Console.WriteLine("Carregando listas");
                var nsus = salesNsu.Skip(start).Take(Skip);
                var codPedido = salesNsuCodigooPedido.Skip(start).Take(Skip);
                salesInstallments.AddRange(companyDb.SaleInstallment
                    .AsNoTracking()
                        .Include(x => x.Sale)
                        .Include(x => x.SaleStatusHistorical)
                .Where(x => nsus.Contains(x.Sale.AcquirerTransactionKey) || codPedido.Contains(x.Sale.AcquirerTransactionKey)).ToList());
                salesgateway.AddRange(companyDb.PaymentGatewayTransaction.AsNoTracking().Where(s => nsus.Contains(s.AcquirerNsu) || codPedido.Contains(s.AcquirerNsu)).ToList());
                salesAcquirer.AddRange(companyDb.SaleAcquirer.AsNoTracking().Where(s => nsus.Contains(s.AcquirerTransactionKey) || codPedido.Contains(s.AcquirerTransactionKey)).ToList());

                start += Skip;
            }


            sales = salesInstallments.Select(x => x.Sale).Distinct().ToList();

            var listSaleInstallmenPaymenttUpdate = new List<SplitData.SaleInstallment>();
            var listSaleAcquirerUpdate = new List<SplitData.SaleAcquirer>();


            //sales = companyDb.Sale.Include(x => x.SaleInstallment).Where(s => salesNsu.Contains(s.AcquirerTransactionKey) || salesNsuCodigooPedido.Contains(s.AcquirerTransactionKey)).ToList();

            //salesAcquirer = companyDb.SaleAcquirer.Where(s => salesNsu.Contains(s.AcquirerTransactionKey) || salesNsuCodigooPedido.Contains(s.AcquirerTransactionKey)).ToList();

            //salesInstallments = sales.SelectMany(x => x.SaleInstallment).ToList();

            #region Pagamentos crédito

            Console.WriteLine("PAGAMENTOS CRÉDITO - " + dataBase.Name);

            foreach (var item in Cvs.Where(c => (c.Model.TipoLancamento == "1" || c.Model.TipoLancamento == "2") && c.Model.TipoProduto.SaleTypeId == 2).ToList())
            {
                Console.WriteLine($"Pagamentos créditos: {item.Model.NsuHostTransacao}");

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

                    installments.AcquirerPaymentDate = item.Model.DataLancamento;
                    installments.AcquirerAntecipatedAmount = item.Model.ValorLiquidoAntecipado;

                    listSaleInstallmenPaymenttUpdate.Add(installments);
                }

            }
            #endregion

            #region Pagamentos débito

            Console.WriteLine("PAGAMENTOS DÉBITO - " + dataBase.Name);

            foreach (var item in Cvs.Where(c => c.Model.TipoLancamento == "1" && c.Model.TipoProduto.SaleTypeId == 1).ToList())
            {
                Console.WriteLine($"PAGAMENTOS débito: {item.Model.NsuHostTransacao}");

                var sale = sales.FirstOrDefault(s => s.AcquirerTransactionKey == item.Model.NsuHostTransacao && (s.TransactionDate.Value.Year == item.Model.DataTransacao.Date.Year && s.TransactionDate.Value.Month == item.Model.DataTransacao.Date.Month && s.TransactionDate.Value.Day == item.Model.DataTransacao.Date.Day));
                if (sale != null)
                {
                    var installments = salesInstallments.FirstOrDefault(i => i.SaleId == sale.SaleId && i.InstalmentNumber == item.Model.NumeroParcela);

                    if (installments != null)
                    {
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
            }
            #endregion

            var listSaleCancelationUpdate = new List<SplitData.Sale>();
            var listSaleCancelationInstallmentUpdate = new List<SplitData.SaleInstallment>();
                var listCancelationSaleStatus = new List<SplitData.SaleStatusHistorical>();
            var insertBalance = new List<SplitData.MerchantBalance>();
            var updateAccount = new List<SplitData.MerchantAccount>();

            #region Cancelamentos

            Console.WriteLine("CANCELAMENTOS - " + dataBase.Name);

            foreach (var item in Cancelations)
            {
                var nsu = item.Model.NsuHostTransacaoOriginal;

                var codPedido = item.Model.CodigoPedido;

                Console.WriteLine($"Cancelamentos: {nsu}");

                //if (!nsu.Contains("304718068531"))
                //    continue;

                var sale = salesAjustmentsCancelation.FirstOrDefault(s => (s.AcquirerTransactionKey == nsu || s.AcquirerTransactionKey == codPedido) && (s.TransactionDate.Value.Year == item.Model.DataTransacaoOriginal.Date.Year && s.TransactionDate.Value.Month == item.Model.DataTransacaoOriginal.Date.Month && s.TransactionDate.Value.Day == item.Model.DataTransacaoOriginal.Date.Day));


                if (sale != null)
                {
                    var installments = salesInstallmentsCancelation.Where(i => i.SaleId == sale.SaleId).ToList();
                    bool AlreadyPaid = false;
                    List<SplitData.SaleInstallment> allPaid = new List<SplitData.SaleInstallment>();
                    foreach (var installment in installments)
                    {
                        if (installment.SaleStatusId == 2 || installment.SaleStatusId == 16 || installment.SaleStatusId == 1)
                        {
                            installment.SaleStatusId = 4;
                            if (!installment.SaleStatusHistorical.Any(x => x.SaleStatusId == installment.SaleStatusId) && !listCancelationSaleStatus.Any(x => x.InstallmentId == installment.InstallmentId && x.SaleStatusId == installment.SaleStatusId))
                            {
                                var historial = new SplitData.SaleStatusHistorical
                                {
                                    InstallmentId = installment.InstallmentId,
                                    SaleId = installment.SaleId,
                                    SaleStatusId = installment.SaleStatusId.Value,
                                    UpdateTime = DateTime.Now.ToBrazilDateTime(),
                                    Description = $"Alterado por AdiqService, arquivo {item.NameFile}"
                                };
                                listCancelationSaleStatus.Add(historial);
                            }
                        }
                        else
                            if (installment.SaleStatusId == 5 || installment.SaleStatusId == 9)
                            allPaid.Add(installment);

                        listSaleCancelationInstallmentUpdate.Add(installment);
                    }

                    if (sale.SaleStatusId == 1 || sale.SaleStatusId == 16 || sale.SaleStatusId == 2)
                     sale.SaleStatusId = 4;

                    if (allPaid.Any() && !insertBalance.Any(x => x.Description.Contains(sale.AcquirerTransactionKey)))
                    {
                        var allPay = allPaid.Where(x => x.SaleStatusId == 5 ).ToList();
                        var allAnt = allPaid.Where(x => x.SaleStatusId == 9).ToList();

                        var sumPaid = allPay.Select(x => x.NetAmount).DefaultIfEmpty(0).Sum(x => x);
                        var sumAnt = allAnt.Select(x => x.GrossAmount).DefaultIfEmpty(0).Sum(x => x);

                        var Ec = companyDb.ClientMerchants
                            .Include(x => x.MerchantAccount)
                            .Where(x => x.ClientMerchantId == sale.ClientMerchantId).FirstOrDefault();

                        var Account = Ec.MerchantAccount.FirstOrDefault();

                        if (updateAccount.Any(x => x.MerchantAccountId == Account.MerchantAccountId))
                        {
                            Account = updateAccount.Where(x => x.MerchantAccountId == Account.MerchantAccountId).FirstOrDefault();
                            updateAccount.Remove(updateAccount.Where(x => x.MerchantAccountId == Account.MerchantAccountId).FirstOrDefault());
                        }

                        decimal oldBa = 0;

                        var LastBalance = companyDb.MerchantBalance
                            .Where(x => x.ClientMerchantId == sale.ClientMerchantId)
                            .OrderByDescending(x => x.CreatedDate).FirstOrDefault();

                        if (insertBalance.Any(x => x.ClientMerchantId == sale.ClientMerchantId))
                        {
                            LastBalance = insertBalance.Where(x => x.ClientMerchantId == sale.ClientMerchantId)
                            .OrderByDescending(x => x.CreatedDate).FirstOrDefault();
                        }

                        if (LastBalance != null)
                            oldBa = LastBalance.BalanceAmount.Value;

                        var amount = sumPaid+sumAnt;
                        var total = allPay.Count + allAnt.Count;

                        if (amount > 0)
                        {

                            var extrat = new SplitData.MerchantBalance
                            {
                                MerchantAccountId = Account.MerchantAccountId,
                                BalanceAmount = oldBa - (amount),
                                Fee = 0,
                                NetAmount = amount * -1,
                                Amount = amount * -1, // valor lancado
                                BalanceOldAmount = oldBa,
                                QtdAccepted = total,
                                CreatedDate = DateTime.Now.ToBrazilDateTime(),
                                ClientMerchantId = sale.ClientMerchantId,
                                MovementTypeId = 3,
                                Description = $"CANCELAMENTO NSU: {sale.AcquirerTransactionKey} - Cartão: {sale.CardNumber}"
                            };

                            Account.Available -= amount;
                            insertBalance.Add(extrat);
                            updateAccount.Add(Account);
                            installments.ForEach(x => x.SaleStatusId = 4);

                            listSaleCancelationInstallmentUpdate.AddRange(installments);
                            sale.SaleStatusId = 4;

                        }

                    }

                    listSaleCancelationUpdate.Add(sale);
                }

            }
            #endregion

            #region Ajustes

            Console.WriteLine("AJUSTES - " + dataBase.Name);

            foreach (var item in Ajustments.Where(a => a.Model.TipoAjuste == "2"))
            {
                var nsu = item.Model.NsuHostTransacaoOriginal;
                var codPedido = item.Model.CodigoPedido;
                var brand = item.Model.CodigoBandeira.BrandId;



                Console.WriteLine($"Ajustes: nsu: {nsu} - cood.Pedido:{codPedido} ");
                //if (item.Model.CodigoPedido != "304718068531")
                //    continue;

                //var asdf = item.RecordLine.Substring(0, 1);

                var codAjusteCashback = new List<string>() { "051", "053", "054" };

                var sale = salesAjustmentsCancelation.FirstOrDefault(s => s.BrandId==brand && (s.AcquirerTransactionKey == nsu ||s.AcquirerTransactionKey== codPedido));
                if (sale != null)
                {
                    var installments = salesInstallmentsCancelation.Where(i => i.SaleId == sale.SaleId).ToList();


                    List<SplitData.SaleInstallment> allPaid = new List<SplitData.SaleInstallment>();
                    foreach (var installment in installments)
                    {
                        if (installment.SaleStatusId == 2 || installment.SaleStatusId == 16 || installment.SaleStatusId == 1)
                        {
                            installment.SaleStatusId = 4;
                            if (!installment.SaleStatusHistorical.Any(x => x.SaleStatusId == installment.SaleStatusId) && !listCancelationSaleStatus.Any(x => x.InstallmentId == installment.InstallmentId && x.SaleStatusId == installment.SaleStatusId))
                            {
                                var historial = new SplitData.SaleStatusHistorical
                                {
                                    InstallmentId = installment.InstallmentId,
                                    SaleId = installment.SaleId,
                                    SaleStatusId = installment.SaleStatusId.Value,
                                    UpdateTime = DateTime.Now.ToBrazilDateTime(),
                                    Description = $"Alterado por AdiqService, arquivo {item.NameFile}"
                                };
                                listCancelationSaleStatus.Add(historial);
                            }
                        }
                        else
                      if (installment.SaleStatusId == 5 || installment.SaleStatusId == 9)
                            allPaid.Add(installment);

                        listSaleCancelationInstallmentUpdate.Add(installment);
                    }

                    if (sale.SaleStatusId == 1 || sale.SaleStatusId == 16 || sale.SaleStatusId == 2)
                        sale.SaleStatusId = 4;
            
                    if (allPaid.Any() && !insertBalance.Any(x=>x.Description.Contains(sale.AcquirerTransactionKey)))
                    {
                        if (!codAjusteCashback.Any(x => x == item.Model.CodigoAjuste))
                        {

                            var allPay = allPaid.Where(x => x.SaleStatusId == 5).ToList();
                            var allAnt = allPaid.Where(x => x.SaleStatusId == 9).ToList();

                            var sumPaid = allPay.Select(x => x.NetAmount).DefaultIfEmpty(0).Sum(x => x);
                            var sumAnt = allAnt.Select(x => x.GrossAmount).DefaultIfEmpty(0).Sum(x => x);

                            var Ec = companyDb.ClientMerchants
                                .Include(x => x.MerchantAccount)
                                .Where(x => x.ClientMerchantId == sale.ClientMerchantId).FirstOrDefault();

                            var Account = Ec.MerchantAccount.FirstOrDefault();

                            if (updateAccount.Any(x => x.MerchantAccountId == Account.MerchantAccountId))
                            {
                                Account = updateAccount.Where(x => x.MerchantAccountId == Account.MerchantAccountId).FirstOrDefault();
                                updateAccount.Remove(updateAccount.Where(x => x.MerchantAccountId == Account.MerchantAccountId).FirstOrDefault());
                            }

                            decimal oldBa = 0;

                            var LastBalance = companyDb.MerchantBalance
                                .Where(x => x.ClientMerchantId == sale.ClientMerchantId)
                                .OrderByDescending(x => x.CreatedDate).FirstOrDefault();

                            if (insertBalance.Any(x => x.ClientMerchantId == sale.ClientMerchantId))
                            {
                                LastBalance = insertBalance.Where(x => x.ClientMerchantId == sale.ClientMerchantId)
                                .OrderByDescending(x => x.CreatedDate).FirstOrDefault();
                            }

                            if (LastBalance != null)
                                oldBa = LastBalance.BalanceAmount.Value;

                            var amount = sumPaid + sumAnt;
                            var total = allPay.Count + allAnt.Count;

                            if (amount > 0)
                            {

                                var extrat = new SplitData.MerchantBalance
                                {
                                    MerchantAccountId = Account.MerchantAccountId,
                                    BalanceAmount = oldBa - (amount),
                                    Fee = 0,
                                    NetAmount = amount * -1,
                                    Amount = amount * -1, // valor lancado
                                    BalanceOldAmount = oldBa,
                                    QtdAccepted = total,
                                    CreatedDate = DateTime.Now.ToBrazilDateTime(),
                                    ClientMerchantId = sale.ClientMerchantId,
                                    MovementTypeId = 3,
                                    Description = $"CANCELAMENTO NSU: {sale.AcquirerTransactionKey} - Cartão: {sale.CardNumber}"
                                };

                                Account.Available -= amount;
                                insertBalance.Add(extrat);
                                updateAccount.Add(Account);
                                installments.ForEach(x => x.SaleStatusId = 4);

                                listSaleCancelationInstallmentUpdate.AddRange(installments);
                                sale.SaleStatusId = 4;

                            }
                        }

                    }


                    listSaleCancelationUpdate.Add(sale);
                }
                else
                {
                    var teste = "";
                }
            }
            #endregion

            Console.WriteLine("Atualizando pagamentos");
            companyDb.BulkUpdate(listSaleInstallmenPaymenttUpdate, o => o.AllowDuplicateKeys = true);

            Console.WriteLine("Atualizando adquirentes");
            companyDb.BulkUpdate(listSaleAcquirerUpdate, o => o.AllowDuplicateKeys = true);

            Console.WriteLine("Atualizando cancelamentos e ajustes");
            companyDb.BulkUpdate(listSaleCancelationInstallmentUpdate, o => o.AllowDuplicateKeys = true);
            companyDb.BulkInsert(insertBalance, o =>
            {
                o.IncludeGraph = true;
                o.UnsafeMode = true;
            });
            companyDb.BulkUpdate(updateAccount, o => o.AllowDuplicateKeys = true);
            companyDb.BulkUpdate(listSaleCancelationUpdate, o => o.AllowDuplicateKeys = true);

            Console.WriteLine($" Salvando status");
            companyDb.BulkInsert(listCancelationSaleStatus, o =>
            {
                o.IncludeGraph = true;
                o.UnsafeMode = true;
            });

        }





        

    }
}

