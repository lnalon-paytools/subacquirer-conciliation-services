using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaseReader.Serializers;
using Newtonsoft.Json;

namespace FirstDataReader.Models
{
    /// <summary>
    /// 026 – Comprovante de vendas parcelado Identifica a transação de parcelado loja.
    /// </summary>
    public class Line026Model
    {
        [JsonProperty("tipo_registro")]
        public string TipoRegistro { get; set; }

        [JsonProperty("codigo_cliente")]
        public double CodigoCliente { get; set; }

        [JsonProperty("data_pagamento")]
        public DateTime DataPagamento { get; set; }

        [JsonProperty("numero_comprovante_venda")]
        public double NumeroComprovanteVenda { get; set; }

        [JsonProperty("valor_liquido_parcela")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorLiquidoParcela { get; set; }

        [JsonProperty("parcela_comprovante")]
        public int ParcelaComprovante { get; set; }

        [JsonProperty("total_parcela_comprovante")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal TotalParcelaComprovante { get; set; }

        [JsonProperty("valor_bruto_comprovante")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorBrutoComprovante { get; set; }

        [JsonProperty("valor_desconto")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorDesconto { get; set; }

        [JsonProperty("data_venda")]
        public DateTime DataVenda { get; set; }

        [JsonProperty("numero_cartao")]
        public string NumeroCartao { get; set; }

        [JsonProperty("numero_controle_cliente")]
        public string NumeroControleCliente { get; set; }

        [JsonProperty("autorizacao")]
        public string Autorizacao { get; set; }

        [JsonProperty("tipo_pagamento")]
        public string TipoPagamento { get; set; }

        [JsonProperty("status_pagamento")]
        public string StatusPagamento { get; set; }

        [JsonProperty("numero_resumo_venda")]
        public double NumeroResumoVenda { get; set; }

        [JsonProperty("parcela_resumo_venda")]
        public string ParcelaResumoVenda { get; set; }

        [JsonProperty("numero_sequencia_registro")]
        public int NumeroSequenciaRegistro { get; set; }
    }
}
