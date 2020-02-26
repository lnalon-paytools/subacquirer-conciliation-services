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
    /// 011 – Comprovante de vendas débito Identifica a transação de débito.
    /// </summary>
    public class Line011Model
    {
        [JsonProperty("numero_registro")]
        public string NumeroRegistro { get; set; }

        [JsonProperty("codigo_cliente")]
        public int CodigoCliente { get; set; }

        [JsonProperty("data_venda")]
        public DateTime DataVenda { get; set; }

        [JsonProperty("numero_resumo_venda")]
        public string NumeroResumoVenda { get; set; }

        [JsonProperty("numero_comprovante_venda")]
        public string NumeroComprovanteVenda { get; set; }

        [JsonProperty("tipo_venda_comprovante")]
        public string TipoVendaComprovante { get; set; }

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

        [JsonProperty("numero_terminal")]
        public string NumeroTerminal { get; set; }

        [JsonProperty("tipo_captura")]
        [JsonConverter(typeof(CaptureMethodConverter))]
        public CaptureMethod TipoCaptura { get; set; }

        [JsonProperty("emissor_cartao")]
        public string EmissorCartao { get; set; }

        [JsonProperty("valor_bruto")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorBruto { get; set; }

        [JsonProperty("valor_desconto")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorDesconto { get; set; }

        [JsonProperty("valor_liquido")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorLiquido { get; set; }

        [JsonProperty("data_credito")]
        public DateTime DataCredito { get; set; }

        [JsonProperty("nome_operadora_recarga")]
        public object NomeOperadoraRecarga { get; set; }

        [JsonProperty("codigo_cliente_recarga")]
        public object CodigoClienteRecarga { get; set; }

        [JsonProperty("terminal_recarga")]
        public object TerminalRecarga { get; set; }

        [JsonProperty("codigo_recarga")]
        public object CodigoRecarga { get; set; }

        [JsonProperty("sequencia_registro")]
        public int SequenciaRegistro { get; set; }
    }
}
