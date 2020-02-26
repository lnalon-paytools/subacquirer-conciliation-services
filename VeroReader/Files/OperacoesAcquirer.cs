using System;
using System.Collections.Generic;
using System.Linq;
using BaseReader.Bus;
using BaseReader.Context;
using BaseReader.Edi;
using BaseReader.Helpers;
using BaseReader.Models;
using BaseReader.Services;
using Microsoft.Rest;
using SplitApi.Models;
using VeroReader.Lines;

namespace VeroReader.Files
{
    [FileType("BJRVCM8", "BANCO BONSUCESSO", 11, "ARQUIVO GERAL DE OPERACOES ACQUIRER")]
    public class OperacoesAcquirer : AbstractTypeFile, ITypeFile
    {
        //public HeaderEdiGlobal Header { get; set; }
        public List<RegistroMovimento> Cvs { get; set; }
        //public List<RegistroCancelamentoEdiGlobal> Cancelations { get; set; }
        //public List<RegistroAjEdiGlobal> Ajustments { get; set; }
        //public TrailerEdiGlobal Trailer { get; set; }

        public OperacoesAcquirer(List<RecordEdi> lines) : base(lines)
        {
            //Header = GetRecord<HeaderEdiGlobal>();
            //Trailer = GetRecord<TrailerEdiGlobal>();
            Cvs = GetRecords<RegistroMovimento>();
            //Cancelations = GetRecords<RegistroCancelamentoEdiGlobal>();
            //Ajustments = GetRecords<RegistroAjEdiGlobal>();
        }

        public void Import()
        {
            throw new NotImplementedException();
        }

        public void Import(new_conciliationEntities db)
        {
            var statusOk = new List<string>() { "00", "01", "03", "04", "10", "13" };
            var statusNonOk = new List<string>() { "20", "21", "40", "41", "43", "44", "50" };

            var companyDb = new SplitData.SplitDataEntities();
            var listUpdateSale = new List<SplitData.Sale>();
            var listUpdateSaleInstallment = new List<SplitData.SaleInstallment>();

            var salesNsu = Cvs.Select(s => s.Model.NsuMovimento).ToList();
            var sales = companyDb.Sale.Where(s => salesNsu.Contains(s.AcquirerTransactionKey.Substring(4, 8))).ToList();
            var saleIds = sales.Select(s => s.SaleId).ToList();
            var salesInstallments = companyDb.SaleInstallment.Where(s => saleIds.Contains(s.SaleId)).ToList();

            #region Nomais
            foreach (var item in Cvs)
            {
                var status = "";
                var totalAmount = 0.00m;
                var aprcels = Cvs.Where(t => t.Model.NsuMovimento == item.Model.NsuMovimento).ToList();

                totalAmount = aprcels.Sum(s => s.Model.ValorLiquido);

                switch (item.Model.Situacao)
                {
                    case "00":
                        status = "authorized";
                        break;
                    case "01":
                        status = "authorized";
                        break;
                    case "03":
                        status = "authorized";
                        break;
                    case "04":
                        status = "authorized";
                        break;
                    case "10":
                        status = "authorized";
                        break;
                    case "13":
                        status = "authorized";
                        break;
                    case "20":
                        status = "refunded";
                        break;
                    case "21":
                        status = "refunded";
                        break;
                    case "40":
                        status = "refunded";
                        break;
                    case "41":
                        status = "refunded";
                        break;
                    case "43":
                        status = "refunded";
                        break;
                    case "44":
                        status = "refunded";
                        break;
                    case "50":
                        status = "refunded";
                        break;
                }

                var type = "";

                switch (item.Model.CodigoProcessamento)
                {
                    case "002000":
                        type = "debit";
                        break;
                    case "003000":
                        type = "credit";
                        break;
                    case "003100":
                        type = "credit";
                        break;
                    case "003800":
                        type = "credit";
                        break;
                    case "942000":
                        type = "voucher";
                        break;
                    case "952000":
                        type = "voucher";
                        break;
                    case "962000":
                        type = "voucher";
                        break;
                    case "972000":
                        type = "voucher";
                        break;
                }

                Console.WriteLine(item.Model.NsuMovimento);

                var sale = sales.FirstOrDefault(s => s.AcquirerTransactionKey.Substring(4, 8) == item.Model.NsuMovimento && (s.TransactionDate.Value.Year == item.Model.DataConfirmacao.Year && s.TransactionDate.Value.Month == item.Model.DataConfirmacao.Month && s.TransactionDate.Value.Day == item.Model.DataConfirmacao.Day));

                if (sale != null)
                {
                    var parcel = salesInstallments.Where(s => s.SaleId == sale.SaleId).ToList().OrderBy(o => o.InstalmentNumber);
                    var acquirerAmount = 0.00m;

                    int i = 0;
                    foreach (var parc in aprcels)
                    {
                        var parItem = parcel.FirstOrDefault(p => p.InstalmentNumber == Convert.ToInt32(parc.Model.Parcela));
                        var dbparcel = salesInstallments.FirstOrDefault(s => s.SaleId == parItem.SaleId && s.InstalmentNumber == parItem.InstalmentNumber);

                        if (parItem != null)
                        {
                            dbparcel.AcquirerPrevisionDate = parc.Model.DataCredito;

                            if (dbparcel.SaleStatusId == 1 || dbparcel.SaleStatusId == 2)
                            {
                                if (status == "authorized")
                                {
                                    dbparcel.SaleStatusId = 2;
                                }
                            }

                            dbparcel.AcquirerAmount = dbparcel.InstalmentNumber == 1 ? item.Model.ValorLiquido : item.Model.ValorParcela;

                            acquirerAmount += Convert.ToDecimal(dbparcel.AcquirerAmount);

                            listUpdateSaleInstallment.Add(dbparcel);
                            //dbn.SaveChanges();
                        }

                        i++;
                    }

                    sale.AcquirerAmount = totalAmount;
                    sale.Spread = sale.AcquirerAmount - sale.NetAmount;

                    listUpdateSale.Add(sale);
                    ///dbn.SaveChanges();
                }
                #endregion

                #region Cancelamentos
                #endregion
            }

            companyDb.BulkUpdate(listUpdateSale, o => o.AllowDuplicateKeys = true);
            companyDb.BulkUpdate(listUpdateSaleInstallment, o => o.AllowDuplicateKeys = true);
        }

        public void Import(new_conciliationEntities db, Importer importer)
        {
            throw new NotImplementedException();
        }

        public void Import(new_conciliationEntities db, Importer importer, int fileId)
        {
            throw new NotImplementedException();
        }
        protected void ImportSale()
        {
            throw new NotImplementedException();
        }

        public void Import(string merchantId, WebhookModel webhookModel)
        {
            throw new NotImplementedException();
        }
    }
}
