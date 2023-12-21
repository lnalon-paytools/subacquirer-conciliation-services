using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using DateTimeExtensions;
using System.Data.Entity;
using DateTimeExtensions.WorkingDays;
using Nager.Date;
using Nager.Date.Extensions;
using SplitCommon.Models;
using SplitData;
using Z.EntityFramework.Plus;
using System.Text.RegularExpressions;

namespace SplitCommon.Services
{
    public class SaleService
    {

        public void SaveAcquirerSale(List<SaleAcquirer> saleAcquirerList)
        {
            var db = new SplitData.SplitDataEntities();

            db.BulkInsert(saleAcquirerList);
        }

        public List<SaleAcquirer> GetSalesAcquirer(List<string> nsuList)
        {
            var db = new SplitData.SplitDataEntities();
            var sales = db.SaleAcquirer.Where(s => nsuList.Contains(s.AcquirerTransactionKey)).ToList();

            return sales;
        }

        public SaleAcquirer CreateSaleAcquirer(SaleModel model)
        {
            var saleAcquirer = new SaleAcquirer
            {
                AcquirerTransactionKey = model.AcquirerTransactionKey,
                TransactionDate = model.TransactionDate,
                Tid = model.Tid,
                BrandId = model.BrandId,
                StatusReason = model.StatusReason,
                Amount = model.Amount,
                //NetAmount = model.NetAmount,
                //Fee = model.Fee,
                //AntecipationFee = model.Fee,
                SerialNumber = model.Terminal.SeriaNumber,
                GenerateSale = false,
                InstallmentQtd = model.InstallmentQtd,
                AcquirersId = model.AcquirersId,
                Mid = model.Mid
            };

            return saleAcquirer;
        }

