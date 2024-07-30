using DateTimeExtensions;
using DateTimeExtensions.WorkingDays;
using Nager.Date;
using Nager.Date.Extensions;
using SplitCommon.Models;
using SplitData.DbContexts;
using System;
using System.Collections;
using System.Data.Entity;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Z.EntityFramework.Plus;

namespace SplitCommon.Services
{
    public class SaleService
    {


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

        public Sale CreateSale(SaleModel model, int status, SplitDataEntities db, bool findWithSerial, bool findWithLoginal, string from)
        {
            if (model.Amount <= 0)
                return null;

            model.CardNumber = (model.CardNumber ?? "").TrimStart('0');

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

                AcquirerMerchantCodeId = model.AquirerLogical == null ? (int?)null : model.AquirerLogical.AcquirerMerchantCodeId
            };

            if (!string.IsNullOrEmpty(model.CardNumber))
            {
                sale.LastDigits = model.CardNumber.Substring(model.CardNumber.Length - 4, 4);
                sale.FirstDigits = model.CardNumber.Substring(0, 6);
            }

            if ((sale.FirstDigits ?? "").Length == 6)
            {
                var bin = db.Bins
                    .Where(x => x.BinCode == sale.FirstDigits)
                    .DeferredFirstOrDefault()
                    .FromCache();

                sale.BinId = bin?.BinId;
            }

            var capture = db.CaptureMethodTerminals
                .Where(x => x.DeactivateDate == null)
                .Where(x => x.Active == true)
                .AsQueryable();

            if (findWithLoginal && !findWithSerial)
            {
                capture = capture.Where(t => t.LogicalNumberId == model.Terminal.LogicalNumber);
            }
            else if (findWithSerial && !findWithLoginal)
            {
                capture = capture.Where(t => t.Terminal.SerialNumber == model.Terminal.SeriaNumber);
            }
            else if (findWithSerial && findWithLoginal)
            {
                capture = capture.Where(t => t.Terminal.SerialNumber == model.Terminal.SeriaNumber || t.LogicalNumberId == model.Terminal.LogicalNumber);
            }

            var terminal = capture
                .Select(x => new
                {
                    x.LogicalNumberId,
                    x.Terminal.SerialNumber,
                    x.Active,
                    x.DeactivateDate,
                    x.CaptureMethodId,
                    x.CaptureMethodTerminalsId,
                    x.TerminalId,
                    x.MerchantCaptureMethod.ClientMerchants.TaxId,
                    x.MerchantCaptureMethod.ClientMerchantId,
                    x.MerchantCaptureMethod.RatePlanTypeId,
                    x.MerchantCaptureMethod.MinimumTariffAmount,
                    TradeRepresentative = x.MerchantCaptureMethod.ClientMerchants.TradeRepresentativeClients
                        .Where(y => y.FinishDate == null)
                        .Select(y => new
                        {
                            y.TradeRepresentativeId,
                            y.TradeRepresentative.TradeRepresentativeGroupId
                        })
                        .FirstOrDefault()
                })
                .FirstOrDefault();

            if (terminal == null)
                return null;

            if (!string.IsNullOrEmpty(model.doc))
            {
                var docGateway = Regex.Replace(model.doc, @"[^\d]", "");
                var docTerminal = Regex.Replace(terminal.TaxId, @"[^\d]", "");

                docGateway = (docGateway.TrimStart('0')).PadLeft(14, '0');
                docTerminal = (docTerminal.TrimStart('0')).PadLeft(14, '0');

                if (docTerminal != docGateway)
                    return null;
            }

            sale.CaptureMethodTerminalsId = terminal.CaptureMethodTerminalsId;
            sale.ClientMerchantId = terminal.ClientMerchantId;
            sale.CaptureMethodId = terminal.CaptureMethodId;
            sale.TradeRepresentativeId = terminal.TradeRepresentative?.TradeRepresentativeId;
            sale.TradeRepresentativeGroupId = terminal.TradeRepresentative?.TradeRepresentativeGroupId;
            sale.AcquirersId = model.AcquirersId;
            sale.PaymentGatewayId = model.PaymentGatewayId;
            sale.GatewayStatusId = model.GatewayStatusId;
            sale.AcquirerCodeId = model.AcquirerCodeId;
            sale.SaleTypeId = model.SaleTypeId;
            sale.BrandId = model.BrandId;

            #region Mdr
            var transactionProfileQuery = db.TransactionProfile
                .Where(x => x.RatePlanTypeId == terminal.RatePlanTypeId || x.RatePlanTypeId == null)
                .Where(x => x.SaleTypeId == model.SaleTypeId)
                .AsQueryable();

            bool isPix = false;
            if (model.SaleTypeName == "pix")
            {
                transactionProfileQuery = transactionProfileQuery
                    .Where(x => x.InstalmentStart == 0)
                    .Where(x => x.InstalmentEnd == 0);
                    
                isPix = true;
            }
            else
            {
                transactionProfileQuery = transactionProfileQuery
                    .Where(x => model.InstallmentQtd >= x.InstalmentStart)
                    .Where(x => model.InstallmentQtd <= x.InstalmentEnd);
            }

            var transactionProfile = transactionProfileQuery
                .SingleOrDefault();

            if (transactionProfile == null)
                return null;

            var mdrNegotiation = db.MdrNegotiation
                .Where(x => x.CaptureMethodId == terminal.CaptureMethodId)
                .Where(x => x.BrandId == sale.BrandId)
                .Where(x => x.Mdr.ProfileId == transactionProfile.ProfileId)
                .Where(x => x.EndDate == null)
                .Select(x => new
                {
                    Charging = x.Mdr.Charging ?? 0,
                    Discount = x.Discount ?? 0,
                    MdrNegotiationId = x.MdrNegotiationId,
                    DaysToPay = x.Mdr.DaysToPay ?? 1
                })
                .SingleOrDefault();


            if (mdrNegotiation == null)
            {
                return null;
            }

            var mdrTax = ((model.Amount * (mdrNegotiation.Charging / 100)) / 100) * (100 - mdrNegotiation.Discount);


            if (terminal.MinimumTariffAmount.HasValue && mdrTax < terminal.MinimumTariffAmount.Value)
            {
                mdrTax = terminal.MinimumTariffAmount.Value;
            }

            var netAmountCalculated = model.Amount - mdrTax;

            sale.MdrNegotiationId = mdrNegotiation.MdrNegotiationId;
            sale.Spread = 0;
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
                var previsionDate = Convert.ToDateTime(sale.TransactionDate, new CultureInfo("pt-BR")).AddDays(mdrNegotiation.DaysToPay * i);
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

            db.Terminal
               .Where(x => x.TerminalId == terminal.TerminalId)
               .Update(x => new Terminal { LastSaleDate = DateTime.Now.ToBrazilDateTime() });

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
