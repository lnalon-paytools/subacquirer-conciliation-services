using SplitData;
using SplitData.DbContexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SplitCommon.Models
{
    public class SaleInstallmentModel
    {
        public int InstallmentId { get; set; }
        public decimal GrossAmount { get; set; }
        public decimal NetAmount { get; set; }
        public DateTime PrevisionPaymentDate { get; set; }
        public int SaleId { get; set; }
        public decimal AcquirerAmount { get; set; }
        public int InstalmentNumber { get; set; }
        public int SaleStatusId { get; set; }
        public decimal AntecipatedAmount { get; set; }
        public DateTime AntecipationDate { get; set; }
        public DateTime PaymentDate { get; set; }
        public DateTime AcquirerPaymentDate { get; set; }
        public decimal CashbackAmount { get; set; }
        public decimal Nsu { get; set; }
        public decimal AuthorizationCode { get; set; }
        public DateTime AcquirerPrevisionDate { get; set; }
        public decimal AcquirerAntecipatedAmount { get; set; }
    }

    public class AcquirerModel
    {
        public string AcquirerName { get; set; }
    }

    public class SaleModel
    {
        public string TerminalNsu { get; set; }
        public string doc { get; set; }
        public decimal Amount { get; set; }
        public string StatusReason { get; set; }
        public string AuthorizationCode { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime FinishedAt { get; set; }
        public string HolderName { get; set; }
        public string LastDigits { get; set; }
        public string FirstDigits { get; set; }
        public string CardExpirationDate { get; set; }
        public int InstallmentQtd { get; set; }
        public int? SaleAcquirerId { get; set; }
        public string CardNumber { get; set; }
        public string AcquirerTransactionKey { get; set; }
        public bool International { get; set; }
        public decimal AuthorizedAmount { get; set; }
        public decimal CapturedAmount { get; set; }
        public decimal CashbackAmount { get; set; }
        public decimal AcquirerAmount { get; set; }
        public decimal InstallmentAcquirerAmount { get; set; }
        public decimal Spread { get; set; }
        public DateTime? AcquirerPayDate { get; set; }
        public DateTime TransactionDate { get; set; }
        public int BrandId { get; set; }
        public string SaleTypeName { get; set; }
        public int SaleTypeId { get; set; }
        public int AcquirersId { get; set; }
        public bool AcquirerConfirmed { get; set; }
        public string ExpirationDate { get; set; }
        public int? AcquirerCodeId { get; set; }
        public int? PaymentGatewayId { get; set; }
        public int? GatewayStatusId { get; set; }
        public string Tid { get; set; }
        public string Mid { get; set; }
        public string CaptureMode { get; set; }
        public string SaleOrigemId { get; set; }
        public bool IsFraud { get; set; }
        public DateTime AuthorizedDate { get; set; }
        public DateTime? RefundDate { get; set; }
        public decimal AcquirerAntecipatedAmount { get; set; }

        public TerminalLogical Terminal { get; set; }
        public List<SaleInstallmentModel> Installment { get; set; }
        public AcquirerModel Acquirer { get; set; }
        public List<InstallmentPrevision> InstallmentPrevision { get; set; }

        public AcquirerMerchantCode AquirerLogical { get; set; }
    }

    public class InstallmentPrevision
    {
        public int InstallmentNumber { get; set; }
        public DateTime PrevisionDate { get; set; }
    }

    public class TerminalLogical
    {
        public string TerminalType { get; set; }
        public string LogicalNumber { get; set; }
        public string SeriaNumber { get; set; }
    }
}
