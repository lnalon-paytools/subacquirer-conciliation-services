using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaseReader.Context;
using BaseReader.Data.Models;
using BaseReader.Models;
using BaseReader.Serializers;
using BaseReader.Serializers.Conciliation;
using Newtonsoft.Json;

namespace GlobalReader.Models
{
    public class SalesReceiptModel
    {
        [JsonProperty("codigo_registro")]
        public string CodigoRegistro { get; set; }

        [JsonProperty("identificacao_loja")]
        public string IdentificacaoLoja { get; set; }

        [JsonProperty("nsu_host_transacao")]
        public string NsuHostTransacao { get; set; }

        [JsonProperty("data_transacao")]
        public DateTime DataTransacao { get; set; }

        [JsonProperty("horario_transacao")]
        public TimeSpan HorarioTransacao { get; set; }

        [JsonProperty("tipo_lancamento")]
        public string TipoLancamento { get; set; }

        [JsonProperty("data_lancamento")]
        public DateTime DataLancamento { get; set; }

        [JsonProperty("tipo_produto")]
        [JsonConverter(typeof(TypeSaleConverter))]
        public SaleType TipoProduto { get; set; }

        [JsonProperty("meio_captura")]
        //[JsonConverter(typeof(CaptureMethodConverter))]
        public string MeioCaptura { get; set; }

        [JsonProperty("valor_bruto_venda")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorBrutoVenda { get; set; }

        [JsonProperty("valor_desconto")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorDesconto { get; set; }

        [JsonProperty("valor_liquido_venda")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorLiquidoVenda { get; set; }

        [JsonProperty("numero_cartao")]
        //[JsonConverter(typeof(CreditCardConverter))]
        public string NumeroCartao { get; set; }

        [JsonProperty("numero_parcela")]
        [JsonConverter(typeof(ParcelConverter))]
        public int NumeroParcela { get; set; }

        [JsonProperty("numero_total_parcelas")]
        [JsonConverter(typeof(ParcelConverter))]
        public int NumeroTotalParcelas { get; set; }

        [JsonProperty("nsu_host_parcela")]
        public string NsuHostParcela { get; set; }

        [JsonProperty("valor_bruto_parcela")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorBrutoParcela { get; set; }

        [JsonProperty("valor_desconto_parcela")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorDescontoParcela { get; set; }

        [JsonProperty("valor_liquido_parcela")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorLiquidoParcela { get; set; }

        [JsonProperty("banco")]
        [JsonConverter(typeof(BankConverter))]
        public Bank Banco { get; set; }

        [JsonProperty("agencia")]
        public string Agencia { get; set; }

        [JsonProperty("conta")]
        public string Conta { get; set; }

        [JsonProperty("codigo_autorizacao")]
        public string CodigoAutorizacao { get; set; }

        [JsonProperty("codigo_bandeira")]
        [JsonConverter(typeof(BrandConverter))]
        public Brand CodigoBandeira { get; set; }

        [JsonProperty("codigo_produto")]
        public string CodigoProduto { get; set; }

        [JsonProperty("valor_tx_interchange_tarifa_parcela")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorTxInterchangeTarifaParcela { get; set; }

        [JsonProperty("valor_tx_administracao")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorTxAdministracao { get; set; }

        [JsonProperty("valor_tx_administracao_parcela")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorTxAdministracaoParcela { get; set; }

        [JsonProperty("valor_redutor_dcc")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorRedutorDcc { get; set; }

        [JsonProperty("valor_tx_antecipacao")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorTxAntecipacao { get; set; }

        [JsonProperty("valor_liquido_antecipado")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorLiquidoAntecipado { get; set; }

        [JsonProperty("tipo_transacao")]
        public string TipoTransacao { get; set; }

        [JsonProperty("codigo_pedido")]
        public string CodigoPedido { get; set; }

        [JsonProperty("sigla_pais")]
        public string SiglaPais { get; set; }

        [JsonProperty("numero_terminal")]
        public string NumeroTerminal { get; set; }

        [JsonProperty("reservado")]
        public object Reservado { get; set; }

        [JsonProperty("nseq")]
        public string Nseq { get; set; }
    }
}
