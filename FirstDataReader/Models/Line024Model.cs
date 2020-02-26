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
    /// 024 – Resumo de vendas crédito parcelado Identifica o Resumo de Vendas que agrupa os comprovantes de vendas das transações de parcelado loja (parcelado sem juros).
    /// </summary>
    public class Line024Model
    {
        [JsonProperty("tipo_registro")]
        public string TipoRegistro { get; set; }

        [JsonProperty("codigo_cliente")]
        public double CodigoCliente { get; set; }

        [JsonProperty("data_pagamento")]
        public DateTime DataPagamento { get; set; }

        [JsonProperty("oc_doc")]
        public string OcDoc { get; set; }

        [JsonProperty("valor_pagamento")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorPagamento { get; set; }

        [JsonProperty("tipo_operacao")]
        public string TipoOperacao { get; set; }

        [JsonProperty("tipo_pagamento")]
        public string TipoPagamento { get; set; }

        [JsonProperty("status_pagamento")]
        public string StatusPagamento { get; set; }

        [JsonProperty("parcela_resumo_venda")]
        public string ParcelaResumoVenda { get; set; }

        [JsonProperty("total_parcelas_resumo_vendas")]
        public int TotalParcelasResumoVendas { get; set; }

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

        [JsonProperty("qtde_comprovante_vendas")]
        public int QtdeComprovanteVendas { get; set; }

        [JsonProperty("bandeira_cartao")]
        [JsonConverter(typeof(BrandConverter))]
        public Brand BandeiraCartao { get; set; }

        [JsonProperty("valor_bruto_resumo_vendas")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorBrutoResumoVendas { get; set; }

        [JsonProperty("valor_desconto")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorDesconto { get; set; }

        [JsonProperty("valor_liquido_parcela_resumo_venda")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorLiquidoParcelaResumoVenda { get; set; }

        [JsonProperty("data_vencto_parcela_resumo_venda")]
        public DateTime DataVenctoParcelaResumoVenda { get; set; }

        [JsonProperty("codigo_cliente_origem_venda")]
        public string CodigoClienteOrigemVenda { get; set; }

        [JsonProperty("numero_sequencia_registro")]
        public int NumeroSequenciaRegistro { get; set; }
    }
}
