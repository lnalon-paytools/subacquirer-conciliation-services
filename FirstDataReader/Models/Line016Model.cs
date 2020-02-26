using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaseReader.Context;
using BaseReader.Models;
using BaseReader.Serializers;
using BaseReader.Serializers.Conciliation;
using Newtonsoft.Json;

namespace FirstDataReader.Models
{
    /// <summary>
    /// 016 – Comprovante de vendas parcelado Identifica a transação de parcelado loja.
    /// </summary>
    public class Line016Model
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

        [JsonProperty("numero_cartao")]
        [JsonConverter(typeof(CreditCardConverter))]
        public CreditCardModel NumeroCartao { get; set; }

        [JsonProperty("numero_controle_cliente")]
        public string NumeroControleCliente { get; set; }

        [JsonProperty("autorizacao")]
        public string Autorizacao { get; set; }

        [JsonProperty("horario_transacao")]
        public string HorarioTransacao { get; set; }

        [JsonProperty("terminal")]
        public string Terminal { get; set; }

        [JsonProperty("tipo_captura")]
        [JsonConverter(typeof(CaptureMethodConverter))]
        public CaptureMethod TipoCaptura { get; set; }

        [JsonProperty("emissor_cartao")]
        public string EmissorCartao { get; set; }

        [JsonProperty("total_parcelas_comprovante")]
        public int TotalParcelasComprovante { get; set; }

        [JsonProperty("valor_bruto_comprovante")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorBrutoComprovante { get; set; }

        [JsonProperty("valor_desconto")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorDesconto { get; set; }

        [JsonProperty("valor_liquido_comprovante")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorLiquidoComprovante { get; set; }

        [JsonProperty("valor_primeira_parcela_venda")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorPrimeiraParcelaVenda { get; set; }

        [JsonProperty("data_credito_primeira_parcela")]
        public DateTime DataCreditoPrimeiraParcela { get; set; }

        [JsonProperty("numero_sequencia_registro")]
        public int NumeroSequenciaRegistro { get; set; }
    }
}
