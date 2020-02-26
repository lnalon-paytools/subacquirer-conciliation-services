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
    /// 020 – Resumo de vendas cartão débito Identifica o Resumo de Vendas que agrupa os comprovantes de vendas das transações de débito.
    /// </summary>
    public class Line020Model
    {
        [JsonProperty("numero_registro")]
        public string NumeroRegistro { get; set; }

        [JsonProperty("codigo_cliente_pagto")]
        public int CodigoClientePagto { get; set; }

        [JsonProperty("data_pagamento")]
        public DateTime DataPagamento { get; set; }

        [JsonProperty("oc_doc")]
        public string OcDoc { get; set; }

        [JsonProperty("valor_pagto")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorPagto { get; set; }

        [JsonProperty("tipo_operacao")]
        public string TipoOperacao { get; set; }

        [JsonProperty("tipo_pagto")]
        public int TipoPagto { get; set; }

        [JsonProperty("status_pagto")]
        public int StatusPagto { get; set; }

        [JsonProperty("banco")]
        public string Banco { get; set; }

        [JsonProperty("agencia")]
        public string Agencia { get; set; }

        [JsonProperty("conta_corrente")]
        public string ContaCorrente { get; set; }

        [JsonProperty("numero_resumo_vendas")]
        public double NumeroResumoVendas { get; set; }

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

        [JsonProperty("codigo_cliente_origem_venda")]
        public int CodigoClienteOrigemVenda { get; set; }

        [JsonProperty("numero_sequencia_registro")]
        public int NumeroSequenciaRegistro { get; set; }
    }
}
