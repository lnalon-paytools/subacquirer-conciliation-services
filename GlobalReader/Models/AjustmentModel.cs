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

namespace GlobalReader.Models
{
    public class AjustmentModel
    {
        [JsonProperty("codigo_registro")]
        public string CodigoRegistro { get; set; }

        [JsonProperty("identificacao_loja")]
        public string IdentificacaoLoja { get; set; }

        [JsonProperty("nsu_host_transacao")]
        public string NsuHostTransacao { get; set; }

        [JsonProperty("nsu_host_transacao_original")]
        public string NsuHostTransacaoOriginal { get; set; }

        [JsonProperty("data_transacao_aj")]
        public DateTime DataTransacaoAj { get; set; }

        [JsonProperty("numero_parcela")]
        [JsonConverter(typeof(ParcelConverter))]
        public int NumeroParcela { get; set; }

        [JsonProperty("data_lancamento")]
        public DateTime DataLancamento { get; set; }

        [JsonProperty("horario_transacao")]
        public TimeSpan HorarioTransacao { get; set; }

        [JsonProperty("tipo_lancamento")]
        public string TipoLancamento { get; set; }


        [JsonProperty("tipo_ajuste")]
        public string TipoAjuste { get; set; }

        [JsonProperty("codigo_ajuste")]
        public string CodigoAjuste { get; set; }

        [JsonProperty("descricao_motivo_ajuste")]
        public string DescricaoMotivoAjuste { get; set; }

        [JsonProperty("meio_captura")]
        //[JsonConverter(typeof(CaptureMethodConverter))]
        public string MeioCaptura { get; set; }

        [JsonProperty("tipo_produto")]
        [JsonConverter(typeof(TypeSaleConverter))]
        public SaleType TipoProduto { get; set; }

        [JsonProperty("valor_bruto_venda")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorBrutoVenda { get; set; }

        [JsonProperty("valor_desconto")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorDesconto { get; set; }

        [JsonProperty("valor_liquido_venda")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorLiquidoVenda { get; set; }

        [JsonProperty("banco")]
        [JsonConverter(typeof(BankConverter))]
        public Bank Banco { get; set; }

        [JsonProperty("agencia")]
        public string Agencia { get; set; }

        [JsonProperty("conta")]
        public string Conta { get; set; }

        [JsonProperty("numero_cartao")]
        //[JsonConverter(typeof(CreditCardConverter))]
        public string NumeroCartao { get; set; }

        [JsonProperty("codigo_bandeira")]
        [JsonConverter(typeof(BrandConverter))]
        public Brand CodigoBandeira { get; set; }

        [JsonProperty("codigo_produto")]
        public string CodigoProduto { get; set; }

        [JsonProperty("valor_tx_antecipacao")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorTxAntecipacao { get; set; }

        [JsonProperty("valor_liquido_antecipado")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorLiquidoAntecipado { get; set; }

        [JsonProperty("codigo_pedido")]
        public string CodigoPedido { get; set; }

        [JsonProperty("nseq")]
        public string Nseq { get; set; }
    }
}
