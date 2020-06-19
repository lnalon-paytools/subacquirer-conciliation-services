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
using CieloReader;
using System.Data.Entity;

namespace CieloImporter
{
    public class ThreadProcess
    {
        public Thread Thrd;

        private readonly CieloReader.Files.Venda _ArquivoCielo03;
        private readonly CieloReader.Files.Venda2 _ArquivoCielo04;
        public string CompanyId { get; }

        public string FileName { get; }
        public string Token { get; }
        public bool ErrorTry { get; set; }
        public DateTime LastDate { get; }
        public DateTime RunDate { get; }
        public int GatewayId { get; }

        public bool Running { get; set; }
        //public IHubContext HubContext { get; }
        //private StackExchangeRedisCacheClient _CacheClient;

        public ThreadProcess(BaseReader.Edi.ITypeFile arquivoCielo, string fileName, string companyId = "Bcpag",/* string token, DateTime lastDate, DateTime runDate, int gatewayId,*/ bool retroative = false)
        {
            switch (fileName)
            {
                case "CIELO03":
                    _ArquivoCielo03 = (CieloReader.Files.Venda)arquivoCielo;
                    break;

                case "CIELO04":
                    _ArquivoCielo04 = (CieloReader.Files.Venda2)arquivoCielo;
                    break;
            }
            CompanyId = companyId;

            FileName = fileName;
            //Token = token;
            //LastDate = lastDate;
            //RunDate = runDate;
            //GatewayId = gatewayId;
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
            ErrorTry = false;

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
            var saleService = new SplitCommon.Services.SaleService();
            //var baseDb = new BaseReader.Context.new_conciliationEntities();
            //baseDb.Database.CommandTimeout = 0;

            //var dataBase = baseDb.Company.FirstOrDefault(c => c.Code == CompanyId);

            var connectionString = $"metadata=res://*/Model.csdl|res://*/Model.ssdl|res://*/Model.msl;provider=System.Data.SqlClient;provider connection string=\"data source=bcpag-br-so.database.windows.net;initial catalog=backoffice;user id=bcpag;password=#KFnOLTU3dZw;MultipleActiveResultSets=True;App=GersetService\"";
            var db = new SplitData.SplitDataEntities(connectionString);
            db.Database.CommandTimeout = 0;

            try
            {

                lock (this)
                {

                    var updateSaleInstallment = new List<SplitData.SaleInstallment>();
                    var updateSale = new List<SplitData.Sale>();

                    switch (FileName)
                    {
                        case "CIELO03":

                            var arquivo03Csv = _ArquivoCielo03.Cvs.Select(x => x.Model).ToList();
                            var arquivo03Ros = _ArquivoCielo03.Ros.Select(x => x.Model).ToList();
                            var arquivo03RosModel = _ArquivoCielo03.Ros.ToList();

                            foreach (var venda in arquivo03Csv)
                            {
                                var nsu = venda.Nsu.PadLeft(12, '0');
                                Console.WriteLine($"NSU: {nsu}");
                                if (nsu == "000000500001" && venda.DataVendaAjuste.ToString() == "01/05/2020 00:00:00")
                                {

                                }
                                else
                                {
                                    //continue;
                                }

                                var searchedSale = db.Sale.Where(x => x.AcquirerTransactionKey == nsu && x.AuthorizationCode == venda.CodigoAutorizacao && x.Amount == venda.ValorCompra && DbFunctions.TruncateTime(x.TransactionDate) == venda.DataVendaAjuste).FirstOrDefault();

                                if (searchedSale == null)
                                    searchedSale = db.Sale.Where(x => x.Amount == venda.ValorCompra && DbFunctions.TruncateTime(x.TransactionDate) == venda.DataVendaAjuste && x.AcquirerTransactionKey == venda.Nsu).FirstOrDefault();

                                if (searchedSale == null)
                                {
                                    if (venda.TotalParcelas > 1)
                                        searchedSale = db.Sale.Where(x => x.AcquirerTransactionKey == nsu && x.Amount == venda.ValorTotalVendaParcelado && DbFunctions.TruncateTime(x.TransactionDate) == venda.DataVendaAjuste && x.AuthorizationCode == venda.CodigoAutorizacao).FirstOrDefault();
                                }

                                if (searchedSale == null)
                                    continue;

                                //var ros = _ArquivoCielo.Ros.Select(x => x.Model).Where(x => x.NumeroLogicoTerminal == venda.NumeroLogicoTerminal && x.EstabelecimentoSubmissor == venda.EstabalecimentoSubmissor && x.NumeroRo == venda.NumeroRo).FirstOrDefault();
                                var ros = arquivo03Ros.Where(x => x.Parcela == venda.Parcela.ToString("00") && x.NumeroUnicoRo == venda.NumeroUnicoTransacao.Substring(0, 22) && x.NumeroLogicoTerminal == venda.NumeroLogicoTerminal && x.EstabelecimentoSubmissor == venda.EstabalecimentoSubmissor && x.NumeroRo == venda.NumeroRo).FirstOrDefault();
                                
                                if (ros == null)
                                    ros = arquivo03Ros.Where(x => x.NumeroUnicoRo == venda.NumeroUnicoTransacao.Substring(0, 22) && x.NumeroLogicoTerminal == venda.NumeroLogicoTerminal && x.EstabelecimentoSubmissor == venda.EstabalecimentoSubmissor && x.NumeroRo == venda.NumeroRo).FirstOrDefault();

                                var rosList = new List<CieloReader.Lines.DetalheRoEdiCielo>();

                                if (venda.TotalParcelas > 1)
                                {
                                    rosList = arquivo03RosModel.Where(x => x.Model.NumeroUnicoRo == venda.NumeroUnicoTransacao.Substring(0, 22) && x.Model.NumeroLogicoTerminal == venda.NumeroLogicoTerminal && x.Model.EstabelecimentoSubmissor == venda.EstabalecimentoSubmissor && x.Model.NumeroRo == venda.NumeroRo).ToList();
                                   var sList = _ArquivoCielo03.Ros.Where(x => x.Model.NumeroUnicoRo == venda.NumeroUnicoTransacao.Substring(0, 22) && x.Model.NumeroLogicoTerminal == venda.NumeroLogicoTerminal && x.Model.EstabelecimentoSubmissor == venda.EstabalecimentoSubmissor && x.Model.NumeroRo == venda.NumeroRo).ToList();
                                }

                                if (searchedSale != null && ros != null)
                                {
                                    //if(searchedSale.Spread < 0)
                                    //{

                                    //}
                                    //else
                                    //{
                                    //    continue;
                                    //}
                                    if (nsu == "000000500018")
                                    { }

                                    var liq = Math.Round(venda.ValorCompra - (venda.ValorCompra * (ros.TaxaComissao / 100)), 2);
                                    decimal totalAcquirer = 0;
                                    int countParcelas = 0;

                                    var searchedInstallment = searchedSale.SaleInstallment.Where(x => x.InstalmentNumber == venda.Parcela).FirstOrDefault();
                                    if (searchedSale.SaleId == 920408)
                                    {
                                    }
                                    if (venda.TotalParcelas > 1)
                                    {

                                        var searchedInstallmentList = searchedSale.SaleInstallment.ToList();

                                        foreach (var installment in searchedInstallmentList)
                                        {

                                            var parcela = Convert.ToInt32(installment.InstalmentNumber).ToString("00");
                                            var bruto = Convert.ToDecimal(installment.GrossAmount);
                                            ros = rosList.Select(x => x.Model).Where(x => x.Parcela == parcela).FirstOrDefault();
                                            if (ros == null)
                                            {
                                                ros = rosList.Select(x => x.Model).FirstOrDefault();
                                                installment.AcquirerPrevisionDate = null;
                                            }

                                            else
                                                installment.AcquirerPrevisionDate = ros.DataPrevistaPagamento;


                                            countParcelas++;
                                            installment.AcquirerAmount = Math.Round(bruto - (bruto * (ros.TaxaComissao / 100)), 2);
                                            totalAcquirer += Convert.ToDecimal(installment.AcquirerAmount);
                                            updateSaleInstallment.Add(installment);

                                            if (installment.SaleStatusId == 1 || installment.SaleStatusId == 16)
                                            {
                                                if (venda.MotivoRejeicao == null)
                                                {
                                                    //searchedSale.SaleStatusId = 2;
                                                    //installment.SaleStatusId = 2;
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        countParcelas++;
                                        searchedInstallment.AcquirerAmount = liq;
                                        searchedInstallment.AcquirerPrevisionDate = ros.DataPrevistaPagamento;
                                        totalAcquirer += Convert.ToDecimal(searchedInstallment.AcquirerAmount);
                                        updateSaleInstallment.Add(searchedInstallment);
                                    }

                                    if (countParcelas == 1)
                                    {

                                    }

                                    if (countParcelas == venda.TotalParcelas)
                                    {
                                        searchedSale.Spread = totalAcquirer - searchedSale.NetAmount;
                                        searchedSale.AcquirerAmount = totalAcquirer;
                                    }


                                    if (searchedInstallment.SaleStatusId == 1 || searchedInstallment.SaleStatusId == 16)
                                    {
                                        if (venda.MotivoRejeicao == null)
                                        {
                                            //searchedSale.SaleStatusId = 2;
                                            //searchedInstallment.SaleStatusId = 2;
                                        }
                                    }

                                    updateSale.Add(searchedSale);
                                }
                                else
                                {

                                }

                            }

                            break;

                        case "CIELO04":

                            var arquivo04Csv = _ArquivoCielo04.Cvs.Select(x => x.Model).ToList();
                            var arquivo04CsvModel = _ArquivoCielo04.Cvs.ToList();
                            var arquivo04Ros = _ArquivoCielo04.Ros.Select(x => x.Model).ToList();
                            var arquivo04RosModel = _ArquivoCielo04.Ros.ToList();

                            foreach (var ro in arquivo04Ros)
                            {
                                var vendas = arquivo04CsvModel.Where(x => x.Model.NumeroLogicoTerminal == ro.NumeroLogicoTerminal && x.Model.NumeroUnicoTransacao.Substring(0, 22) == ro.NumeroUnicoRo && x.Model.NumeroRo == ro.NumeroRo && x.Model.EstabalecimentoSubmissor == ro.EstabelecimentoSubmissor).ToList();

                                if (Convert.ToInt32(ro.QuantidadeCvsAceitos) == vendas.Count && vendas.Sum(x => x.Model.ValorCompra) == ro.ValorBruto)
                                {

                                    foreach (var venda in vendas.Select(x => x.Model))
                                    {
                                        var nsu = venda.Nsu.PadLeft(12, '0');
                                        Console.WriteLine($"NSU: {venda.Nsu}");
                                        var searchedSale = db.Sale.Where(x => x.Amount == venda.ValorCompra && DbFunctions.TruncateTime(x.TransactionDate) == venda.DataVendaAjuste && x.AuthorizationCode == venda.CodigoAutorizacao && x.AcquirerTransactionKey == nsu).FirstOrDefault();

                                        if (searchedSale == null)
                                            searchedSale = db.Sale.Where(x => x.Amount == venda.ValorCompra && DbFunctions.TruncateTime(x.TransactionDate) == venda.DataVendaAjuste && x.TerminalNsu == venda.Nsu).FirstOrDefault();

                                        if (searchedSale == null)
                                            searchedSale = db.Sale.Where(x => x.Amount == venda.ValorCompra && DbFunctions.TruncateTime(x.TransactionDate) == venda.DataVendaAjuste && x.Tid == venda.Tid).FirstOrDefault();

                                        if (searchedSale == null)
                                        {
                                            if (venda.TotalParcelas > 1)
                                                searchedSale = db.Sale.Where(x => x.Amount == venda.ValorTotalVendaParcelado && DbFunctions.TruncateTime(x.TransactionDate) == venda.DataVendaAjuste && x.AuthorizationCode == venda.CodigoAutorizacao && x.AcquirerTransactionKey == nsu).FirstOrDefault();
                                        }

                                        if (searchedSale == null)
                                            continue;

                                        if (ro.StatusPagamento == "01")
                                        {
                                            searchedSale.AcquirerPayDate = Convert.ToDateTime(ro.DataEnvioBanco);
                                            var searchedInstallment = searchedSale.SaleInstallment.FirstOrDefault(x => x.InstalmentNumber == venda.Parcela);
                                            if (searchedInstallment != null)
                                            {
                                                searchedInstallment.AcquirerPaymentDate = Convert.ToDateTime(ro.DataEnvioBanco);
                                                updateSaleInstallment.Add(searchedInstallment);
                                                var tos = Convert.ToDateTime(ro.DataEnvioBanco).ToString();
                                                //if(Convert.ToDateTime(ro.DataEnvioBanco) > new DateTime())
                                            }
                                            updateSale.Add(searchedSale);
                                        }

                                    }

                                }
                                else
                                {

                                }

                            }

                            break;

                    }


                    if (updateSale.Count > 1)
                    {

                    }
                    if (updateSaleInstallment.Count > 1)
                    {

                    }
                    db.BulkUpdate(updateSale, o => o.AllowDuplicateKeys = true);
                    db.BulkUpdate(updateSaleInstallment, o => o.AllowDuplicateKeys = true);

                    //trans.Commit();

                    //Console.WriteLine($"\nRUN:{CompanyId} -{elements.transactions.Count}");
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
                ErrorTry = false;

                Running = false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro message: {ex.Message}, inner exception: {ex.InnerException}, source: {ex.StackTrace}");

                ErrorTry = true;
                Running = false;
            }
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
                case 4:
                    status = 7;
                    break;
            }

            return status;
        }

        public int GetType(string messageCode)
        {
            int status = 0;

            switch (messageCode)
            {

                case "3":
                    status = 4;
                    break;

                case "5":
                    status = 7;
                    break;
            }

            return status;
        }

    }
}
