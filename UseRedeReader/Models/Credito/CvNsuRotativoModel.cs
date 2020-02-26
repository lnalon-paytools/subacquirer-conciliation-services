using BaseReader.Serializers;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace RedeReader.Models.Credito
{
    public class CvNsuRotativoModel
    {
        [JsonProperty("tipo_registro")]
        public string tipo_registro { get; set; }

        [JsonProperty("numero_pv")]
        public string numero_pv { get; set; }

        [JsonProperty("numero_RV")]
        public string numero_RV { get; set; }

        [JsonProperty("data_cv_nsu_ddmmaaaa")]
        public DateTime data_cv_nsu_ddmmaaaa { get; set; }

        [JsonProperty("zeros")]
        public string zeros { get; set; }

        [JsonProperty("valor_cv_nsu")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal valor_cv_nsu { get; set; }

        [JsonProperty("valor_gorjeta")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal valor_gorjeta { get; set; }

        [JsonProperty("numero_cartao")]
        public string numero_cartao { get; set; }

        [JsonProperty("status_cv_nsu_4")]
        public string status_cv_nsu_4 { get; set; }

        [JsonProperty("numero_cv_nsu")]
        public string numero_cv_nsu { get; set; }

        [JsonProperty("numero_referencia")]
        public object numero_referencia { get; set; }

        [JsonProperty("valor_desconto")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal valor_desconto { get; set; }

        [JsonProperty("numero_autorizacao")]
        public string numero_autorizacao { get; set; }

        [JsonProperty("hora_transacao_hhmmss")]
        public TimeSpan hora_transacao_hhmmss { get; set; }

        [JsonProperty("numero_bilhete")]
        public string numero_bilhete { get; set; }

        [JsonProperty("tipo_captura")]
        public string tipo_captura { get; set; }

        [JsonProperty("valor_liquido")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal valor_liquido { get; set; }

        [JsonProperty("numero_terminal")]
        public string numero_terminal { get; set; }

        [JsonProperty("sigla_pais")]
        public string sigla_pais { get; set; }

        [JsonProperty("bandeira")]
        public string bandeira { get; set; }
    }
}
