using BaseReader.Serializers;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace RedeReader.Models.Debito
{
    public class ComprovanteVendaModel
    {
        [JsonProperty("tipo_registro")]
        public string tipo_registro { get; set; }

        [JsonProperty("n_filiacao_ponto_venda")]
        public string n_filiacao_ponto_venda { get; set; }

        [JsonProperty("numero_resumo_vendas")]
        public string numero_resumo_vendas { get; set; }

        [JsonProperty("data_cv")]
        public DateTime data_cv { get; set; }

        [JsonProperty("valor_bruto")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal valor_bruto { get; set; }

        [JsonProperty("valor_desconto")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal valor_desconto { get; set; }

        [JsonProperty("total_liquido")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal total_liquido { get; set; }

        [JsonProperty("numero_cartao")]
        public string numero_cartao { get; set; }

        [JsonProperty("tipo_transacao")]
        public string tipo_transacao { get; set; }

        [JsonProperty("numero_cv")]
        public string numero_cv { get; set; }

        [JsonProperty("data_credito")]
        public DateTime data_credito { get; set; }

        [JsonProperty("status_transacao")]
        public string status_transacao { get; set; }

        [JsonProperty("hora_transacao")]
        public TimeSpan hora_transacao { get; set; }

        [JsonProperty("numero_terminal")]
        public string numero_terminal { get; set; }

        [JsonProperty("tipo_captura")]
        public string tipo_captura { get; set; }

        [JsonProperty("reservado")]
        public string reservado { get; set; }

        [JsonProperty("valor_compra")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal valor_compra { get; set; }

        [JsonProperty("valor_saque")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal valor_saque { get; set; }

        [JsonProperty("bandeira")]
        public string bandeira { get; set; }


        [JsonProperty("cod_autorizacao")]
        public string cod_autorizacao { get; set; }
    }
}
