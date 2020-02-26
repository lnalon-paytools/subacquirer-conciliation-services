using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using VeroReader.Models;

namespace VeroReader.Lines
{
    [LineType("00", "Registro 00 Header de Arquivo", DelimitationType.TextEdi, TypeRecordEdi.TreHeader,typeof(HeaderModel))]
    public class HeaderVero : RecordEdi
    {
        public HeaderModel Model { get; set; }
            
        public HeaderVero()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 002, 0, string.Empty, ' ', "Tipo Registro", "tipo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 003, 040, 0, string.Empty, ' ', "Nome do Arquivo", "nome_arquivo"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 043, 008, 0, string.Empty, ' ', "Identificador do Arquivo", "identificador_arquivo"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataAAAAMMDD_________, 051, 008, 0, string.Empty, ' ', "Data Referência Vero", "data_referencia"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataAAAAMMDD_________, 059, 008, 0, string.Empty, ' ', "Data Geração", "data_geracao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediHoraHHMMSS___________, 067, 006, 0, string.Empty, ' ', "Hora Geração ", "hora_geracao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 073, 010, 0, string.Empty, ' ', "Origem", "origem"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 083, 014, 0, string.Empty, ' ', "CNPJ Conveniado", "cnpj_conveniado"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 097, 215, 0, string.Empty, ' ', "Brancos", "brancos"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 312, 009, 0, string.Empty, ' ', "Sequência Registro", "sequencia_registro"));

            #endregion
        }
    }
}
