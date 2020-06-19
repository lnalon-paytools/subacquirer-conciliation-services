using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaseReader.Context;
using BaseReader.Models;
using BaseReader.Serializers;
using BaseReader.Serializers.Conciliation;

namespace CieloReader.Models
{
    public class RegistroOperacaoModel
    {
        [JsonProperty("tipo_registro")]
        public string TipoRegistro { get; set; }

        [JsonProperty("estabelecimento_submissor")]
        //[JsonConverter(typeof(AffiliationConverter))]
        public string EstabelecimentoSubmissor { get; set; }

        [JsonProperty("numero_ro")]
        public string NumeroRo { get; set; }

        [JsonProperty("parcela")]
        public string Parcela { get; set; }

        [JsonProperty("filler")]
        public object Filler { get; set; }

        [JsonProperty("plano")]
        public object Plano { get; set; }

        [JsonProperty("tipo_transacao")]
        public string TipoTransacao { get; set; }

        [JsonProperty("data_apresentacao")]
        public DateTime? DataApresentacao { get; set; }

        [JsonProperty("data_prevista_pagamento")]
        public DateTime? DataPrevistaPagamento { get; set; }

        [JsonProperty("data_envio_banco")]
        public DateTime? DataEnvioBanco { get; set; }

        [JsonProperty("sinal_valor_bruto")]
        public string SinalValorBruto { get; set; }

        [JsonProperty("valor_bruto")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorBruto { get; set; }

        [JsonProperty("sinal_comissao")]
        public string SinalComissao { get; set; }

        [JsonProperty("valor_comissao")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorComissao { get; set; }

        [JsonProperty("sinal_valor_rejeitado")]
        public string SinalValorRejeitado { get; set; }

        [JsonProperty("valor_rejeitado")]
        public double ValorRejeitado { get; set; }

        [JsonProperty("sinal_valor_liquido")]
        public string SinalValorLiquido { get; set; }

        [JsonProperty("valor_liquido")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorLiquido { get; set; }

        [JsonProperty("banco")]
        [JsonConverter(typeof(BankConverter))]
        public Bank Banco { get; set; }

        [JsonProperty("agencia")]
        public string Agencia { get; set; }

        [JsonProperty("conta_corrente")]
        public string ContaCorrente { get; set; }

        [JsonProperty("status_pagamento")]
        public string StatusPagamento { get; set; }

        [JsonProperty("quantidade_cvs_aceitos")]
        public string QuantidadeCvsAceitos { get; set; }

        [JsonProperty("identificador_produto")]
        public string IdentificadorProduto { get; set; }

        [JsonProperty("quantidades_cvs_rejeitados")]
        public string QuantidadesCvsRejeitados { get; set; }

        [JsonProperty("identificador_revenda_aceleracao")]
        public object IdentificadorRevendaAceleracao { get; set; }

        [JsonProperty("data_captura_transacao")]
        public DateTime? DataCapturaTransacao { get; set; }

        [JsonProperty("origem_ajuste")]
        public object OrigemAjuste { get; set; }

        [JsonProperty("valor_complementar")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorComplementar { get; set; }

        [JsonProperty("identificador_antecipacao")]
        public object IdentificadorAntecipacao { get; set; }

        [JsonProperty("numero_operacao_financeira")]
        public string NumeroOperacaoFinanceira { get; set; }

        [JsonProperty("sinal_valor_bruto_antecipado")]
        public string SinalValorBrutoAntecipado { get; set; }

        [JsonProperty("valor_bruto_antecipado")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal ValorBrutoAntecipado { get; set; }

        [JsonProperty("codigo_bandeira")]
        [JsonConverter(typeof(BrandConverter))]
        public Brand CodigoBandeira { get; set; }

        [JsonProperty("numero_unico_ro")]
        public string NumeroUnicoRo { get; set; }

        [JsonProperty("taxa_comissao")]
        [JsonConverter(typeof(DecimalConverter))]
        public decimal TaxaComissao { get; set; }

        [JsonProperty("tarifa")]
        public string Tarifa { get; set; }

        [JsonProperty("taxa_garantia")]
        public string TaxaGarantia { get; set; }

        [JsonProperty("meio_captura")]
        //[JsonConverter(typeof(CaptureMethodConverter))]
        public int? MeioCaptura { get; set; }

        [JsonProperty("numero_logico_terminal")]
        public string NumeroLogicoTerminal { get; set; }

        [JsonProperty("matriz_pagamento")]
        //[JsonConverter(typeof(Affiliation))]
        public string MatrizPagamento { get; set; }

        [JsonProperty("reenvio_Pagamento")]
        public string ReenvioPagamento { get; set; }

        [JsonProperty("conceito_aplicado")]
        public object ConceitoAplicado { get; set; }

        [JsonProperty("uso_cielo")]
        public object UsoCielo { get; set; }
    }
}
