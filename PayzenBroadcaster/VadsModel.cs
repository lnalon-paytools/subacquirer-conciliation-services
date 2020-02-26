using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Broadcaster
{
    public class VadsModel
    {
        [JsonProperty("vads_user_ip")]
        public string vads_user_ip { get; set; }

        [JsonProperty("vads_auth_date")]
        public string vads_auth_date { get; set; }

        [JsonProperty("vads_payment_entry")]
        public string vads_payment_entry { get; set; }

        [JsonProperty("vads_org_trans_uuid")]
        public string vads_org_trans_uuid { get; set; }

        [JsonProperty("vads_card_product_category")]
        public string vads_card_product_category { get; set; }

        [JsonProperty("vads_acquirer_label")]
        public string vads_acquirer_label { get; set; }

        [JsonProperty("vads_products")]
        public string vads_products { get; set; }

        [JsonProperty("vads_paymentType")]
        public string vads_paymentType { get; set; }

        [JsonProperty("vads_nsu")]
        public string vads_nsu { get; set; }

        [JsonProperty("vads_tid")]
        public string vads_tid { get; set; }

        [JsonProperty("vads_amount")]
        public string vads_amount { get; set; }

        [JsonProperty("vads_auth_mode")]
        public string vads_auth_mode { get; set; }

        [JsonProperty("vads_auth_number")]
        public string vads_auth_number { get; set; }

        [JsonProperty("vads_auth_result")]
        public string vads_auth_result { get; set; }

        [JsonProperty("vads_capture_delay")]
        public string vads_capture_delay { get; set; }

        [JsonProperty("vads_card_brand")]
        public string vads_card_brand { get; set; }

        [JsonProperty("vads_card_number")]
        public string vads_card_number { get; set; }

        [JsonProperty("vads_payment_certificate")]
        public string vads_payment_certificate { get; set; }

        [JsonProperty("vads_ctx_mode")]
        public string vads_ctx_mode { get; set; }

        [JsonProperty("vads_currency")]
        public string vads_currency { get; set; }

        [JsonProperty("vads_effective_amount")]
        public string vads_effective_amount { get; set; }

        [JsonProperty("vads_effective_currency")]
        public string vads_effective_currency { get; set; }

        [JsonProperty("vads_site_id")]
        public string vads_site_id { get; set; }

        [JsonProperty("vads_trans_date")]
        public string vads_trans_date { get; set; }

        [JsonProperty("vads_trans_id")]
        public string vads_trans_id { get; set; }

        [JsonProperty("vads_trans_uuid")]
        public string vads_trans_uuid { get; set; }

        [JsonProperty("vads_validation_mode")]
        public string vads_validation_mode { get; set; }

        [JsonProperty("vads_version")]
        public string vads_version { get; set; }

        [JsonProperty("vads_warranty_result")]
        public string vads_warranty_result { get; set; }

        [JsonProperty("vads_payment_src")]
        public string vads_payment_src { get; set; }

        [JsonProperty("vads_ext_trans_id")]
        public string vads_ext_trans_id { get; set; }

        [JsonProperty("vads_order_id")]
        public string vads_order_id { get; set; }

        [JsonProperty("vads_cust_email")]
        public string vads_cust_email { get; set; }

        [JsonProperty("vads_cust_id")]
        public string vads_cust_id { get; set; }

        [JsonProperty("vads_cust_status")]
        public string vads_cust_status { get; set; }

        [JsonProperty("vads_cust_name")]
        public string vads_cust_name { get; set; }

        [JsonProperty("vads_cust_first_name")]
        public string vads_cust_first_name { get; set; }

        [JsonProperty("vads_cust_address")]
        public string vads_cust_address { get; set; }

        [JsonProperty("vads_cust_zip")]
        public string vads_cust_zip { get; set; }

        [JsonProperty("vads_cust_city")]
        public string vads_cust_city { get; set; }

        [JsonProperty("vads_cust_country")]
        public string vads_cust_country { get; set; }

        [JsonProperty("vads_cust_phone")]
        public string vads_cust_phone { get; set; }

        [JsonProperty("vads_contrib")]
        public string vads_contrib { get; set; }

        [JsonProperty("vads_user_info")]
        public string vads_user_info { get; set; }

        [JsonProperty("vads_cust_state")]
        public string vads_cust_state { get; set; }

        [JsonProperty("vads_cust_national_id")]
        public string vads_cust_national_id { get; set; }

        [JsonProperty("vads_sequence_number")]
        public string vads_sequence_number { get; set; }

        [JsonProperty("vads_contract_used")]
        public string vads_contract_used { get; set; }

        [JsonProperty("vads_trans_status")]
        public string vads_trans_status { get; set; }

        [JsonProperty("vads_expiry_month")]
        public string vads_expiry_month { get; set; }

        [JsonProperty("vads_expiry_year")]
        public string vads_expiry_year { get; set; }

        [JsonProperty("vads_bank_label")]
        public string vads_bank_label { get; set; }

        [JsonProperty("vads_bank_product")]
        public string vads_bank_product { get; set; }

        [JsonProperty("vads_pays_ip")]
        public string vads_pays_ip { get; set; }

        [JsonProperty("vads_effective_creation_date")]
        public string vads_effective_creation_date { get; set; }

        [JsonProperty("vads_identifier")]
        public string vads_identifier { get; set; }

        [JsonProperty("vads_identifier_status")]
        public string vads_identifier_status { get; set; }

        [JsonProperty("vads_operation_type")]
        public string vads_operation_type { get; set; }

        [JsonProperty("vads_threeds_enrolled")]
        public string vads_threeds_enrolled { get; set; }

        [JsonProperty("vads_threeds_cavv")]
        public string vads_threeds_cavv { get; set; }

        [JsonProperty("vads_threeds_eci")]
        public string vads_threeds_eci { get; set; }

        [JsonProperty("vads_threeds_xid")]
        public string vads_threeds_xid { get; set; }

        [JsonProperty("vads_threeds_cavvAlgorithm")]
        public string vads_threeds_cavvAlgorithm { get; set; }

        [JsonProperty("vads_threeds_status")]
        public string vads_threeds_status { get; set; }

        [JsonProperty("vads_threeds_sign_valid")]
        public string vads_threeds_sign_valid { get; set; }

        [JsonProperty("vads_threeds_error_code")]
        public string vads_threeds_error_code { get; set; }

        [JsonProperty("vads_threeds_exit_status")]
        public string vads_threeds_exit_status { get; set; }

        [JsonProperty("vads_threeds_auth_type")]
        public string vads_threeds_auth_type { get; set; }

        [JsonProperty("vads_authent_nsu")]
        public string vads_authent_nsu { get; set; }

        [JsonProperty("vads_result")]
        public string vads_result { get; set; }

        [JsonProperty("vads_extra_result")]
        public string vads_extra_result { get; set; }

        [JsonProperty("vads_card_country")]
        public string vads_card_country { get; set; }

        [JsonProperty("vads_language")]
        public string vads_language { get; set; }

        [JsonProperty("vads_hash")]
        public string vads_hash { get; set; }

        [JsonProperty("vads_url_check_src")]
        public string vads_url_check_src { get; set; }

        [JsonProperty("signature")]
        public string signature { get; set; }
    }
}
