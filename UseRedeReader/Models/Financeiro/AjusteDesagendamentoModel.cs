using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace RedeReader.Models.Financeiro
{
    public class AjusteDesagendamentoModel
    {
        [JsonProperty("tipo_registro")]
        public string tipo_registro { get; set; }

        [JsonProperty("numero_pv_ajustado")]
        public string numero_pv_ajustado { get; set; }

        [JsonProperty("numero_rv_ajustado")]
        public string numero_rv_ajustado { get; set; }

        [JsonProperty("data_ajuste_ddmmaaaa")]
        public string data_ajuste_ddmmaaaa { get; set; }

        [JsonProperty("valor_ajuste")]
        public string valor_ajuste { get; set; }

        [JsonProperty("d_debito")]
        public string d_debito { get; set; }

        [JsonProperty("motivo_ajuste_codigo_tabela_iii")]
        public string motivo_ajuste_codigo_tabela_iii { get; set; }

        [JsonProperty("motivo_ajuste_string_tabela_iii")]
        public string motivo_ajuste_string_tabela_iii { get; set; }

        [JsonProperty("numero_cartao")]
        public string numero_cartao { get; set; }

        [JsonProperty("data_transacao_cv")]
        public string data_transacao_cv { get; set; }

        [JsonProperty("numero_rv_original")]
        public string numero_rv_original { get; set; }

        [JsonProperty("numero_referencia_carta_fax")]
        public string numero_referencia_carta_fax { get; set; }

        [JsonProperty("data_carta")]
        public string data_carta { get; set; }

        [JsonProperty("mes_referencia_servicos_pos_etc")]
        public string mes_referencia_servicos_pos_etc { get; set; }

        [JsonProperty("numero_pv_original")]
        public string numero_pv_original { get; set; }

        [JsonProperty("data_rv_original")]
        public string data_rv_original { get; set; }

        [JsonProperty("valor_transacao")]
        public string valor_transacao { get; set; }

        [JsonProperty("d_desagendamento_ou_n_net")]
        public string d_desagendamento_ou_n_net { get; set; }

        [JsonProperty("data_credito")]
        public string data_credito { get; set; }

        [JsonProperty("novo_valor_parcela")]
        public string novo_valor_parcela { get; set; }

        [JsonProperty("valor_original_parcela")]
        public string valor_original_parcela { get; set; }

        [JsonProperty("valor_bruto_resumo_vendas_original")]
        public string valor_bruto_resumo_vendas_original { get; set; }

        [JsonProperty("valor_cancelamento_socilicitado")]
        public string valor_cancelamento_socilicitado { get; set; }

        [JsonProperty("numero_nsu_motivos_16_18_23")]
        public string numero_nsu_motivos_16_18_23 { get; set; }

        [JsonProperty("numero_autorizacao")]
        public string numero_autorizacao { get; set; }

        [JsonProperty("tipo_debito")]
        public string tipo_debito { get; set; }

        [JsonProperty("numero_ordem_debito")]
        public string numero_ordem_debito { get; set; }

        [JsonProperty("valor_debito_total")]
        public string valor_debito_total { get; set; }

        [JsonProperty("valor_pendente")]
        public string valor_pendente { get; set; }

        [JsonProperty("bandeira_rv_origem_2")]
        public string bandeira_rv_origem_2 { get; set; }

        [JsonProperty("bandeira_rv_ajustado_2")]
        public string bandeira_rv_ajustado_2 { get; set; }
    }
}
