using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using BaseReader.Context;
using BaseReader.Models;
using BaseReader.Serializers;
using BaseReader.Serializers.Conciliation;
using Newtonsoft.Json;

namespace PhoebusReader.Api.Models
{
    public class PaymentApiModel
    {
        [JsonProperty("nsu")]
        public string Nsu { get; set; }

        [JsonProperty("acquirer_nsu")]
        public string AcquirerNsu { get; set; }

        [JsonProperty("value")]
        [JsonConverter(typeof(DecimalIntConverter))]
        public decimal Value { get; set; }

        [JsonProperty("status")]
        public int Status { get; set; }

        [JsonProperty("parcels")]
        [JsonConverter(typeof(ParcelConverter))]
        public int Parcels { get; set; }

        [JsonProperty("brand")]
        [JsonConverter(typeof(BrandConverterGateway))]
        public Brand Brand { get; set; }

        [JsonProperty("card_number")]
        [JsonConverter(typeof(CreditCardConverter))]
        public CreditCardModel CardNumber { get; set; }

        [JsonProperty("a_i_d")]
        public string Aid { get; set; }

        [JsonProperty("start_date")]
        public DateTime StartDate { get; set; }

        [JsonProperty("finish_date")]
        public DateTime FinishDate { get; set; }

        [JsonProperty("confirmation_date")]
        public DateTime ConfirmationDate { get; set; }

        [JsonProperty("payment_date")]
        public DateTime PaymentDate { get; set; }

        [JsonProperty("response_code")]
        public string ResponseCode { get; set; }

        [JsonProperty("authorization_number")]
        public string AuthorizationNumber { get; set; }

        [JsonProperty("terminal")]
        public string Terminal { get; set; }

        [JsonProperty("tef_terminal")]
        public string TefTerminal { get; set; }

        [JsonProperty("terminal_serial_number")]
        public string TerminalSerialNumber { get; set; }

        [JsonProperty("terminal_manufacturer")]
        public string TerminalManufacturer { get; set; }

        [JsonProperty("terminal_model")]
        public string TerminalModel { get; set; }

        [JsonProperty("terminal_type")]
        public string TerminalType { get; set; }

        [JsonProperty("acquirer")]
        [JsonConverter(typeof(AcquirerPaymentGatewayConverter))]
        public Acquirer Acquirer { get; set; }

        [JsonProperty("merchant")]
        public string Merchant { get; set; }

        [JsonProperty("tef_merchant")]
        public string TefMerchant { get; set; }

        [JsonProperty("stone_code")]
        public string StoneCode { get; set; }

        [JsonProperty("merchant_category_code")]
        public string MerchantCategoryCode { get; set; }

        [JsonProperty("merchant_national_type")]
        public string MerchantNationalType { get; set; }

        [JsonProperty("merchant_national_id")]
        public string MerchantNationalId { get; set; }

        [JsonProperty("product_name")]
        public string ProductName { get; set; }

        [JsonProperty("product_id")]
        public string ProductId { get; set; }

        [JsonProperty("card_input_method")]
        public string CardInputMethod { get; set; }

        [JsonProperty("requested_password")]
        public string RequestedPassword { get; set; }

        [JsonProperty("fallback")]
        public string Fallback { get; set; }

        [JsonProperty("origin")]
        public string Origin { get; set; }

        [JsonProperty("authorization_time")]
        public int AuthorizationTime { get; set; }

        [JsonProperty("client_version")]
        public string ClientVersion { get; set; }

        [JsonProperty("server_version")]
        public string ServerVersion { get; set; }

        [JsonProperty("original_nsu")]
        public string OriginalNsu { get; set; }
        



        public Dictionary<string, object> ListProperties()
        {
            var dict = new Dictionary<string, object>();

            var myType = this.GetType();
            var props = new List<PropertyInfo>(myType.GetProperties());

            foreach (var prop in props)
            {
                var propValue = prop.GetValue(this, null);

                var type = prop.PropertyType;
               
                if (type.Assembly == typeof(decimal).Assembly)
                {
                    dict.Add(prop.Name, propValue); 
                }
            }

            return dict;
        }
    }

    public class PaymentApiModelBasic
    {
        [JsonProperty("nsu")]
        public string Nsu { get; set; }

        [JsonProperty("acquirer_nsu")]
        public string AcquirerNsu { get; set; }

        [JsonProperty("value")]
        [JsonConverter(typeof(DecimalIntConverter))]
        public decimal Value { get; set; }

        [JsonProperty("status")]
        public int Status { get; set; }

        [JsonProperty("parcels")]
        [JsonConverter(typeof(ParcelConverter))]
        public int Parcels { get; set; }

        [JsonProperty("brand")]
        public string Brand { get; set; }

        [JsonProperty("card_number")]
        public string CardNumber { get; set; }

        [JsonProperty("a_i_d")]
        public string Aid { get; set; }

        [JsonProperty("start_date")]
        public DateTime StartDate { get; set; }

        //[JsonProperty("finish_date")]
        //public string FinishDate { get; set; }

        [JsonProperty("confirmation_date")]
        public DateTime ConfirmationDate { get; set; }

