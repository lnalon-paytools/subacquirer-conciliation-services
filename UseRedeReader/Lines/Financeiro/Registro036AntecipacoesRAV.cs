using BaseReader.Edi;
using BaseReader.EDI;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using BaseReader.Edi.Enuns;
using RedeReader.Models.Credito;

namespace RedeReader.Lines.Financeiro
{
    [LineType("036", "Registro Antecipacoes RAV", DelimitationType.TextEdi, TypeRecordEdi.TreHeader, typeof(HeaderModel))]
    public class RegistroAnctecipacaoRav : RecordEdi
    {
        public RegistroAnctecipacaoRav()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 003, 0, string.Empty, ' ', "Tipo de Registro", "tipo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 004, 009, 0, string.Empty, ' ', "Número do PV", "numero_pv"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 013, 011, 0, string.Empty, ' ', "Número do documento", "numero_documento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 024, 008, 0, string.Empty, ' ', "Data do lançamento (DDMMAAAA)", "data_lancamento_ddmmaaaa"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 032, 015, 0, string.Empty, ' ', "Valor do lançamento", "valor_lancamento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 047, 001, 0, string.Empty, ' ', "C (crédito)", "c_credito"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 048, 003, 0, string.Empty, ' ', "Banco", "banco"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 051, 006, 0, string.Empty, ' ', "Agência", "agencia"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 057, 011, 0, string.Empty, ' ', "Conta-Corrente", "conta_corrente"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 068, 009, 0, string.Empty, ' ', "Número do RV correspondente", "numero_rv_correspondente"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 077, 008, 0, string.Empty, ' ', "Data do RV correspondente (DDMMAAAA)", "data_rv_correspondente"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 085, 015, 0, string.Empty, ' ', "Valor do crédito original", "valor_credito_original"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 100, 008, 0, string.Empty, ' ', "Data do vencimento original (DDMMAAAA)", "data_vencimento_original_ddmmaaaa"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 108, 005, 0, string.Empty, ' ', "Número da parcela/total", "numero_parcela_total"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 113, 015, 0, string.Empty, ' ', "Valor bruto", "valor_bruto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 128, 015, 0, string.Empty, ' ', "Valor da taxa de desconto", "valor_taxa_desconto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 143, 009, 0, string.Empty, ' ', "Nº PV original", "numero_pv_original"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 152, 001, 0, string.Empty, ' ', "Bandeira", "bandeira"));
            #endregion
        }
    }
}
