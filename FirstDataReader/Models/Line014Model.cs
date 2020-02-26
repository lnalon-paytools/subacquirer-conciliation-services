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
    /// 014 – Resumo de vendas crédito parcelado Identifica o Resumo de Vendas que agrupa os comprovantes de vendas das transações de parcelado loja(parcelado sem juros).
    /// </summary>
    public class Line014Model
    {
        [JsonProperty("numero_registro")]
        public string NumeroRegistro { get; set; }

        [JsonProperty("codigo_cliente")]
        public int CodigoCliente { get; set; }

        [JsonProperty("data_venda")]
        public DateTime DataVenda { get; set; }

        [JsonProperty("numero_resumo_venda")]
        public long NumeroResumoVenda { get; set; }

        [JsonProperty("qtde_comprovante")]
        public string QtdeComprovante { get; set; }

        [JsonProperty("bandeira_cartao")]
        [JsonConverter(typeof(BrandConverter))]
        public Brand BandeiraCartao { get; set; }

        [JsonProperty("valor_bruto")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorBruto { get; set; }

        [JsonProperty("valor_desconto")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorDesconto { get; set; }

        [JsonProperty("valor_liquido")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorLiquido { get; set; }

        [JsonProperty("numero_parcelas_resumo_vendas")]
        public int NumeroParcelasResumoVendas { get; set; }

        [JsonProperty("valor_primeira_parcela_resumo_vendas")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorPrimeiraParcelaResumoVendas { get; set; }

        [JsonProperty("data_credito_primeira_parcela")]
        public DateTime DataCreditoPrimeiraParcela { get; set; }

        [JsonProperty("banco")]
        public string Banco { get; set; }

        [JsonProperty("agencia")]
        public string Agencia { get; set; }

        [JsonProperty("conta_corrente")]
        public string ContaCorrente { get; set; }

        [JsonProperty("numero_sequencia_registro")]
        public int NumeroSequenciaRegistro { get; set; }
    }
}
