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
using System.Text;

namespace RedeReader.Files
{
    [FileType("EEVD", "TRANSAÇÕES REALIZADAS COM CARTÕES DE DÉBITO", 4, "ARQUIVO GERAL DE OPERACOES ACQUIRER")]
    public class DebitoFile : AbstractTypeFile, ITypeFile
    {
        //public Header002Credito Header { get; set; }
        //public List<RegistroRequest005> RegistroRequest005 { get; set; }
        //public List<RegistroRvRotativo006> RegistroRvRotativo006 { get; set; }
        //public List<CVNsuRotativo008> CVNsuRotativo008 { get; set; }//esse
        //public List<RegistroRvParceladoSemJuros010> RegistroRvParceladoSemJuros010 { get; set; }
        //public List<ParcelasParceladoSemJuros014> ParcelasParceladoSemJuros014 { get; set; }
        //public List<CVnsuParcelado012> CVnsuParcelado012 { get; set; }//esse
        //public Trailer028Credito Trailer { get; set; }

        public List<Registro05> Registro05 { get; set; }//esse

        public DebitoFile(List<RecordEdi> lines) : base(lines)
        {
            //Header = GetRecord<Header002Credito>();
            //Trailer = GetRecord<Trailer028Credito>();

            //RegistroRequest005 = GetRecords<RegistroRequest005>();
            //RegistroRvRotativo006 = GetRecords<RegistroRvRotativo006>();
            //CVNsuRotativo008 = GetRecords<CVNsuRotativo008>();
            //RegistroRvParceladoSemJuros010 = GetRecords<RegistroRvParceladoSemJuros010>();
            //ParcelasParceladoSemJuros014 = GetRecords<ParcelasParceladoSemJuros014>();
            Registro05 = GetRecords<Registro05>();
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
            Z.EntityFramework.Extensions.LicenseManager.AddLicense("3197;101-veripag.com.br", "6c860078-2c00-9dc6-f1c1-b1f119e7b60f");

            var dbn = new SplitData.SplitDataEntities();
            var saleService = new SplitCommon.Services.SaleService();
            var connectionString = $"metadata=res://*/Model.csdl|res://*/Model.ssdl|res://*/Model.msl;provider=System.Data.SqlClient;provider connection string=\"data source=veripag-split-br-so.database.windows.net;initial catalog={"backoffice_uaipaguei"};user id=veripag;password=JaiQfOc^yM3p;MultipleActiveResultSets=True;App=Rede\"";
            var companyDb = new SplitData.SplitDataEntities(connectionString);
            var brands = dbn.Brand.ToList();

            var listSalInsert = new List<SplitData.Sale>();

            var nsus = Registro05.Select(t => t.Model.numero_cv).ToList();
            var nsusInt = Registro05.Select(t => Convert.ToInt32(t.Model.numero_cv).ToString()).ToList();
            var sales = dbn.Sale.Where(s => nsus.Contains(s.AcquirerTransactionKey)).ToList();
            var salesids = sales.Select(t => t.SaleId).ToList();
            var salesinst = dbn.SaleInstallment.Where(r => salesids.Contains(r.SaleId)).ToList();

            var saveInst = new List<SplitData.SaleInstallment>();
            var saveSale = new List<SplitData.Sale>();

            foreach (var item in Registro05)
            {
                try
                {
                    if (item.Model.numero_terminal == "RL000080")
                    {
                        var testee = "";
                    }
                    else
                    {
                        //continue;
                    }

                    if (item.Model.numero_cv.Contains("000016760715"))
                    {
                        var testee = "";
                    }
                    else
                    {
                        //continue;
                    }


                    Console.WriteLine(item.Model.numero_cv);

                    var brand = "";

                    switch (item.Model.bandeira)
                    {
                        case "0":
                            brand = " Outras";
                            break;
                        case "1":
                            brand = "MasterCard";
                            break;
                        case "2":
                            brand = "Diners";
                            break;
                        case "3":
                            brand = "Visa";
                            break;
                        case "4":
                            brand = "Cabal";
                            break;
                        case "5":
                            brand = "Hipercard";
                            break;
                        case "6":
                            brand = "Sorocred";
                            break;
                        case "7":
                            brand = "CUP";
                            break;
                        case "8":
                            brand = "Credsystem";
                            break;
                        case "9":
                            brand = "Sicredi";
                            break;
                        case "A":
                            brand = "Avista";
                            break;
                        case "E":
                            brand = "Elo";
                            break;
                        case "B":
                            brand = "Banescard";
                            break;
                        case "J":
                            brand = "JCB";
                            break;
                        case "X":
                            brand = "Amex";
                            break;
                        case "Z":
                            brand = "Credz";
                            break;
                    }

                    //var nsuNormalized = item.Model.numero_cv.Length< 12 ? item.Model.numero_cv.TrimStart('0').PadLeft(9, '0'): item.Model.numero_cv;
                    //var nsuint = Convert.ToInt32(item.Model.numero_cv).ToString();
                    var sale = sales.FirstOrDefault(s => s.AcquirerTransactionKey == item.Model.numero_cv  && (s.TransactionDate.Value.Year == item.Model.data_cv.Year && s.TransactionDate.Value.Month == item.Model.data_cv.Month && s.TransactionDate.Value.Day == item.Model.data_cv.Day));
                    if (sale != null)
                    {
                        var parcel = salesinst.Where(s => s.SaleId == sale.SaleId).ToList();
                        var acquirerAmount = 0.00m;

                        var parItem = parcel.FirstOrDefault(p => p.InstalmentNumber == 1);
                        var dbparcel = salesinst.FirstOrDefault(s =>
                            s.SaleId == parItem.SaleId && s.InstalmentNumber == parItem.InstalmentNumber);

                        if (parItem != null)
                        {
                            dbparcel.AcquirerPrevisionDate =
                                Convert.ToDateTime(item.Model.data_credito);
                            if (dbparcel.SaleStatusId == 1 || dbparcel.SaleStatusId == 2 || dbparcel.SaleStatusId == 7 || dbparcel.SaleStatusId == 4)
                            {
                                dbparcel.SaleStatusId = 2;
                            }
                            dbparcel.AcquirerAmount = item.Model.total_liquido;

                            acquirerAmount += Convert.ToDecimal(dbparcel.AcquirerAmount);

                            saveInst.Add(dbparcel);
                            //dbn.SaveChanges();
                        }

                        sale.AcquirerAmount = acquirerAmount;
                        saveSale.Add(sale);

                        //dbn.SaveChanges();
                    }
                    else
                    {
                        var brandDb = brands.FirstOrDefault(b => brand.ToLower() == b.Name.ToLower() && b.Active == true);

                        if (brandDb == null)
                        {
                            brandDb = brands.FirstOrDefault(b => b.BrandId == 2028 || b.BrandId == 2027);
                        }

                        var capture = "";

                        switch (item.Model.tipo_captura)
                        {
                            case "1":
                                capture = "Manual";
                                break;
                            case "2":
                                capture = "POS";
                                break;
                            case "3":
                                capture = "PDV";
                                break;
                            case "4":
                                capture = "TO";
                                break;
                            case "5":
                                capture = "Internet";
                                break;
                            case "6":
                                capture = "Leitordetrilha";
                                break;
                            case "9":
                                capture = "Outros";
                                break;
                        }

                        var saleModel = new SaleModel()
                        {
                            //SaleAcquirerId = acquierSale.SaleAcquirerId,
                            InstallmentQtd = 1,
                            AcquirerAmount = item.Model.total_liquido,
                            InstallmentAcquirerAmount = item.Model.total_liquido,
                            AcquirerAntecipatedAmount = 0,
                            AcquirerCodeId = null,
                            AcquirerConfirmed = false,
                            AcquirerPayDate = null,
                            AcquirerTransactionKey = item.Model.numero_cv,
                            Amount = item.Model.valor_bruto,
                            AcquirersId = 13,
                            AuthorizationCode = item.Model.numero_resumo_vendas,
                            AuthorizedAmount = item.Model.valor_bruto,
                            AuthorizedDate = item.Model.data_cv,
                            BrandId = brandDb.BrandId,
                            CaptureMode = capture,
                            CapturedAmount = item.Model.valor_bruto,
                            CardExpirationDate = capture,
                            //GatewayStatusId = saleGateway?.GatewayStatusId,
                            CardNumber = item.Model.numero_cartao,
                            TransactionDate = item.Model.data_cv,
                            CashbackAmount = 0,
                            FinishedAt = item.Model.data_cv,
                            FirstDigits = "",
                            HolderName = "",
                            International = false,
                            IsFraud = false,
                            LastDigits = "",
                            Mid = item.Model.numero_terminal,
                            //PaymentGatewayId = saleGateway?.PaymentGatewayId,
                            RefundDate = null,
                            SaleOrigemId = null,
                            SaleTypeId = 1,
                            StartedAt = item.Model.data_cv,
                            StatusReason = "",
                            TerminalNsu = "",
                            Tid = "",
                            Terminal = new TerminalLogical()
                            {
                                LogicalNumber = item.Model.numero_terminal,
                                SeriaNumber = item.Model.numero_terminal,
                                TerminalType = ""
                            },
                            Acquirer = new AcquirerModel()
                            {
                                AcquirerName = ""

                            },
                        };

                        var statusid = 2;

                        //if (item.Model.status_transacao != "01")
                        //{
                        //    statusid = 4;
                        //}

                        var saleGenerated = saleService.CreateSale(saleModel, statusid, companyDb, false, true);

                        if (saleGenerated != null)
                        {
                            listSalInsert.Add(saleGenerated);
                        }
                    }

                    //var teste = client.V1GatewayProcessPostWithHttpMessagesAsync(new GatewayConfirmModel()
                    //{
                    //    Amount = Convert.ToDouble(item.Model.valor_bruto),
                    //    ConciliationId = "",
                    //    Currency = "",
                    //    Date = item.Model.data_cv,
                    //    LogicalNumber = item.Model.numero_terminal,
                    //    NetAmount = Convert.ToDouble(item.Model.total_liquido),
                    //    Nsu = item.Model.numero_cv,
                    //    PaymentId = item.Model.numero_cv,
                    //    AcquirerPrevisionDate = item.Model.data_credito,
                    //    PaymentMethod = "",
                    //    SellerTaxId = "",
                    //    SerialNumber = item.Model.numero_terminal,
                    //    Status = "authorized",
                    //    TaxId = item.Model.n_filiacao_ponto_venda,
                    //    CreditCardPayment = new SplitApi.Models.CreditCardPaymentModel()
                    //    {
                    //        AutorizationCode = item.Model.numero_cv,
                    //        //Bin = item.Model.Bin ?? "",
                    //        Brand = brand.ToLower(),
                    //        CardHolder = "",
                    //        ExpirantionDate = "",
                    //        FinancialInstitution = "rede",
                    //        Installments = 1,
                    //        Last4 = "",
                    //        Number = item.Model.numero_cv,
                    //        PaymentCode = item.Model.numero_cv,
                    //        Type = "debit"
                    //    }
                    //})
                    //.GetAwaiter().GetResult();

                    //Console.WriteLine(teste.Response.StatusCode);
                }
                catch (Exception ex)
                {
                }
            }

            dbn.BulkUpdate(saveInst, o => o.AllowDuplicateKeys = true);
            dbn.BulkUpdate(saveSale, o => o.AllowDuplicateKeys = true);

            companyDb.BulkInsert(listSalInsert, o =>
            {
                o.IncludeGraph = true;
                o.UnsafeMode = true;
            });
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
