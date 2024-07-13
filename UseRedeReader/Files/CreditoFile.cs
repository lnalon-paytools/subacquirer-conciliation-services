using BaseReader.Context;
using BaseReader.Edi;
using BaseReader.Models;
using Microsoft.Rest;
using RedeReader.Lines;
using RedeReader.Lines.Credito;
using SplitApi.Models;
using SplitCommon.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;
using SplitCommon.Services;
using System.Runtime.InteropServices;

namespace RedeReader.Files
{
    [FileType("EEVC", "TRANSAÇÕES REALIZADAS COM CARTÕES DE CRÉDITO", 4, "ARQUIVO GERAL DE OPERACOES ACQUIRER")]
    public class CreditoFile : AbstractTypeFile, ITypeFile
    {
        public Header002Credito Header { get; set; }
        //public List<RegistroRequest005> RegistroRequest005 { get; set; }
        public List<RegistroRvRotativo006> RegistroRvRotativo006 { get; set; }
        public List<CVNsuRotativo008> CVNsuRotativo008 { get; set; }//esse
        public List<RegistroRvParceladoSemJuros010> RegistroRvParceladoSemJuros010 { get; set; }
        public List<ParcelasParceladoSemJuros014> ParcelasParceladoSemJuros014 { get; set; }
        public List<CVnsuParcelado012> CVnsuParcelado012 { get; set; }//esse
        //public Trailer028Credito Trailer { get; set; }

