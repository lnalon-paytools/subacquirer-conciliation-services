using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BaseReader.Models
{
    public class SubPaymentHookModel
    {
        [JsonProperty("conciliation_id")]
        public string ConciliationId { get; set; }

        [JsonProperty("payment_method")]
        public string PaymentMethod { get; set; }

        [JsonProperty("currency")]
        public string Currency { get; set; }

        [JsonProperty("seller_tax_id")]
        public string SellerTaxId { get; set; }

        [JsonProperty("amount")]
        public decimal Amount { get; set; }

        [JsonProperty("net_amount")]
        public decimal NetAmount { get; set; }

        [JsonProperty("tax_id")]
        public string TaxId { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("date")]
        public DateTime Date { get; set; }

        [JsonProperty("serial_number")]
        public string SerialNumber { get; set; }

        [JsonProperty("logical_number")]
        public string LogicalNumber { get; set; }

        [JsonProperty("payment_id")]
        public string PaymentId { get; set; }

        [JsonProperty("nsu")]
        public string Nsu { get; set; }


        [JsonProperty("credit_card_payment")]
        public CreditCardPaymentModel CreditCardPayment { get; set; }
    }

    public partial class CreditCardPaymentModel
    {
        [JsonProperty("payment_code")]
        public string PaymentCode { get; set; }

        [JsonProperty("card_holder")]
        public string CardHolder { get; set; }

        [JsonProperty("expirantion_date")]
        public string ExpirantionDate { get; set; }

        [JsonProperty("bin")]
        public string Bin { get; set; }

        [JsonProperty("bin_id")]
        public string Binid { get; set; }

        [JsonProperty("number")]
        public string Number { get; set; }

        [JsonProperty("last4")]
        public string Last4 { get; set; }

        [JsonProperty("autorization_code")]
        public string AautorizationCode { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("installments")]
        public int Installments { get; set; }

        [JsonProperty("financial_institution")]
        public string FinancialInstitution { get; set; }

        [JsonProperty("brand")]
        public string Brand { get; set; }
    }
}
