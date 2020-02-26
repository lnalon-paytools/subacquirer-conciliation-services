using BaseReader.Serializers;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace RedeReader.Models.Credito
{
    public class RequestModel
    {
        [JsonProperty("tipo_registro")]
        public string tipo_registro { get; set; }

        [JsonProperty("numero_pv")]
        public string numero_pv { get; set; }

        [JsonProperty("bandeira_2")]
        public string bandeira_2 { get; set; }

        [JsonProperty("numero_RV")]
        public string numero_RV { get; set; }

        [JsonProperty("numero_cartao")]
        public string numero_cartao { get; set; }

        [JsonProperty("valor_transacao_cv_nsu")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal valor_transacao_cv_nsu { get; set; }

        [JsonProperty("data_transacao_cv_nsu_ddmmaaaa")]
        public DateTime data_transacao_cv_nsu_ddmmaaaa { get; set; }

        [JsonProperty("referencia")]
        public string referencia { get; set; }

        [JsonProperty("numero_processo")]
        public string numero_processo { get; set; }

        [JsonProperty("numero_cv_nsu")]
        public string numero_cv_nsu { get; set; }

        [JsonProperty("codigo_autorizacao")]
        public string codigo_autorizacao { get; set; }

        [JsonProperty("codigo_request")]
        public string codigo_request { get; set; }

        [JsonProperty("limite_envio_documentos_ddmmaaaa")]
        public DateTime limite_envio_documentos_ddmmaaaa { get; set; }
    }
}
