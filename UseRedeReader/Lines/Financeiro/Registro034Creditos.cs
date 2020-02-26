using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using Newtonsoft.Json.Linq;
using RedeReader.Models.Financeiro;
using System;
using System.Collections.Generic;

namespace RedeReader.Lines.Financeiro
{
    [LineType("034", "Registro Creditos", DelimitationType.TextEdi, TypeRecordEdi.TreHeader, typeof(CreditosModel))]
    public class RegistroCreditos034 : RecordEdi
    {
        public CreditosModel Model { get; set; }

        public RegistroCreditos034()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos
           this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 003, 0, string.Empty, ' ', "Tipo de Registro", "tipo_registro"));
           this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 004, 009, 0, string.Empty, ' ', "Número do PV centralizador", "numero_pv_centralizador"));
           this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 013, 011, 0, string.Empty, ' ', "Número do documento", "numero_documento"));
           this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 024, 008, 0, string.Empty, ' ', "Data do lançamento (DDMMAAAA)", "data_lancamento_ddmmaaaa"));
           this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 032, 015, 0, string.Empty, ' ', "Valor do lançamento", "valor_lancamento"));
           this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 047, 001, 0, string.Empty, ' ', "C (crédito)", "c_credito"));
           this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 048, 003, 0, string.Empty, ' ', "Banco", "banco"));
           this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 051, 006, 0, string.Empty, ' ', "Agência", "agencia"));
           this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 057, 011, 0, string.Empty, ' ', "Conta-corrente", "conta_corrente"));
           this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 068, 008, 0, string.Empty, ' ', "Data do Movimento (DD/MM/AAAA)", "data_movimento_ddmmaaaa"));
           this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 076, 009, 0, string.Empty, ' ', "Número do RV", "numero_rv"));
           this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 085, 008, 0, string.Empty, ' ', "Data do RV (DDMMAAAA)", "data_rv_ddmmaaaa"));
           this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 093, 001, 0, string.Empty, ' ', "Bandeira", "bandeira"));
           this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 094, 001, 0, string.Empty, ' ', "Tipo de transação", "tipo_transacao"));
           this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 095, 015, 0, string.Empty, ' ', "Valor bruto do RV", "valor_bruto_RV"));
           this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 110, 015, 0, string.Empty, ' ', "Valor da taxa de desconto", "valor_taxa_desconto"));
           this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 125, 005, 0, string.Empty, ' ', "Número da parcela/total", "numero_parcela_total"));
           this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 130, 002, 0, string.Empty, ' ', "Status do crédito - Tabela II", "status_credito_tabela_ii"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 132, 009, 0, string.Empty, ' ', "Nº PV Original", "numero_pv_original"));
            #endregion
        }
    }
}
