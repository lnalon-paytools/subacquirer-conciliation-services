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
}
