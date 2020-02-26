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
    /// 999 – Trailer do arquivo Indica o final do arquivo.
    /// </summary>
    public class Line999Model
    {
        [JsonProperty("tipo_registro")]
        public string TipoRegistro { get; set; }

        [JsonProperty("data_processamento")]
        public DateTime DataProcessamento { get; set; }

        [JsonProperty("codigo_cliente")]
        public int CodigoCliente { get; set; }

        [JsonProperty("qtde_matriz")]
        public int QtdeMatriz { get; set; }

        [JsonProperty("qtde_vendas_debito")]
        public int QtdeVendasDebito { get; set; }

        [JsonProperty("valor_bruto_venda_debito")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorBrutoVendaDebito { get; set; }

        [JsonProperty("total_taxa_venda_debito")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal TotalTaxaVendaDebito { get; set; }

        [JsonProperty("total_liquido_venda_debito")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal TotalLiquidoVendaDebito { get; set; }

        [JsonProperty("qtde_vendas_credito")]
        public int QtdeVendasCredito { get; set; }

        [JsonProperty("valor_bruto_vendas_credito")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorBrutoVendasCredito { get; set; }

        [JsonProperty("valor_taxa_vendas_credito")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorTaxaVendasCredito { get; set; }

        [JsonProperty("valor_liquido_vendas_credito")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorLiquidoVendasCredito { get; set; }

        [JsonProperty("qtde_vendas_credito_parcelado")]
        public int QtdeVendasCreditoParcelado { get; set; }

        [JsonProperty("valor_bruto_vendas_creditos_parcelado")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorBrutoVendasCreditosParcelado { get; set; }

        [JsonProperty("valor_taxa_vendas_creditos_parcelado")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorTaxaVendasCreditosParcelado { get; set; }

        [JsonProperty("valor_liquido_vendas_creditos_parcelado")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorLiquidoVendasCreditosParcelado { get; set; }

        [JsonProperty("numero_sequencia_registro")]
        public int NumeroSequenciaRegistro { get; set; }
    }
}
