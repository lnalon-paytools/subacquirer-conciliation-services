using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using PhoebusReader.Models;

namespace PhoebusReader.Lines
{
    [LineType("999", "Registro 999 Trailer de Arquivo", DelimitationType.TextEdi, TypeRecordEdi.TreTrailler, typeof(TrailerModel))]
    public class TrailerEdiPhoebus : RecordEdi
    {
        public TrailerModel Model { get; set; }

        public TrailerEdiPhoebus()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 003, 0, string.Empty, ' ', "Tipo do registro", "tipo_registro"));
           // this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 004, 020, 0, string.Empty, ' ', "Total geral de registros", "total_geral_registros"));
            
            #endregion
        }
    }
}
