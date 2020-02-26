using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;

namespace FirstDataReader.Lines
{
    [LineType("103", "Registro 103 Header Centralizadora-Subsidiaria", DelimitationType.Comma, TypeRecordEdi.TreHeader)]
    public class Line103 : RecordEdi
    {
        public Line103()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos

            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 003, string.Empty, ' ', "Número do Registro", "tipo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 002, 008, string.Empty, ' ', "Data de Geração do Arquivo", "data_processamento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 003, 008, string.Empty, ' ', "Código do Cliente", "codigo_cliente"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 004, 050, string.Empty, ' ', "Nome do Cliente", "nome_cliente"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 005, 006, string.Empty, ' ', "Seqüência do Registro no Arquivo", "numero_sequencia_registro"));
                        
            #endregion
        }
    }
}
