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
    /// 015 – Parcelas do Resumo de vendas crédito parcelado Identifica as parcelas que constam no Resumo de Vendas.
    /// </summary>
    public class Line015Model
    {
        [JsonProperty("tipo_registro")]
        public string TipoRegistro { get; set; }

        [JsonProperty("codigo_cliente")]
        public int CodigoCliente { get; set; }

        [JsonProperty("data_venda")]
        public DateTime DataVenda { get; set; }

        [JsonProperty("numero_resumo_venda")]
        public long NumeroResumoVenda { get; set; }

        [JsonProperty("qtde_comprovante")]
        public int QtdeComprovante { get; set; }

        [JsonProperty("bandeira_cartao")]
        [JsonConverter(typeof(BrandConverter))]
        public Brand BandeiraCartao { get; set; }

        [JsonProperty("valor_liquido_resumo_vendas")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorLiquidoResumoVendas { get; set; }

        [JsonProperty("parcela_resumo_vendas")]
        public string ParcelaResumoVendas { get; set; }

        [JsonProperty("total_parcela_resumo_vendas")]
        public int TotalParcelaResumoVendas { get; set; }

        [JsonProperty("valor_liquido_parcela")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorLiquidoParcela { get; set; }

        [JsonProperty("data_pagto")]
        public DateTime DataPagto { get; set; }

        [JsonProperty("numero_sequencia_registro")]
        public int NumeroSequenciaRegistro { get; set; }
    }
}
