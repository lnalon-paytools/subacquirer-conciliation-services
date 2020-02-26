using BaseReader.Serializers;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace RedeReader.Models.Credito
{
    public class ParcelasParceladoSemJurosModel
    {
        [JsonProperty("tipo_registro")]
        public string tipo_registro { get; set; }

        [JsonProperty("numero_pv")]
        public string numero_pv { get; set; }

        [JsonProperty("numero_rv")]
        public string numero_rv { get; set; }

        [JsonProperty("data_rv")]
        public DateTime data_rv { get; set; }

        [JsonProperty("brancos")]
        public string brancos { get; set; }

        [JsonProperty("numero_parcelas")]
        public int numero_parcelas { get; set; }

        [JsonProperty("valor_parcela_bruto")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal valor_parcela_bruto { get; set; }

        [JsonProperty("valor_desconto_sobre_parcela")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal valor_desconto_sobre_parcela { get; set; }

        [JsonProperty("valor_parcela_liquida")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal valor_parcela_liquida { get; set; }

        [JsonProperty("data_credito")]
        public DateTime data_credito { get; set; }
    }
}
