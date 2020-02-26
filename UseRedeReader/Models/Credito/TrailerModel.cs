using BaseReader.Serializers;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace RedeReader.Models.Credito
{
    public class TrailerModel
    {
        [JsonProperty("tipo_registro")]
        public string tipo_registro { get; set; }

        [JsonProperty("quantidade_matrizes")]
        public string quantidade_matrizes { get; set; }

        [JsonProperty("quantidade_registros")]
        public string quantidade_registros { get; set; }

        [JsonProperty("numero_pv_grupos")]
        public string numero_pv_grupos { get; set; }

        [JsonProperty("valor_total_bruto")]
        public string valor_total_bruto { get; set; }

        [JsonProperty("quantidade_cv_nsus_rejeitados")]
        public string quantidade_cv_nsus_rejeitados { get; set; }

        [JsonProperty("valor_total_rejeitado")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal valor_total_rejeitado { get; set; }

        [JsonProperty("valor_total_rotativo")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal valor_total_rotativo { get; set; }

        [JsonProperty("valor_total_parcelado_sem_juros")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal valor_total_parcelado_sem_juros { get; set; }

        [JsonProperty("valor_total_parcelado_iata")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal valor_total_parcelado_iata { get; set; }

        [JsonProperty("valor_total_dolar")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal valor_total_dolar { get; set; }

        [JsonProperty("valor_total_desconto")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal valor_total_desconto { get; set; }

        [JsonProperty("valor_total_liquido")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal valor_total_liquido { get; set; }

        [JsonProperty("valor_total_gorjeta")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal valor_total_gorjeta { get; set; }

        [JsonProperty("valor_total_taxa_embarque")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal valor_total_taxa_embarque { get; set; }

        [JsonProperty("quantidade_cv_nsu_acatados")]
        public string quantidade_cv_nsu_acatados { get; set; }
    }
}
