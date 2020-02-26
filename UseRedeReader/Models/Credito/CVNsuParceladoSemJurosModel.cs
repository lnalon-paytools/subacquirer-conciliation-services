using BaseReader.Serializers;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace RedeReader.Models.Credito
{
    public class CVNsuParceladoSemJurosModel
    {
        [JsonProperty("tipo_registro")]
        public string tipo_registro { get; set; }

        [JsonProperty("numero_pv")]
        public string numero_pv { get; set; }

        [JsonProperty("numero_rv")]
        public string numero_rv { get; set; }

        [JsonProperty("numero_parcelas")]
        public int numero_parcelas { get; set; }

        [JsonProperty("data_cv_nsu")]
        public DateTime data_cv_nsu { get; set; }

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

        [JsonProperty("status_cv_nsu_1")]
        public string status_cv_nsu_1 { get; set; }

        [JsonProperty("numero_cv_nsu")]
        public string numero_cv_nsu { get; set; }

        [JsonProperty("numero_referencia")]
        public object numero_referencia { get; set; }

        [JsonProperty("valor_desconto")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal valor_desconto { get; set; }

        [JsonProperty("numero_autorizacao")]
        public string numero_autorizacao { get; set; }

        [JsonProperty("hora_transacao")]
        public TimeSpan hora_transacao { get; set; }

        [JsonProperty("numero_bilhete")]
        public object numero_bilhete { get; set; }

        [JsonProperty("tipo_captura")]
        public string tipo_captura { get; set; }

        [JsonProperty("valor_liquido_cv_nsu")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal valor_liquido_cv_nsu { get; set; }

        [JsonProperty("valor_liquido_primeira_parcela")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal valor_liquido_primeira_parcela { get; set; }

        [JsonProperty("valor_liquido_demais_parcelas")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal valor_liquido_demais_parcelas { get; set; }

        [JsonProperty("numero_terminal")]
        public string numero_terminal { get; set; }

        [JsonProperty("sigla_pais")]
        public string sigla_pais { get; set; }

        [JsonProperty("bandeira")]
        public string bandeira { get; set; }
    }
}
