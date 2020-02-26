using BaseReader.Edi;
using BaseReader.EDI;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using BaseReader.Edi.Enuns;
using GlobalReader.Models;

namespace GlobalReader.Lines
{
    [LineType("A9", "Registro A9 Trailer de Arquivo", DelimitationType.TextEdi, TypeRecordEdi.TreTrailler,typeof(TrailerModel))]
    public class TrailerEdiGlobal : RecordEdi
    {
        public TrailerModel Model { get; set; }

        public TrailerEdiGlobal()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 002, 0, string.Empty, ' ', "Código do registro", "codigo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 003, 006, 0, string.Empty, ' ', "Total geral de registros", "total_geral_registros"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 009, 006, 0, string.Empty, ' ', "NSEQ do registro", "nseq_registro"));
            
            #endregion
        }
    }
}
