using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using Newtonsoft.Json.Linq;
using RedeReader.Models.Financeiro;
using System;
using System.Collections.Generic;

namespace RedeReader.Lines.Financeiro
{
    [LineType("050", "Registro Totalizador – Matriz", DelimitationType.TextEdi, TypeRecordEdi.TreHeader, typeof(TotalizadorMatrizModel))]
    public class RegistroTotalizadorMatriz050 : RecordEdi
    {
        public TotalizadorMatrizModel Model { get; set; }

        public RegistroTotalizadorMatriz050()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 003, 0, string.Empty, ' ', "Tipo de Registro", "tipo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 004, 009, 0, string.Empty, ' ', "Número PV matriz", "numero_pv_matriz"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 013, 006, 0, string.Empty, ' ', "Quantidade total de resumos matriz", "quantidade_total_resumos_matriz"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 019, 015, 0, string.Empty, ' ', "Valor total dos créditos normais", "valor_total_creditos_normais"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 034, 006, 0, string.Empty, ' ', "Quantidades de créditos antecipados", "quantidades_creditos_antecipados"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 040, 015, 0, string.Empty, ' ', "Valor total antecipado", "valor_total_antecipado"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 055, 004, 0, string.Empty, ' ', "Quantidade de ajustes a crédito", "quantidade_ajustes_credito"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 059, 015, 0, string.Empty, ' ', "Valor total de ajustes a crédito", "valor_total_ajustes_credito"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 074, 006, 0, string.Empty, ' ', "Quantidade de ajustes a débito", "quantidade_ajustes_debito"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 080, 015, 0, string.Empty, ' ', "Valor total de ajustes a débito", "valor_total_ajustes_debito"));
            
            #endregion
        }
    }
}
