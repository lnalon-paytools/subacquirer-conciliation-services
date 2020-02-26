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
    /// 017 – Parcelas do Comprovante de Venda Parcelado Identifica as parcelas dos Comprovantes de Vendas.
    /// </summary>
    public class Line017Model
    {
        [JsonProperty("tipo_registro")]
        public string TipoRegistro { get; set; }

        [JsonProperty("codigo_cliente")]
        public int CodigoCliente { get; set; }

        [JsonProperty("data_venda")]
        public DateTime DataVenda { get; set; }

        [JsonProperty("numero_resumo_venda")]
        public long NumeroResumoVenda { get; set; }

        [JsonProperty("numero_comprovante_venda")]
        public int NumeroComprovanteVenda { get; set; }

        [JsonProperty("bandeira_cartao")]
        [JsonConverter(typeof(BrandConverter))]
        public Brand BandeiraCartao { get; set; }

        [JsonProperty("valor_liquido_venda")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorLiquidoVenda { get; set; }

        [JsonProperty("parcela_comprovante")]
        public int ParcelaComprovante { get; set; }

        [JsonProperty("total_parcelas_comprovante")]
        public int TotalParcelasComprovante { get; set; }

        [JsonProperty("valor_liquido_parcela")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorLiquidoParcela { get; set; }

        [JsonProperty("data_credito_parcela")]
        public DateTime DataCreditoParcela { get; set; }

        [JsonProperty("numero_sequencia_registro")]
        public int NumeroSequenciaRegistro { get; set; }
    }
}
