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
            Z.EntityFramework.Extensions.LicenseManager.AddLicense("3197;101-veripag.com.br", "6c860078-2c00-9dc6-f1c1-b1f119e7b60f");

            var dbn = new SplitData.SplitDataEntities();
            var saleService = new SplitCommon.Services.SaleService();
            var connectionString = $"metadata=res://*/Model.csdl|res://*/Model.ssdl|res://*/Model.msl;provider=System.Data.SqlClient;provider connection string=\"data source=veripag-split-br-so.database.windows.net;initial catalog={"backoffice_uaipaguei"};user id=veripag;password=JaiQfOc^yM3p;MultipleActiveResultSets=True;App=Rede\"";
            var companyDb = new SplitData.SplitDataEntities(connectionString);
            var brands = dbn.Brand.ToList();

            var listSalInsert = new List<SplitData.Sale>();
            {


                var nsus = CVNsuRotativo008.Select(t =>  t.Model.numero_cv_nsu).ToList();
                //var nsusInt = CVNsuRotativo008.Select(t => Convert.ToInt32(t.Model.numero_cv_nsu).ToString()).ToList();
                var sales = dbn.Sale.Where(s => nsus.Contains(s.AcquirerTransactionKey) ).ToList();
                var salesids = sales.Select(t => t.SaleId).ToList();
                var salesinst = dbn.SaleInstallment.Where(r => salesids.Contains(r.SaleId)).ToList();


                var saveInst = new List<SplitData.SaleInstallment>();
                var saveSale = new List<SplitData.Sale>();


                foreach (var item in CVNsuRotativo008)
                {
                    //try
                    //{
                    //continue;

                    Console.WriteLine(item.Model.numero_cv_nsu);


                    if (item.Model.numero_cv_nsu.Contains("3460431"))
                    {
                        var testee = "";
                    }
                    else
                    {
                        //continue;
                    }

                    var dataPrevisao = RegistroRvRotativo006.Where(t => t.Model.numero_RV == item.Model.numero_RV).FirstOrDefault();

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

                    //var nsuNormalized = item.Model.numero_cv_nsu.Length < 12 ? item.Model.numero_cv_nsu.TrimStart('0').PadLeft(9, '0') : item.Model.numero_cv_nsu;
                    //var nsuint = Convert.ToInt32(item.Model.numero_cv_nsu).ToString();
                    var sale = sales.FirstOrDefault(s => s.AcquirerTransactionKey == item.Model.numero_cv_nsu  && (s.TransactionDate.Value.Year == item.Model.data_cv_nsu_ddmmaaaa.Year && s.TransactionDate.Value.Month == item.Model.data_cv_nsu_ddmmaaaa.Month && s.TransactionDate.Value.Day == item.Model.data_cv_nsu_ddmmaaaa.Day));
                    if (sale != null)
                    {
                        var parcel = salesinst.Where(s => s.SaleId == sale.SaleId).ToList();
                        var acquirerAmount = 0.00m;

                        var parItem = parcel.FirstOrDefault(p => p.InstalmentNumber == 1);
                        var dbparcel = salesinst.FirstOrDefault(s => s.SaleId == parItem.SaleId && s.InstalmentNumber == parItem.InstalmentNumber);

                        if (parItem != null)
                        {
                            dbparcel.AcquirerPrevisionDate =
                                Convert.ToDateTime(dataPrevisao.Model.data_credito_ddmmaaaa);
                            if (dbparcel.SaleStatusId == 1 || dbparcel.SaleStatusId == 2 || dbparcel.SaleStatusId == 7 || dbparcel.SaleStatusId == 4)
                            {
                                dbparcel.SaleStatusId = 2;
                            }
                            dbparcel.AcquirerAmount = item.Model.valor_liquido;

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
                            AcquirerAmount = item.Model.valor_liquido,
                            InstallmentAcquirerAmount = item.Model.valor_liquido,
                            AcquirerAntecipatedAmount = 0,
                            AcquirerCodeId = null,
                            AcquirerConfirmed = false,
                            AcquirerPayDate = null,
                            AcquirerTransactionKey = item.Model.numero_cv_nsu,
                            Amount = item.Model.valor_cv_nsu,
                            AcquirersId = 13,
                            AuthorizationCode = item.Model.numero_autorizacao,
                            AuthorizedAmount = item.Model.valor_cv_nsu,
                            AuthorizedDate = item.Model.data_cv_nsu_ddmmaaaa,
                            BrandId = brandDb.BrandId,
                            CaptureMode = capture,
                            CapturedAmount = item.Model.valor_cv_nsu,
                            CardExpirationDate = capture,
                            //GatewayStatusId = saleGateway?.GatewayStatusId,
                            CardNumber = item.Model.numero_cartao,
                            TransactionDate = item.Model.data_cv_nsu_ddmmaaaa,
                            CashbackAmount = 0,
                            FinishedAt = item.Model.data_cv_nsu_ddmmaaaa,
                            FirstDigits = "",
                            HolderName = "",
                            International = false,
                            IsFraud = false,
                            LastDigits = "",
                            Mid = item.Model.numero_terminal,
                            //PaymentGatewayId = saleGateway?.PaymentGatewayId,
                            RefundDate = null,
                            SaleOrigemId = null,
                            SaleTypeId = 2,
                            StartedAt = item.Model.data_cv_nsu_ddmmaaaa,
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

                        if (item.Model.status_cv_nsu_4 != "000")
                        {
                            statusid = 4;
                        }

                        var saleGenerated = saleService.CreateSale(saleModel, statusid, companyDb, false, true);

                        if (saleGenerated != null)
                        {
                            listSalInsert.Add(saleGenerated);
                        }
                    }

                    //cli.PostAsync(new AquirerClient.GatewayConfirmModel()
                    //{
                    //    Amount = Convert.ToDouble(item.Model.valor_cv_nsu),
                    //    Conciliation_id  = "",
                    //    Currency = "",
                    //    Date = item.Model.data_cv_nsu_ddmmaaaa,
                    //    Logical_number = item.Model.numero_terminal,
                    //    Net_amount  = Convert.ToDouble(item.Model.valor_liquido),
                    //    Nsu = nsuNormalized,
                    //    Payment_id  = nsuNormalized,
                    //    Acquirer_prevision_date = dataPrevisao.Model.data_credito_ddmmaaaa,
                    //    Payment_method = "",
                    //    Seller_tax_id  = "",

                    //    Serial_number = item.Model.numero_terminal,
                    //    Status = "authorized",
                    //    Tax_id = item.Model.numero_pv,
                    //    Credit_card_payment  = new AquirerClient.CreditCardPaymentModel()
                    //    {
                    //        Autorization_code  = nsuNormalized,
                    //        //Bin = item.Model.Bin ?? "",
                    //        Brand = brand.ToLower(),
                    //        Card_holder =  "",
                    //        Expirantion_date = "",
                    //        Financial_institution = "rede",
                    //        Installments = 1,
                    //        Last4 = "",
                    //        Number = item.Model.numero_cv_nsu,
                    //        Payment_code  = item.Model.numero_cv_nsu,
                    //        Type = "credit"
                    //    }
                    //}, apikey)
                    //.GetAwaiter().GetResult();

                    //Console.WriteLine(teste.Response.StatusCode);
                    //}
                    //catch (Exception ex)
                    //{
                    //    Console.WriteLine("Badrequest");
                    //}
                }

                dbn.BulkUpdate(saveInst, o => o.AllowDuplicateKeys = true);
                dbn.BulkUpdate(saveSale, o => o.AllowDuplicateKeys = true);


            }

            //var etstete = CVnsuParcelado012.Where(m => m.Model.numero_cv_nsu == "000251720772").Any();

            //if (etstete)
            //{
            //    var tetetete = "000251720772";
            //}



            if (true)
            {
                var nsus = CVnsuParcelado012.Select(t =>  t.Model.numero_cv_nsu).ToList();
                //var nsusInt = CVnsuParcelado012.Select(t => Convert.ToInt32(t.Model.numero_cv_nsu).ToString()).ToList();
                var sales = dbn.Sale.Where(s => nsus.Contains(s.AcquirerTransactionKey)).ToList();
                var salesids = sales.Select(t => t.SaleId).ToList();
                var salesinst = dbn.SaleInstallment.Where(r => salesids.Contains(r.SaleId)).ToList();

                var saveInst = new List<SplitData.SaleInstallment>();
                var saveSale = new List<SplitData.Sale>();


                //var etsttete = nsus.Where(c => c == "000002632093").ToList();
                //var etetetetete = sales.Where(f => f.AcquirerTransactionKey == "000002632093").ToList();
                //var testeee12 = CVnsuParcelado012.Where(y => y.Model.numero_rv.Contains("000002632093")).ToList();
                //var testeee14 = RegistroRvParceladoSemJuros010.Where(y => y.Model.numero_rv.Contains("000002632093")).ToList();
                //var testeee10 = ParcelasParceladoSemJuros014.Where(y => y.Model.numero_rv.Contains("093649025")).ToList();

                foreach (var item in CVnsuParcelado012)
                {
                    try
                    {
                        Console.WriteLine(item.Model.numero_cv_nsu);

                        var parcelas = ParcelasParceladoSemJuros014.Where(t => t.Model.numero_rv == item.Model.numero_rv && t.Model.numero_parcelas <= item.Model.numero_parcelas).ToList();

                        //var testee3 = RegistroRvParceladoSemJuros010.Where(t => t.Model.numero_rv == item.Model.numero_rv).ToList();

                        if (item.Model.numero_terminal == "RL000080")
                        {
                            var testee = "";
                        }
                        else
                        {
                            //continue;
                        }

                        if (item.Model.numero_cv_nsu.Contains("3460431"))
                        {
                            var testee = "";
                        }
                        else
                        {
                            //continue;
                        }

                        var dataPrevisao = RegistroRvParceladoSemJuros010.Where(t => t.Model.numero_rv == item.Model.numero_rv).FirstOrDefault();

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
                                brand = "Diners Club";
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
                                brand = " Credsystem";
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

                        var etsteee = sales.Where(t => t.AcquirerTransactionKey == "000002632093").ToList();

                       // var nsuNormalized = item.Model.numero_cv_nsu.Length < 12 ? item.Model.numero_cv_nsu.TrimStart('0').PadLeft(9, '0') : item.Model.numero_cv_nsu;
                       // var nsuint = Convert.ToInt32(item.Model.numero_cv_nsu).ToString();
                        var sale = sales.FirstOrDefault(s => s.AcquirerTransactionKey == item.Model.numero_cv_nsu && (s.TransactionDate.Value.Year == item.Model.data_cv_nsu.Year && s.TransactionDate.Value.Month == item.Model.data_cv_nsu.Month && s.TransactionDate.Value.Day == item.Model.data_cv_nsu.Day));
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
                                    if (dbparcel.SaleStatusId == 1 || dbparcel.SaleStatusId == 2 || dbparcel.SaleStatusId == 7 || dbparcel.SaleStatusId == 4)
                                    {
                                        dbparcel.SaleStatusId = 2;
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

                            saveSale.Add(sale);
                            ///dbn.SaveChanges();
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
                                InstallmentQtd = item.Model.numero_parcelas,
                                AcquirerAmount = item.Model.valor_liquido_cv_nsu,
                                InstallmentAcquirerAmount = item.Model.valor_liquido_demais_parcelas,
                                AcquirerAntecipatedAmount = 0,
                                AcquirerCodeId = null,
                                AcquirerConfirmed = false,
                                AcquirerPayDate = null,
                                AcquirerTransactionKey = item.Model.numero_cv_nsu,
                                Amount = item.Model.valor_cv_nsu,
                                AcquirersId = 13,
                                AuthorizationCode = item.Model.numero_autorizacao,
                                AuthorizedAmount = item.Model.valor_cv_nsu,
                                AuthorizedDate = item.Model.data_cv_nsu,
                                BrandId = brandDb.BrandId,
                                CaptureMode = capture,
                                CapturedAmount = item.Model.valor_cv_nsu,
                                CardExpirationDate = capture,
                                //GatewayStatusId = saleGateway?.GatewayStatusId,
                                CardNumber = item.Model.numero_cartao,
                                TransactionDate = item.Model.data_cv_nsu ,
                                CashbackAmount = 0,
                                FinishedAt = item.Model.data_cv_nsu,
                                FirstDigits = "",
                                HolderName = "",
                                International = false,
                                IsFraud = false,
                                LastDigits = "",
                                Mid = item.Model.numero_terminal,
                                //PaymentGatewayId = saleGateway?.PaymentGatewayId,
                                RefundDate = null,
                                SaleOrigemId = null,
                                SaleTypeId = 2,
                                StartedAt = item.Model.data_cv_nsu,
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

                            if (item.Model.status_cv_nsu_1 != "000")
                            {
                                statusid = 4;
                            }

                            var saleGenerated = saleService.CreateSale(saleModel, statusid, companyDb, false, true);

                            if (saleGenerated != null)
                            {
                                listSalInsert.Add(saleGenerated);
                            }
                        }



                        //cli.PostAsync(new AquirerClient.GatewayConfirmModel()
                        //{
                        //    Amount = Convert.ToDouble(item.Model.valor_cv_nsu),
                        //    Conciliation_id = "",
                        //    Currency = "",
                        //    Date = item.Model.data_cv_nsu,
                        //    Logical_number = item.Model.numero_terminal,
                        //    Net_amount = Convert.ToDouble(item.Model.valor_liquido_cv_nsu),
                        //    Nsu = item.Model.numero_cv_nsu,
                        //    Payment_id = item.Model.numero_cv_nsu,
                        //    Acquirer_prevision_date = dataPrevisao.Model.data_credito_primeira_parcela,
                        //    Payment_method = "",
                        //    Seller_tax_id = "",

                        //    Serial_number = item.Model.numero_terminal,
                        //    Status = "authorized",
                        //    Tax_id = item.Model.numero_pv,
                        //    Credit_card_payment = new AquirerClient.CreditCardPaymentModel()
                        //    {
                        //        Autorization_code = item.Model.numero_cv_nsu,
                        //        //Bin = item.Model.Bin ?? "",
                        //        Brand = brand.ToLower(),
                        //        Card_holder = "",
                        //        Expirantion_date = "",
                        //        Financial_institution = "rede",
                        //        Installments = 1,
                        //        Last4 = "",
                        //        Number = item.Model.numero_cv_nsu,
                        //        Payment_code = item.Model.numero_cv_nsu,
                        //        Type = "credit"
                        //    }
                        //}, apikey)
                        //.GetAwaiter().GetResult();

                        //Console.WriteLine(teste.Response.StatusCode);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Badrequest");
                    }
                }

                dbn.BulkUpdate(saveInst, o => o.AllowDuplicateKeys = true);
                dbn.BulkUpdate(saveSale, o => o.AllowDuplicateKeys = true);
            }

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
