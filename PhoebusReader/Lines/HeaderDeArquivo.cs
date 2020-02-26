using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using PhoebusReader.Models;

namespace PhoebusReader.Lines
{
    [LineType("001", "Registro 0001 Header de Arquivo", DelimitationType.TextEdi, TypeRecordEdi.TreHeader, typeof(HeaderModel))]
    public class HeaderEdiPhoebus : RecordEdi
    {
        public HeaderModel Model { get; set; }

        public HeaderEdiPhoebus()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 003, 0, string.Empty, ' ', "Tipo do registro", "tipo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 004, 002, 0, string.Empty, ' ', "Tipo do arquivo", "tipo_arquivo"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 006, 003, 0, string.Empty, ' ', "Versão do layout", "versao_layout"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 009, 003, 0, string.Empty, ' ', "Facilitador", "facilitador"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 012, 010, 0, string.Empty, ' ', "Data Movimento", "data_movimento"));

            #endregion
        }
    }
}