        public Sale CreateSale(SaleModel model, int status, SplitData.SplitDataEntities db, bool findWithSerial, bool findWithLoginal, string from)
        {
            //var db = new SplitData.SplitDataEntities();

            int? nullInt = null;

            if (model.Amount <= 0)
                return null;


            var sale = new Sale
            {
                TerminalNsu = model.TerminalNsu,
                StatusReason = model.StatusReason,
                AuthorizationCode = model.AuthorizationCode,
                StartedAt = model.StartedAt,
                FinishedAt = model.FinishedAt,
                HolderName = model.HolderName,
                LastDigits = model.LastDigits,
                FirstDigits = model.FirstDigits,
                CardExpirationDate = model.CardExpirationDate,
                InstallmentQtd = model.InstallmentQtd,
                CardNumber = model.CardNumber,
                AcquirerTransactionKey = model.AcquirerTransactionKey,
                International = model.International,
                AuthorizedAmount = model.AuthorizedAmount,
                CapturedAmount = model.CapturedAmount,
                CashbackAmount = 0,
                AcquirerAmount = model.AcquirerAmount,
                TransactionDate = model.TransactionDate,
                AcquirerConfirmed = model.AcquirerConfirmed,
                AdmAmount = 0,
                Amount = model.Amount,
                Tid = model.Tid,
                CaptureMode = model.CaptureMode,
                IsFraud = model.IsFraud,
                BrandId = model.BrandId,
                SaleStatusId = status,

                AcquirerMerchantCodeId = model.AquirerLogical == null ? nullInt : model.AquirerLogical.AcquirerMerchantCodeId
            };

            if (!string.IsNullOrEmpty(model.CardNumber))
            {
                sale.LastDigits = model.CardNumber.Substring(model.CardNumber.Length - 4, 4);
                sale.FirstDigits = model.CardNumber.Substring(0, 6);
            }

            #region Bin

            if (!string.IsNullOrEmpty(sale.FirstDigits))
            {
                //var binCard = Convert.ToDouble(sale.FirstDigits);
                //var bin = db.Bins.FromCache().FirstOrDefault(b => b.Bin == binCard);

                //if (bin != null)
                //{
                //    sale.BinId = bin.BinId;
                //}
            }
            #endregion

            #region Merchant id

            var capture = db.CaptureMethodTerminals
                .Include(x=>x.Terminal)
                .AsNoTracking()
                .Select(x => new
                {
                    x.LogicalNumberId,
                    x.Terminal.SerialNumber,
                    x.Active,
                    x.DeactivateDate,
                    x.CaptureMethodId,
                    x.CaptureMethodTerminalsId,
                    x.TerminalId
                })
                .AsQueryable();

            if (findWithLoginal && !findWithSerial)
            {
                capture = capture.Where(t => t.LogicalNumberId == model.Terminal.LogicalNumber);

            }
            else
            if (findWithSerial && !findWithLoginal)
            {
                capture = capture.Where(t => t.SerialNumber == model.Terminal.SeriaNumber);
            }
            else
            if (findWithSerial && findWithLoginal)
            {
                capture = capture.Where(t => t.SerialNumber == model.Terminal.SeriaNumber || t.LogicalNumberId == model.Terminal.LogicalNumber);
            }

            var terminal = capture.FirstOrDefault(t => t.Active == true && t.DeactivateDate == null);

            if (terminal == null)
                return null;

            var affiliation = db.MerchantCaptureMethod
                .Include(x => x.ClientMerchants)
                .AsNoTracking()
                .Select(x => new 
                { 
                    x.ClientMerchants.TaxId, 
                    x.ClientMerchantId,
                    x.CaptureMethodId
                }).FirstOrDefault(a => a.CaptureMethodId == terminal.CaptureMethodId);

            if (affiliation == null)
                return null;

            var docTerminal = Regex.Replace(affiliation.TaxId, @"[^\d]", "");
            var docGateway = Regex.Replace(model.doc, @"[^\d]", "");

            if (!string.IsNullOrEmpty(docGateway))
            {
                docGateway = (docGateway.TrimStart('0')).PadLeft(14, '0');
                docTerminal = (docTerminal.TrimStart('0')).PadLeft(14, '0');
                //docGateway = docGateway.PadLeft(14, '0');
                //docTerminal = docTerminal.PadLeft(14, '0');

                if (docTerminal != docGateway)
                    return null;
            }

            sale.CaptureMethodTerminalsId = terminal.CaptureMethodTerminalsId;
            sale.ClientMerchantId = affiliation.ClientMerchantId;
            sale.CaptureMethodId = affiliation.CaptureMethodId;

            var trade = db.TradeRepresentativeClients
                .Where(x => x.ClientMerchantId == sale.ClientMerchantId && x.FinishDate == null)
                .Select(x => new
                {
                    x.TradeRepresentativeId,
                    x.TradeRepresentative.TradeRepresentativeGroupId
                })
                .FirstOrDefault();

            if (trade != null)
            {
                sale.TradeRepresentativeId = trade.TradeRepresentativeId;
                sale.TradeRepresentativeGroupId = trade.TradeRepresentativeGroupId;
            }


            #endregion

            #region Types
            sale.AcquirersId = model.AcquirersId;
            sale.PaymentGatewayId = model.PaymentGatewayId;
            sale.GatewayStatusId = model.GatewayStatusId;
            sale.AcquirerCodeId = model.AcquirerCodeId;
            sale.SaleTypeId = model.SaleTypeId;
            sale.BrandId = model.BrandId;
            #endregion

            #region Mdr
            var transactionProfile = db.TransactionProfile.FirstOrDefault(t => t.SaleTypeId == model.SaleTypeId
            && (model.InstallmentQtd >= t.InstalmentStart && model.InstallmentQtd <= t.InstalmentEnd));
            bool isPix = false;
            if (model.SaleTypeName == "pix")
            {
                transactionProfile = db.TransactionProfile.FirstOrDefault(t => t.SaleTypeId == model.SaleTypeId && (t.InstalmentStart == 0 && t.InstalmentEnd == 0));
                isPix = true;
            }

            if (transactionProfile == null)
                return null;

            var mdrNegotiation = db.MdrNegotiation.Include("Mdr").FirstOrDefault(n => n.CaptureMethodId == affiliation.CaptureMethodId && n.BrandId == sale.BrandId && n.Mdr.ProfileId == transactionProfile.ProfileId && n.EndDate == null);

            if (mdrNegotiation == null)
            {
                return null;
            }

            var mdrTax = Convert.ToDecimal(((model.Amount * (mdrNegotiation.Mdr.Charging / 100)) / 100) * (100 - mdrNegotiation.Discount));

            var merc = mdrNegotiation.MerchantCaptureMethod;

            if (merc.MinimumTariffAmount.HasValue)
            {
                if (mdrTax < merc.MinimumTariffAmount.Value)

                    mdrTax = merc.MinimumTariffAmount.Value;
            }



            var netAmountCalculated = Convert.ToDecimal(model.Amount - (mdrTax));

            sale.MdrNegotiationId = mdrNegotiation.MdrNegotiationId;
            sale.Spread = 0;

            //if (decimal.Round(mdrTax, 2) < affiliation.MinimumTariffAmount)
            //{
            //    mdrTax = Convert.ToDecimal(affiliation.MinimumTariffAmount);
            //}

            sale.Fee = decimal.Round(mdrTax, 2);
            sale.NetAmount = decimal.Round(netAmountCalculated, 2);
            #endregion

            #region  Spread

            if (model.AcquirerAmount != 0)
            {
                sale.AcquirerAmount = model.AcquirerAmount;
                sale.Spread = (model.AcquirerAmount - sale.NetAmount);
            }

            #endregion

            var grossamountInstalment = ReturnAmount(Convert.ToDecimal(sale.Amount), model.InstallmentQtd);
            var netamountInstalment = ReturnAmount(Convert.ToDecimal(sale.NetAmount), model.InstallmentQtd);

            #region Installments

            int vAmount = 0;
            if (isPix)
            {
                sale.AcquirerAmount = sale.Amount - 0.12m;
                sale.Spread = (sale.AcquirerAmount - sale.NetAmount);

            }

            for (var i = 1; i < model.InstallmentQtd + 1; i++)
            {
                var previsionDate = Convert.ToDateTime(sale.TransactionDate, new CultureInfo("pt-BR")).AddDays((int)mdrNegotiation.Mdr.DaysToPay * i);
                var dateBusiness = GetNextWorkingDay(previsionDate);



                var saleInstalment = new SaleInstallment
                {
                    GrossAmount = Convert.ToDecimal(grossamountInstalment[vAmount]),
                    NetAmount = Convert.ToDecimal(netamountInstalment[vAmount]),
                    PrevisionPaymentDate = dateBusiness,

                    AcquirerAmount = sale.AcquirerAmount,
                    InstalmentNumber = i,
                    SaleStatusId = status,
                    AuthorizationCode = model.AuthorizationCode,
                    nsu = model.AcquirerTransactionKey,
                    AcquirerAntecipatedAmount = 0,
                    AntecipatedAmount = 0,
                    CashbackAmount = 0
                };

                if (model.InstallmentPrevision != null)
                {
                    var acquirerPrevision = model.InstallmentPrevision.FirstOrDefault(t => t.InstallmentNumber == i);

                    saleInstalment.AcquirerPrevisionDate = Convert.ToDateTime(acquirerPrevision.PrevisionDate);
                }

                if (model.InstallmentAcquirerAmount != 0)
                {
                    saleInstalment.AcquirerAmount = model.InstallmentAcquirerAmount;
                }



                sale.SaleInstallment.Add(saleInstalment);
                var historial = new SaleStatusHistorical
                {
                    SaleInstallment = saleInstalment,
                    SaleStatusId = saleInstalment.SaleStatusId.Value,
                    UpdateTime = DateTime.Now.ToBrazilDateTime(),
                    Description = $"Alterado por {from}"
                };

                sale.SaleStatusHistorical.Add(historial);
                vAmount++;
            }

            #endregion
            var ass = DateTime.Now.ToBrazilDateTime();
            db.Terminal
       .Where(x => x.TerminalId == terminal.TerminalId)
       .Update(x => new Terminal { LastSaleDate = DateTime.Now.ToBrazilDateTime() });
            //sale.ExpirationDate = sale.SaleInstallment.Select(x => x.PrevisionPaymentDate).Max();

            return sale;
        }

