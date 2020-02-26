using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using RedeReader.Models.Credito;

namespace RedeReader.Lines.Financeiro
{
    [LineType("035", "Registro Ajustes Desagendamentos", DelimitationType.TextEdi, TypeRecordEdi.TreHeader, typeof(HeaderModel))]
    public class RegistroAjusteDesagendamento035 : RecordEdi
    {
        public RegistroAjusteDesagendamento035()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 003, 0, string.Empty, ' ', "Tipo de Registro", "tipo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 004, 009, 0, string.Empty, ' ', "Número do PV ajustado", "numero_pv_ajustado"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 013, 009, 0, string.Empty, ' ', "Número do RV ajustado", "numero_rv_ajustado"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 022, 008, 0, string.Empty, ' ', "Data do Ajuste (DDMMAAAA)", "data_ajuste_ddmmaaaa"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 030, 015, 0, string.Empty, ' ', "Valor do Ajuste", "valor_ajuste"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 045, 001, 0, string.Empty, ' ', "D (Débito)", "d_debito"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 046, 002, 0, string.Empty, ' ', "Motivo do Ajuste (Cód. da tabela III)", "motivo_ajuste_codigo_tabela_iii"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 048, 028, 0, string.Empty, ' ', "Motivo do Ajuste (String - tabela III)", "motivo_ajuste_string_tabela_iii"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 076, 016, 0, string.Empty, ' ', "Número do cartão", "numero_cartao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 092, 008, 0, string.Empty, ' ', "Data da transação CV", "data_transacao_cv"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 100, 009, 0, string.Empty, ' ', "Número do RV original", "numero_rv_original"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 109, 015, 0, string.Empty, ' ', "Número	de	referência	da	carta/fax", "numero_referencia_carta_fax"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 124, 008, 0, string.Empty, ' ', "Data da carta", "data_carta"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 132, 006, 0, string.Empty, ' ', "Mês de referência (serviços, POS, etc.)", "mes_referencia_servicos_pos_etc"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 138, 009, 0, string.Empty, ' ', "Nº PV original", "numero_pv_original"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 147, 008, 0, string.Empty, ' ', "Data RV original", "data_rv_original"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 155, 015, 0, string.Empty, ' ', "Valor da transação", "valor_transacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 170, 001, 0, string.Empty, ' ', "D (Desagendamento) ou N (Net)", "d_desagendamento_ou_n_net"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 171, 008, 0, string.Empty, ' ', "Data do crédito", "data_credito"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 179, 015, 0, string.Empty, ' ', "Novo valor da parcela", "novo_valor_parcela"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 194, 015, 0, string.Empty, ' ', "Valor original da parcela", "valor_original_parcela"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 209, 015, 0, string.Empty, ' ', "Valor bruto do Resumo de Vendas original", "valor_bruto_resumo_vendas_original"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 224, 015, 0, string.Empty, ' ', "Valor do cancelamento solicitado", "valor_cancelamento_socilicitado"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 239, 012, 0, string.Empty, ' ', "Número do NSU (motivos 16, 18 e 23)", "numero_nsu_motivos_16_18_23"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 251, 006, 0, string.Empty, ' ', "Número da autorização", "numero_autorizacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 257, 001, 0, string.Empty, ' ', "Tipo de débito", "tipo_debito"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 258, 011, 0, string.Empty, ' ', "Número da Ordem de Débito", "numero_ordem_debito"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 269, 015, 0, string.Empty, ' ', "Valor do débito total", "valor_debito_total"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 284, 015, 0, string.Empty, ' ', "Valor pendente", "valor_pendente"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 299, 001, 0, string.Empty, ' ', "Bandeira do RV de origem (2)", "bandeira_rv_origem_2"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 300, 001, 0, string.Empty, ' ', "Bandeira do RV ajustado (2)", "bandeira_rv_ajustado_2"));
            #endregion
        }
    }
}