        public CreditoFile(List<RecordEdi> lines) : base(lines)
        {
            Header = GetRecord<Header002Credito>();
            //Trailer = GetRecord<Trailer028Credito>();

            //RegistroRequest005 = GetRecords<RegistroRequest005>();4
            RegistroRvRotativo006 = GetRecords<RegistroRvRotativo006>();
            CVNsuRotativo008 = GetRecords<CVNsuRotativo008>();
            RegistroRvParceladoSemJuros010 = GetRecords<RegistroRvParceladoSemJuros010>();
            ParcelasParceladoSemJuros014 = GetRecords<ParcelasParceladoSemJuros014>();
            CVnsuParcelado012 = GetRecords<CVnsuParcelado012>();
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
            Z.EntityFramework.Extensions.LicenseManager.AddLicense("5817;101-brcash", "5842088f-3223-16b1-ffe9-95b540341b4a");
            Console.WriteLine($"Vendas crédito - Iniciando");

            var dbn = new SplitData.SplitDataEntities();
            var saleService = new SplitCommon.Services.SaleService();
            var companyDb = new SplitData.SplitDataEntities();
            companyDb.Database.CommandTimeout = 0;


            dbn.Database.CommandTimeout = 99999;

            //var ini = new DateTime(2023, 03, 01);
            //var fim = new DateTime(2023, 05, 13);

            //var all = dbn.CaptureMethodTerminals.Where(
            //    x => x.CreateDate > ini && x.CreateDate < fim)
            //    .ToList();

            //var listHour = new List<int> { 21, 22, 23, 00, 1, 2, 3, 4, 5 };
            //var alla = all.Where(x => listHour.Contains(x.CreateDate.Value.Hour)).ToList();

            //var aas = string.Join(",", alla.Select(x => x.CaptureMethodTerminalsId).ToList());



            var listSalInsert = new List<SplitData.Sale>();

            if (CVNsuRotativo008.Any())
            {
                var nsus = CVNsuRotativo008.Select(t => t.Model.tipo_captura =="5" ? t.Model.numero_cv_nsu.TrimStart('0') : t.Model.numero_cv_nsu).ToList();

                Console.WriteLine($"Vendas crédito à vista - Carregando vendas da base");

                var salesinst = dbn.SaleInstallment
                  .Include(x => x.Sale)
                  .Include(x => x.SaleStatusHistorical)
                  .AsNoTracking()
                  .Where(t => nsus.Contains(t.Sale.AcquirerTransactionKey))
                  .ToList();

                var sales = salesinst.Select(x => x.Sale).Distinct().ToList();

                var saveInst = new List<SplitData.SaleInstallment>();
                var saveSale = new List<SplitData.Sale>();
                var saveSaleStatus = new List<SplitData.SaleStatusHistorical>();

                foreach (var item in CVNsuRotativo008)
                {

                    item.Model.numero_cv_nsu = item.Model.tipo_captura == "5" ? item.Model.numero_cv_nsu.TrimStart('0') : item.Model.numero_cv_nsu;


                    Console.WriteLine($"Vendas crédito à vista - Nsu: {item.Model.numero_cv_nsu}");

                    var dataPrevisao = RegistroRvRotativo006.Where(t => t.Model.numero_RV == item.Model.numero_RV).FirstOrDefault();

                    var sale = sales.FirstOrDefault(s =>
                    s.AcquirerTransactionKey == item.Model.numero_cv_nsu
                    && s.AuthorizationCode == item.Model.numero_autorizacao
                    && (s.TransactionDate.Value.Year == item.Model.data_cv_nsu_ddmmaaaa.Year && s.TransactionDate.Value.Month == item.Model.data_cv_nsu_ddmmaaaa.Month && s.TransactionDate.Value.Day == item.Model.data_cv_nsu_ddmmaaaa.Day));
                    if (sale != null)
                    {
                        var parcel = salesinst.Where(s => s.SaleId == sale.SaleId).ToList();
                        var acquirerAmount = 0.00m;

                        var parItem = parcel.FirstOrDefault(p => p.InstalmentNumber == 1);


                        if (parItem != null)
                        {
                            var dbparcel = salesinst.FirstOrDefault(s => s.SaleId == parItem.SaleId && s.InstalmentNumber == parItem.InstalmentNumber);
                            if (dbparcel != null)
                            {
                                dbparcel.AcquirerPrevisionDate =
                                    Convert.ToDateTime(dataPrevisao.Model.data_credito_ddmmaaaa);
                                var allStatus = new List<int?>() { 1, 2, 20 };

                                if (allStatus.Contains(dbparcel.SaleStatusId) )
                                {
                                    dbparcel.SaleStatusId = 2;
                                    if (!dbparcel.SaleStatusHistorical.Any(x => x.SaleStatusId == dbparcel.SaleStatusId) && !saveSaleStatus.Any(x=>x.InstallmentId==dbparcel.InstallmentId && x.SaleStatusId==dbparcel.SaleStatusId))
                                    {
                                        var historial = new SplitData.SaleStatusHistorical
                                        {
                                            InstallmentId = dbparcel.InstallmentId,
                                            SaleId=dbparcel.SaleId,
                                            SaleStatusId = dbparcel.SaleStatusId.Value,
                                            UpdateTime = DateTime.Now.ToBrazilDateTime(),
                                            Description = $"Alterado por RedeService, arquivo {item.NameFile}"
                                        };
                                        saveSaleStatus.Add(historial);
                                    }
                                }

                                dbparcel.AcquirerAmount = item.Model.valor_liquido;

                                acquirerAmount += Convert.ToDecimal(dbparcel.AcquirerAmount);

                                saveInst.Add(dbparcel);
                            }
                            //dbn.SaveChanges();
                        }

                        sale.AcquirerAmount = acquirerAmount;
                        sale.Spread = acquirerAmount - sale.NetAmount;
                        saveSale.Add(sale);

                        //dbn.SaveChanges();
                    }

                }


                Console.WriteLine($"Vendas crédito à vista - Salvando vendas");
                dbn.BulkUpdate(saveSale, o => o.AllowDuplicateKeys = true);

                Console.WriteLine($"Vendas crédito à vista- Salvando parcelas");
                dbn.BulkUpdate(saveInst, o => o.AllowDuplicateKeys = true);

                Console.WriteLine($"Vendas crédito à vista - Salvando status");
                dbn.BulkInsert(saveSaleStatus, o =>
                {
                    o.IncludeGraph = true;
                    o.UnsafeMode = true;
                });

            }

            companyDb = new SplitData.SplitDataEntities();
            companyDb.Database.CommandTimeout = 0;

            if (CVnsuParcelado012.Any())
            {
                var nsus = CVnsuParcelado012
                    .Select(t => t.Model.tipo_captura == "5" ?  t.Model.numero_cv_nsu.TrimStart('0') : t.Model.numero_cv_nsu)
                    .Distinct()
                    .ToList();

                Console.WriteLine($"Vendas crédito parcelado - Carregando vendas da base");
                var salesinst = dbn.SaleInstallment.AsNoTracking()
                   .Include(x => x.Sale)
                   .Include(x => x.SaleStatusHistorical)
                   .Where(x => x.Sale.InstallmentQtd > 1)
                   .Where(t => nsus.Contains(t.Sale.AcquirerTransactionKey))
                   .ToList();
                var sales = salesinst.Select(x => x.Sale).Distinct().ToList();

                var saveInst = new List<SplitData.SaleInstallment>();
                var saveSale = new List<SplitData.Sale>();
                var saveSaleStatus = new List<SplitData.SaleStatusHistorical>();


                foreach (var item in CVnsuParcelado012)
                {
                    item.Model.numero_cv_nsu = item.Model.tipo_captura == "5" ? item.Model.numero_cv_nsu.TrimStart('0') : item.Model.numero_cv_nsu;

                    Console.WriteLine($"Vendas crédito parcelado - NSU: {item.Model.numero_cv_nsu}");

                    var parcelas = ParcelasParceladoSemJuros014.Where(t => t.Model.numero_rv == item.Model.numero_rv && t.Model.numero_parcelas <= item.Model.numero_parcelas).ToList();
                    var dataPrevisao = RegistroRvParceladoSemJuros010.Where(t => t.Model.numero_rv == item.Model.numero_rv).FirstOrDefault();

                    var sale = sales.FirstOrDefault(s =>
                    s.AcquirerTransactionKey == item.Model.numero_cv_nsu
                   && s.AuthorizationCode == item.Model.numero_autorizacao && (s.TransactionDate.Value.Year == item.Model.data_cv_nsu.Year && s.TransactionDate.Value.Month == item.Model.data_cv_nsu.Month && s.TransactionDate.Value.Day == item.Model.data_cv_nsu.Day));

                    if (sale != null)
                    {
                        var parcel = salesinst.Where(s => s.SaleId == sale.SaleId).ToList().OrderBy(o => o.InstalmentNumber);
                        var acquirerAmount = 0.00m;

                        int i = 0;
                        foreach (var parc in parcelas)
                        {
                            var parItem = parcel.FirstOrDefault(p => p.InstalmentNumber == parc.Model.numero_parcelas);
                            var dbparcel = salesinst.FirstOrDefault(s => s.SaleId == parItem.SaleId && s.InstalmentNumber == parItem.InstalmentNumber);

                            if (parItem != null)
                            {
                                dbparcel.AcquirerPrevisionDate = parc.Model.data_credito;

                                var allStatus = new List<int?>() { 1, 2,  20 };
                                if (allStatus .Contains(dbparcel.SaleStatusId ))
                                {
                                    dbparcel.SaleStatusId = 2;
                                    if (!dbparcel.SaleStatusHistorical.Any(x => x.SaleStatusId == dbparcel.SaleStatusId) && !saveSaleStatus.Any(x => x.InstallmentId == dbparcel.InstallmentId && x.SaleStatusId == dbparcel.SaleStatusId))
                                    {
                                        var historial = new SplitData.SaleStatusHistorical
                                        {

                                            InstallmentId = dbparcel.InstallmentId,
                                            SaleId = dbparcel.SaleId,
                                            SaleStatusId = dbparcel.SaleStatusId.Value,
                                            UpdateTime = DateTime.Now.ToBrazilDateTime(),
                                            Description = $"Alterado por RedeService, arquivo {item.NameFile}"
                                        };
                                        saveSaleStatus.Add(historial);
                                    }
                                }
                                dbparcel.AcquirerAmount =
                                    dbparcel.InstalmentNumber == 1
                                        ? item.Model.valor_liquido_primeira_parcela
                                        : item.Model.valor_liquido_demais_parcelas;

                                acquirerAmount += Convert.ToDecimal(dbparcel.AcquirerAmount);

                                saveInst.Add(dbparcel);
                                //dbn.SaveChanges();
                            }

                            i++;
                        }

                        sale.AcquirerAmount = acquirerAmount;
                        sale.Spread = acquirerAmount - sale.NetAmount;

                        saveSale.Add(sale);
                    }
                }

                Console.WriteLine($"Vendas crédito parcelado - Salvando parcelas");
                dbn.BulkUpdate(saveInst, o => o.AllowDuplicateKeys = true);

                Console.WriteLine($"Vendas crédito parcelado - Salvando vendas");
                dbn.BulkUpdate(saveSale, o => o.AllowDuplicateKeys = true);

                Console.WriteLine($"Vendas crédito parcelado - Salvando status");
                dbn.BulkInsert(saveSaleStatus, o =>
                {
                    o.IncludeGraph = true;
                    o.UnsafeMode = true;
                });
            }

        }

        public void Import(new_conciliationEntities db, Importer importer)
        {
            throw new NotImplementedException();
        }

        public void Import(new_conciliationEntities db, Importer importer, int fileId)
        {
            throw new NotImplementedException();
        }
    }
}
