using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using Newtonsoft.Json.Linq;
using RedeReader.Models.Financeiro;
using System;
using System.Collections.Generic;

namespace RedeReader.Lines.Financeiro
{
    [LineType("037", "Registro Totalizador Creditos", DelimitationType.TextEdi, TypeRecordEdi.TreHeader, typeof(TotalizadorCreditosModel))]
    public class TotalizadorCreditos037 : RecordEdi
    {
        public TotalizadorCreditosModel Model { get; set; }

        public TotalizadorCreditos037()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 003, 0, string.Empty, ' ', "Tipo de Registro", "tipo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 004, 009, 0, string.Empty, ' ', "Número do PV", "numero_pv"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 013, 007, 0, string.Empty, ' ', "Brancos", "brancos"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 020, 008, 0, string.Empty, ' ', "Data do crédito", "data_credito"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 028, 015, 0, string.Empty, ' ', "Valor total do crédito", "valor_credito"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 043, 001, 0, string.Empty, ' ', "Bancos", "bancos"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 044, 003, 0, string.Empty, ' ', "Número do banco", "numero_banco"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 047, 006, 0, string.Empty, ' ', "Número da Agência", "numero_agencia"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 053, 011, 0, string.Empty, ' ', "Número da Conta-Corrente", "numero_conta_corrente"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 064, 008, 0, string.Empty, ' ', "Data da geração do arquivo", "data_geração_arquivo"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 072, 008, 0, string.Empty, ' ', "Data do crédito antecipado", "data_credito_antecipado"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 080, 015, 0, string.Empty, ' ', "Valor total dos créditos antecipados", "valor_total_creditos_antecipados"));

            #endregion
        }
    }
}
