using System.Collections.Generic;
using System.ComponentModel;
using System;
using BaseReader.EDI;
using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using CieloReader.Models;

namespace CieloReader.Lines
{
    [LineType("1", "Detalhe RO", DelimitationType.TextEdi, TypeRecordEdi.TreDetalhe, typeof(RegistroOperacaoModel))]
    public class DetalheRoEdiCielo : RecordEdi
    {
        public RegistroOperacaoModel Model { get; set; }

        public DetalheRoEdiCielo()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 001, 0, string.Empty, ' ', "Tipo de registro", "tipo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 002, 010, 0, string.Empty, ' ', "Estabelecimento Submissor", "estabelecimento_submissor"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 012, 007, 0, string.Empty, ' ', "Número do RO", "numero_ro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 019, 002, 0, string.Empty, ' ', "Parcela", "parcela"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 021, 001, 0, string.Empty, ' ', "Filler", "filler"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 022, 002, 0, string.Empty, ' ', "Plano", "plano"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 024, 002, 0, string.Empty, ' ', "Tipo de Transação", "tipo_transacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataAAMMDD___________, 026, 006, 0, string.Empty, ' ', "Data de apresentação", "data_apresentacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataAAMMDD___________, 032, 006, 0, string.Empty, ' ', "Data prevista de pagamento", "data_prevista_pagamento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataAAMMDD___________, 038, 006, 0, string.Empty, ' ', "Data de envio para o banco", "data_envio_banco"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 044, 001, 0, string.Empty, ' ', "Sinal do valor bruto", "sinal_valor_bruto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 045, 013, 0, string.Empty, ' ', "Valor bruto", "valor_bruto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 058, 001, 0, string.Empty, ' ', "Sinal da comissão", "sinal_comissao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 059, 013, 0, string.Empty, ' ', "Valor da comissão", "valor_comissao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 072, 001, 0, string.Empty, ' ', "Sinal do valor rejeitado", "sinal_valor_rejeitado"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 073, 013, 0, string.Empty, ' ', "Valor rejeitado", "valor_rejeitado"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 086, 001, 0, string.Empty, ' ', "Sinal do valor líquido", "sinal_valor_liquido"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 087, 013, 0, string.Empty, ' ', "Valor líquido", "valor_liquido"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 100, 003, 0, string.Empty, ' ', "Banco", "banco"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 104, 005, 0, string.Empty, ' ', "Agência", "agencia"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 109, 014, 0, string.Empty, ' ', "Conta-corrente", "conta_corrente"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 123, 002, 0, string.Empty, ' ', "Status do pagamento", "status_pagamento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 125, 006, 0, string.Empty, ' ', "Quantidade de CVs aceitos", "quantidade_cvs_aceitos"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 131, 002, 0, string.Empty, ' ', "Identificador do Produto", "identificador_produto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 133, 006, 0, string.Empty, ' ', "Quantidades de CVs rejeitados", "quantidades_cvs_rejeitados"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 139, 001, 0, string.Empty, ' ', "Identificador de revenda/aceleração", "identificador_revenda_aceleracao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataAAMMDD___________, 140, 006, 0, string.Empty, ' ', "Data da captura de transação", "data_captura_transacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 146, 002, 0, string.Empty, ' ', "Origem do ajuste", "origem_ajuste"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 148, 013, 0, string.Empty, ' ', "Valor complementar", "valor_complementar"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 161, 001, 0, string.Empty, ' ', "Identificador de Antecipação", "identificador_antecipacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 162, 009, 0, string.Empty, ' ', "Número da operação financeira", "numero_operacao_financeira"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 171, 001, 0, string.Empty, ' ', "Sinal do valor Bruto Antecipado", "sinal_valor_bruto_antecipado"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 172, 013, 0, string.Empty, ' ', "Valor bruto Antecipado", "valor_bruto_antecipado"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 185, 003, 0, string.Empty, ' ', "Código da Bandeira", "codigo_bandeira"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 188, 022, 0, string.Empty, ' ', "Número Único do RO", "numero_unico_ro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 210, 004, 0, string.Empty, ' ', "Taxa de Comissão", "taxa_comissao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 214, 005, 0, string.Empty, ' ', "Tarifa", "tarifa"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 219, 004, 0, string.Empty, ' ', "Taxa de garantia", "taxa_garantia"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 223, 002, 0, string.Empty, ' ', "Meio de Captura", "meio_captura"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 225, 008, 0, string.Empty, ' ', "Número lógico do terminal", "numero_logico_terminal"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 233, 003, 0, string.Empty, ' ', "Identificador do Produto", "identificador_produto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 236, 010, 0, string.Empty, ' ', "Matriz de Pagamento", "matriz_pagamento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 246, 001, 0, string.Empty, ' ', "Reenvio de Pagamento", "reenvio_Pagamento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 247, 001, 0, string.Empty, ' ', "Conceito aplicado", "conceito_aplicado"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 248, 003, 0, string.Empty, ' ', "Uso Cielo", "uso_cielo"));
            #endregion
        }
    }
}
