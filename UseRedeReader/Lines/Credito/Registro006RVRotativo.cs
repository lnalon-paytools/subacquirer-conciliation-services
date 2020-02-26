using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using Newtonsoft.Json.Linq;
using RedeReader.Models.Credito;
using System;
using System.Collections.Generic;

namespace RedeReader.Lines.Credito
{
    [LineType("006", "Registro RV Rotativo", DelimitationType.TextEdi, TypeRecordEdi.TreHeader, typeof(RvRotativModel))]
    public class RegistroRvRotativo006 : RecordEdi
    {
        public RvRotativModel Model { get; set; }

        public RegistroRvRotativo006()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 003, 0, string.Empty, ' ', "Tipo de Registro", "tipo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 004, 009, 0, string.Empty, ' ', "Número do PV", "numero_pv"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 013, 009, 0, string.Empty, ' ', "Número do RV", "numero_RV"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 022, 003, 0, string.Empty, ' ', "Número do Banco", "numero_banco"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 025, 005, 0, string.Empty, ' ', "Nº da agência", "numero_agencia"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 030, 011, 0, string.Empty, ' ', "Nº da conta-corrente", "numero_conta_corrente"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 041, 008, 0, string.Empty, ' ', "Data do RV (DDMMAAAA)", "data_rv_ddmmaaaa"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 049, 005, 0, string.Empty, ' ', "Quantidade de CV/NSUs atacados (somente aprovadas)", "quantidade_cv_nsus_atacados_somente_aprovadas"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 054, 015, 0, string.Empty, ' ', "Valor bruto", "valor_bruto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 069, 015, 0, string.Empty, ' ', "Valor da gorjeta", "valor_gorjeta"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 084, 015, 0, string.Empty, ' ', "Valor rejeitado (Transações manuais e TO)", "valor_rejeitado_transacoes_manuais_to"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 099, 015, 0, string.Empty, ' ', "Valor do desconto", "valor_desconto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 114, 015, 0, string.Empty, ' ', "Valor líquido", "valor_liquido"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 129, 008, 0, string.Empty, ' ', "Data de Crédito (DDMMAAAA)", "data_credito_ddmmaaaa"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 137, 001, 0, string.Empty, ' ', "Bandeira (2)", "bandeira_2"));


            #endregion
        }
    }
}
