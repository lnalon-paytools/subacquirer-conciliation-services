using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using Newtonsoft.Json.Linq;
using RedeReader.Models.Financeiro;
using System;
using System.Collections.Generic;

namespace RedeReader.Lines.Financeiro
{
    [LineType("032", "Header Matriz", DelimitationType.TextEdi, TypeRecordEdi.TreHeader, typeof(HeaderMatrizModel))]
    public class RegistoHeaderMatriz032 : RecordEdi
    {
        public HeaderMatrizModel Model { get; set; }

        public RegistoHeaderMatriz032()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 003, 0, string.Empty, ' ', "Tipo de Registro", "tipo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 004, 009, 0, string.Empty, ' ', "Nº PV Matriz", "numero_pv_matriz"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 013, 022, 0, string.Empty, ' ', "Nome comercial da matriz", "nome_comercial_matriz"));
            #endregion
        }
    }
}
