using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaseReader.Models;
using BaseReader.Serializers;
using BaseReader.Serializers.Conciliation;
using Newtonsoft.Json;

namespace FirstDataReader.Models
{
    /// <summary>
    /// 030 – Ajustes Processados Ajustes negativos/positivos que foram debitados ou creditados.
    /// </summary>
    public class Line030Model
    {
        [JsonProperty("tipo_registro")]
        public string TipoRegistro { get; set; }

        [JsonProperty("codigo_cliente_ajustado")]
        public double CodigoClienteAjustado { get; set; }

        [JsonProperty("data_liquidacao_ajuste")]
        public DateTime DataLiquidacaoAjuste { get; set; }

        [JsonProperty("numero_controle_ajuste")]
        public string NumeroControleAjuste { get; set; }

        [JsonProperty("valor_ajuste")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorAjuste { get; set; }

        [JsonProperty("tipo_operacao")]
        public string TipoOperacao { get; set; }

        [JsonProperty("tipo_pagamento")]
        public string TipoPagamento { get; set; }

        [JsonProperty("codigo_ajuste")]
        public string CodigoAjuste { get; set; }

        [JsonProperty("descricao_ajuste")]
        public string DescricaoAjuste { get; set; }

        [JsonProperty("numero_referencia_processo")]
        public string NumeroReferenciaProcesso { get; set; }

        [JsonProperty("data_solicitacao_ajuste")]
        public DateTime DataSolicitacaoAjuste { get; set; }

        [JsonProperty("valor_solicitacao_ajuste")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorSolicitacaoAjuste { get; set; }

        [JsonProperty("tipo_solicitacao")]
        public string TipoSolicitacao { get; set; }

        [JsonProperty("numero_comprovante_venda")]
        public double NumeroComprovanteVenda { get; set; }

        [JsonProperty("numero_cartao")]
        [JsonConverter(typeof(CreditCardConverter))]
        public CreditCardModel NumeroCartao { get; set; }

        [JsonProperty("numero_controle_cliente")]
        public string NumeroControleCliente { get; set; }

        [JsonProperty("autorizacao")]
        public string Autorizacao { get; set; }

        [JsonProperty("tipo_venda")]
        public string TipoVenda { get; set; }

        [JsonProperty("data_comprovante")]
        public DateTime DataComprovante { get; set; }

        [JsonProperty("valor_bruto_comprovante_venda")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorBrutoComprovanteVenda { get; set; }

        [JsonProperty("parcela_comprovante_venda")]
        public object ParcelaComprovanteVenda { get; set; }

        [JsonProperty("total_parcelas_comprovante_venda")]
        public int TotalParcelasComprovanteVenda { get; set; }

        [JsonProperty("codigo_cliente_origem_venda")]
        public double CodigoClienteOrigemVenda { get; set; }

        [JsonProperty("codigo_terminal")]
        public string CodigoTerminal { get; set; }

        [JsonProperty("qtde_transacoes_recarga")]
        public object QtdeTransacoesRecarga { get; set; }

        [JsonProperty("numero_sequencia_registro")]
        public int NumeroSequenciaRegistro { get; set; }
    }
}