        public ArrayList ReturnAmount(decimal valor, int parcelas)
        {
            var varParcelas = new ArrayList();

            var quantidadeDeDecimais = 2;

            // Divide sempre arredondando para baixo
            var pow = (decimal)Math.Pow(10, quantidadeDeDecimais);
            var valorParcelas = Math.Truncate(valor / parcelas * pow) / pow;

            // Pega o valor da ultima parcela
            var valorUltimaParcela = valor - (valorParcelas * (parcelas - 1));

            varParcelas.Add(valorUltimaParcela);

            for (var i = 0; i < parcelas - 1; i++)
            {
                varParcelas.Add(valorParcelas);
            }

            return varParcelas;
        }

        public Sale UpdateSale(SaleModel saleModel)
        {
            throw new NotImplementedException();
        }

        public List<Sale> GetSales(List<string> nsuList)
        {
            var db = new SplitData.SplitDataEntities();
            var sales = db.Sale.Where(s => nsuList.Contains(s.AcquirerTransactionKey)).ToList();

            return sales;
        }

        private DateTime GetNextWorkingDay(DateTime date)
        {
            while (date.IsHoliday(new WorkingDayCultureInfo("pt-BR")) || date.IsWeekend(CountryCode.BR))
            {
                date = date.AddDays(1);
            }

            return date;
        }
    }
}