        [JsonProperty("payment_date")]
        public DateTime PaymentDate { get; set; }

        [JsonProperty("response_code")]
        public string ResponseCode { get; set; }

        [JsonProperty("authorization_number")]
        public string AuthorizationNumber { get; set; }

        [JsonProperty("terminal")]
        public string Terminal { get; set; }

        [JsonProperty("tef_terminal")]
        public string TefTerminal { get; set; }

        [JsonProperty("terminal_serial_number")]
        public string TerminalSerialNumber { get; set; }

        [JsonProperty("terminal_manufacturer")]
        public string TerminalManufacturer { get; set; }

        [JsonProperty("terminal_model")]
        public string TerminalModel { get; set; }

        [JsonProperty("terminal_type")]
        public string TerminalType { get; set; }

        [JsonProperty("acquirer")]
        public string Acquirer { get; set; }

        [JsonProperty("merchant")]
        public string Merchant { get; set; }

        [JsonProperty("tef_merchant")]
        public string TefMerchant { get; set; }

        [JsonProperty("stone_code")]
        public string StoneCode { get; set; }

        [JsonProperty("merchant_category_code")]
        public string MerchantCategoryCode { get; set; }

        [JsonProperty("merchant_national_type")]
        public string MerchantNationalType { get; set; }

        [JsonProperty("merchant_national_id")]
        public string MerchantNationalId { get; set; }

        [JsonProperty("product_name")]
        public string ProductName { get; set; }

        [JsonProperty("product_id")]
        public string ProductId { get; set; }

        [JsonProperty("card_input_method")]
        public string CardInputMethod { get; set; }

        [JsonProperty("requested_password")]
        public string RequestedPassword { get; set; }

        [JsonProperty("fallback")]
        public string Fallback { get; set; }

        [JsonProperty("origin")]
        public string Origin { get; set; }

        [JsonProperty("authorization_time")]
        public int AuthorizationTime { get; set; }

        [JsonProperty("client_version")]
        public string ClientVersion { get; set; }

        [JsonProperty("server_version")]
        public string ServerVersion { get; set; }

        [JsonProperty("original_nsu")]
        public string OriginalNsu { get; set; }

        [JsonProperty("original_date")]
        public DateTime OriginalDate { get; set; }


        [JsonProperty("simcard_provider")]
        public string SimcardProvider { get; set; }

        [JsonProperty("card_holder")]
        public string CardHolder { get; set; }

        [JsonProperty("capture_channel")]
        public string CaptureChannel { get; set; }


        public Dictionary<string, object> ListProperties()
        {
            var dict = new Dictionary<string, object>();

            var myType = this.GetType();
            var props = new List<PropertyInfo>(myType.GetProperties());

            foreach (var prop in props)
            {
                var propValue = prop.GetValue(this, null);

                var type = prop.PropertyType;

                if (type.Assembly == typeof(decimal).Assembly)
                {
                    dict.Add(prop.Name, propValue);
                }
            }

            return dict;
        }
    }


    public class PaymentApiModelBasicPix
    {
        public string txId { get; set; }
        public string appPixId { get; set; }
        public string shortId { get; set; }
        public Calendar calendar { get; set; }
        public LocationData locationData { get; set; }
        public Amount amount { get; set; }
        public string status { get; set; }
        public string pspId { get; set; }
        public string accountProviderId { get; set; }
        public string accountId { get; set; }
        public string key { get; set; }
        public int revision { get; set; }
        public string rawQrcode { get; set; }
        public int keySelectionMode { get; set; }
        public PayStoreId payStoreId { get; set; }
        public Equipment equipment { get; set; }
        public List<AdditionalInfo> additionalInfo { get; set; }
        public DateTime lastUpdate { get; set; }
        public Payment payment { get; set; }
    }

    public class AdditionalInfo
    {
        public string key { get; set; }
        public string value { get; set; }
    }

    public class Amount
    {
        public string originalAmount { get; set; }
        public object changeMode { get; set; }
    }

    public class AmountComponents
    {
        public Original original { get; set; }
    }

    public class Calendar
    {
        public DateTime createDate { get; set; }
        public int expiresIn { get; set; }
    }

   
    public class Equipment
    {
        public string equipmentModel { get; set; }
        public string equipmentSerialNumber { get; set; }
        public string terminalOsVersion { get; set; }
        public string terminalSuiteVersion { get; set; }
        public string appPixPayStoreVersion { get; set; }
    }

    public class LocationData
    {
        public long locationId { get; set; }
        public string locationUri { get; set; }
        public string chargeType { get; set; }
        public DateTime creation { get; set; }
    }

    public class Original
    {
        public string amount { get; set; }
    }

    public class Payment
    {
        public string endToEndId { get; set; }
        public string txId { get; set; }
        public decimal amount { get; set; }
        public AmountComponents amountComponents { get; set; }
        public DateTime processingDateTime { get; set; }
        public object refunds { get; set; }
    }

    public class PayStoreId
    {
        public int subacquirerId { get; set; }
        public string merchantId { get; set; }
        public string terminalId { get; set; }
        public string pspName { get; set; }
    }



}
