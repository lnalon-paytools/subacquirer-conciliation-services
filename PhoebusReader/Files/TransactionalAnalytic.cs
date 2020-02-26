using BaseReader.Edi;
using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using BaseReader.Bus;
using BaseReader.Context;
using BaseReader.Models;
using PhoebusReader.Lines;

namespace PhoebusReader.Files
{
    [FileType("AT1.2", "PHOEBUS", 0, "ANALÍTICO TRANSACIONAL")]
    public class TransactionalAnalytic : AbstractTypeFile, ITypeFile
    {
        public List<RegistroVendas> Sales { get; set; }

        public TransactionalAnalytic(List<RecordEdi> lines) : base(lines)
        {
            Sales = GetRecords<RegistroVendas>();
        }

        public void Import()
        {
            var db = new BaseReader.Context.new_conciliationEntities();
            var bus = new BusHelper();

            var cancelamentos = Sales.Where(c => c.Model.TipoTransacao == "004").ToList();
            //var preAut = Sales.Where(c => c.Model.TipoTransacao == "006").ToList();

            var list = new List<PaymentGatewayTransaction>();

            foreach (var item in Sales.Where(c => c.Model.TipoTransacao != "004").ToList())
            {
                //string utf8_String = item.Model.DescricaoTipoTransacao;
                //byte[] bytes = Encoding.Default.GetBytes(utf8_String);
                //utf8_String = Encoding.UTF8.GetString(bytes);
                //Cr�dito
                //D�bito

                if (item.Model.IdentificacaoTransacao == "43470817329611")
                {
                    var teste = "";
                }

                var saleExis = db.PaymentGatewayTransaction.Any(p => p.Nsu == item.Model.IdentificacaoTransacao);

                if (!saleExis)
                {
                    var matchFileNumber = new Regex(@"Crédito|Credito|Débito|Cridito|Dibito|DC\)bito|CrC\)dito");
                    var matchFile = matchFileNumber.Match(item.Model.DescricaoTipoTransacao);

                    var typet = "";

                    switch (matchFile.Value)
                    {
                        case "Crédito":
                            typet = "credit";
                            break;
                        case "Credito":
                            typet = "credit";
                            break;
                        case "Cridito":
                            typet = "credit";
                            break;
                        case "CrC)dito":
                            typet = "credit";
                            break;
                        case "Débito":
                            typet = "debit";
                            break;
                        case "Debito":
                            typet = "debit";
                            break;
                        case "Dibito":
                            typet = "debit";
                            break;
                        case "DC)bito":
                            typet = "debit";
                            break;
                        default:
                            typet = "";
                            break;
                    }

                    var startTransaction = DateTime.ParseExact(item.Model.DataInicioTransacao, "dd/MM/yyyy HH:mm:ss", null);

                    //var clientTransaction = new PaymentGatewayTransaction()
                    //{
                    //    Amount = item.Model.ValorTransacao,
                    //    CurrencyId = 1,
                    //    Date = startTransaction,
                    //    ShopId = item.Model.IdentificacaoLojista,
                    //    Source = typet,
                    //    TransactionId = Guid.NewGuid(),
                    //    Id = item.Model.IdentificacaoTransacao ?? " ",
                    //    Nsu = item.Model.IdentificacaoTransacao,
                    //    Terminal = item.Model.NumeroSerieTerminalFisico,
                    //    Reconciled = false,
                    //    PaymentGatewayid = 5,
                    //    Installments = item.Model.QtdParcelas,
                    //    AcquirerId = item.Model.NomeAdquirente?.AcquirerId,
                    //    AutorizationCode = item.Model.CodAutorizacao,
                    //    BinId = item.Model.NCartaoMascarado?.Bin.BinId,
                    //    BrandId = item.Model.NomeBandeira?.BrandId,
                    //    TransactionStatusId = (item.Model.SituacaoTransacao == "00") ? 1 : 2,
                    //    CompanyId = ""
                    //};

                    //list.Add(clientTransaction);
                }
            }

            //db.ClientTransaction.AddRange(list);
            //db.SaveChanges();

            #region Split Webhook
            //var webHookList = new List<SplitTransactionWebHookGateway>();

            //foreach (var item in list.Where(t => t.TransactionStatusId == 1))
            //{
            //    var itemHook = new SplitTransactionWebHookGateway
            //    {
            //        CompanyId = "",
            //        Send = true,
            //        SendDate = DateTime.UtcNow,
            //        TransactionId = item.TransactionId
            //    };

            //    webHookList.Add(itemHook);
            //}

            //db.SplitTransactionWebHookGateway.AddRange(webHookList);
            //db.SaveChanges();

            //foreach (var item in webHookList)
            //{
            //    bus.SendToBus(item.SplitWebHookTransactionId, "conciliation-split-webhook");
            //}

            #endregion
        }

        public void Import( new_conciliationEntities db)
        {
            throw new NotImplementedException();
        }

        public void Import(new_conciliationEntities db, Importer importer)
        {
            throw new NotImplementedException();
        }

        public void Import(new_conciliationEntities db, Importer importer, int fileId)
        {
            throw new NotImplementedException();
        }

        public void Import(string merchantId, WebhookModel webhookModel)
        {
            throw new NotImplementedException();
        }
    }
}
