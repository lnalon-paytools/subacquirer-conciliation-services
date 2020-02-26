using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaseReader.Context;
using BaseReader.Serializers;
using BaseReader.Serializers.Conciliation;
using Newtonsoft.Json;

namespace FirstDataReader.Models
{
    /// <summary>
    /// 022 – Resumo de vendas crédito Identifica o Resumo de Vendas que agrupa os comprovantes de vendas das transações de crédito.
    /// </summary>
    public class Line022Model
    {
        [JsonProperty("numero_registro")]
        public string NumeroRegistro { get; set; }

        [JsonProperty("codigo_cliente_pagto")]
        public double CodigoClientePagto { get; set; }

        [JsonProperty("data_pagamento")]
        public DateTime DataPagamento { get; set; }

        [JsonProperty("oc_doc")]
        public string OcDoc { get; set; }

        [JsonProperty("valor_pagto")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorPagto { get; set; }

        [JsonProperty("tipo_operacao")]
        public string TipoOperacao { get; set; }

        [JsonProperty("tipo_pagamento")]
        public string TipoPagamento { get; set; }

        [JsonProperty("status_pagamento")]
        public string StatusPagamento { get; set; }

        [JsonProperty("banco")]
        public string Banco { get; set; }

        [JsonProperty("agencia")]
        public string Agencia { get; set; }

        [JsonProperty("conta_corrente")]
        public string ContaCorrente { get; set; }

        [JsonProperty("numero_resumo_venda")]
        public double NumeroResumoVenda { get; set; }

        [JsonProperty("data_venda")]
        public DateTime DataVenda { get; set; }

        [JsonProperty("qtde_comprovantes_vendas")]
        public int QtdeComprovantesVendas { get; set; }

        [JsonProperty("bandeira_cartao")]
        [JsonConverter(typeof(BrandConverter))]
        public Brand BandeiraCartao { get; set; }

        [JsonProperty("valor_bruto_resumo_vendas")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorBrutoResumoVendas { get; set; }

        [JsonProperty("valor_desconto")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorDesconto { get; set; }

        [JsonProperty("valor_liquido_resumo_vendas")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorLiquidoResumoVendas { get; set; }

        [JsonProperty("data_vencimento_original")]
        public DateTime DataVencimentoOriginal { get; set; }

        [JsonProperty("codigo_cliente_origem_venda")]
        public double CodigoClienteOrigemVenda { get; set; }

        [JsonProperty("numero_sequencia_registro")]
        public int NumeroSequenciaRegistro { get; set; }
    }
}
