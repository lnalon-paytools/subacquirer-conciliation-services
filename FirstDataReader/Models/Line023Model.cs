using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaseReader.Models;
using BaseReader.Serializers;
using BaseReader.Serializers.Conciliation;
using Newtonsoft.Json;

namespace FirstDataReader.Models
{
    /// <summary>
    /// 023 – Comprovante de vendas - cartão crédito Identifica a transação de crédito.
    /// </summary>
    public class Line023Model
    {
        [JsonProperty("numero_registro")]
        public string NumeroRegistro { get; set; }

        [JsonProperty("codigo_cliente")]
        public double CodigoCliente { get; set; }

        [JsonProperty("data_pagamento")]
        public DateTime DataPagamento { get; set; }

        [JsonProperty("numero_comprovante_venda")]
        public double NumeroComprovanteVenda { get; set; }

        [JsonProperty("valor_liquido_comprovante")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorLiquidoComprovante { get; set; }

        [JsonProperty("valor_bruto_comprovante")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorBrutoComprovante { get; set; }

        [JsonProperty("valor_desconto")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorDesconto { get; set; }

        [JsonProperty("data_venda")]
        public DateTime DataVenda { get; set; }

        [JsonProperty("numero_cartao")]
        [JsonConverter(typeof(CreditCardConverter))]
        public CreditCardModel NumeroCartao { get; set; }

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

        [JsonProperty("nome_operadora_recarga")]
        public object NomeOperadoraRecarga { get; set; }

        [JsonProperty("codigo_cliente_recarga")]
        public object CodigoClienteRecarga { get; set; }

        [JsonProperty("terminal_recarga")]
        public object TerminalRecarga { get; set; }

        [JsonProperty("codigo_recarga")]
        public object CodigoRecarga { get; set; }

        [JsonProperty("numero_sequencia_registro")]
        public int NumeroSequenciaRegistro { get; set; }
    }
}
