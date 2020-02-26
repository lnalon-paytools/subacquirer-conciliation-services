using BaseReader.Serializers;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace RedeReader.Models.Credito
{
    public class RvParceladoSemJurosModel
    {
        [JsonProperty("tipo_registro")]
        public string tipo_registro { get; set; }

        [JsonProperty("numero_pv")]
        public string numero_pv { get; set; }

        [JsonProperty("numero_rv")]
        public string numero_rv { get; set; }

        [JsonProperty("valor_gorjeta")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal valor_gorjeta { get; set; }

        [JsonProperty("valor_desconto")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal valor_desconto { get; set; }

        [JsonProperty("numero_banco")]
        public string numero_banco { get; set; }

        [JsonProperty("numero_agencia")]
        public string numero_agencia { get; set; }

        [JsonProperty("numero_conta_corrente")]
        public string numero_conta_corrente { get; set; }

        [JsonProperty("data_rv_ddmmaaaa")]
        public DateTime data_rv_ddmmaaaa { get; set; }

        [JsonProperty("quantidade_cv_nsus")]
        public string quantidade_cv_nsus { get; set; }

        [JsonProperty("valor_bruto")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal valor_bruto { get; set; }

        [JsonProperty("valor_rejeitado")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal valor_rejeitado { get; set; }

        [JsonProperty("valor_liquido")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal valor_liquido { get; set; }

        [JsonProperty("data_credito_primeira_parcela")]
        public DateTime data_credito_primeira_parcela { get; set; }

        [JsonProperty("bandeira_2")]
        public string bandeira_2 { get; set; }
    }
}
