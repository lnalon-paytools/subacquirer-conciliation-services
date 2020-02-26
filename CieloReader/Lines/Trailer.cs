using BaseReader.Edi;
using BaseReader.EDI;
using System;
using BaseReader.Edi.Enuns;
using CieloReader.Models;

namespace CieloReader.Lines
{
    [LineType("9", "Trailer", DelimitationType.TextEdi, TypeRecordEdi.TreTrailler,typeof(TrailerModel))]
    public class TrailerEdiCielo : RecordEdi
    {
        public TrailerModel Model { get; set; }

        public TrailerEdiCielo()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 001, 0, string.Empty, ' ', "Tipo de Registro", "tipo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 002, 011, 0, string.Empty, ' ', "Total de Registro", "total_registros"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 013, 238, 0, string.Empty, ' ', "Uso Cielo", "uso_cielo"));
            #endregion
        }
    }
}
