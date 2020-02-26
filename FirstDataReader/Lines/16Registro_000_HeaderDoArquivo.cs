using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using FirstDataReader.Models;

namespace FirstDataReader.Lines
{
    [LineType("000", "Registro 000 Header do Arquivo", DelimitationType.Comma, TypeRecordEdi.TreHeader, typeof(Line000Model))]
    public class Line000 : RecordEdi
    {
        public Line000Model Model { get; set; }

        public Line000()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos

            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 003, string.Empty, ' ', "Número do Registro", "tipo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 002, 008, string.Empty, ' ', "Data de Geração do Arquivo", "data_processamento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 003, 050, string.Empty, ' ', "First Data do Brasil", "nome_adquirente"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 004, 025, string.Empty, ' ', "Movimentação Financeira", "tipo_arquivo"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 005, 008, string.Empty, ' ', "Nº de Seqüência de Geração do Arquivo", "numero_arquivo"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 006, 008, string.Empty, ' ', "Código do Cliente (Grupo-Matriz ou Filial)", "codigo_cliente"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 006, 008, string.Empty, ' ', "Código do Cliente (Grupo-Matriz ou Filial)", "codigo_afiliacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 007, 050, string.Empty, ' ', "Nome do Cliente (Nome do Grupo-Matriz-Filial)", "nome_cliente"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 008, 015, string.Empty, ' ', "Processamento-Reprocessamento", "tipo_processamento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 009, 001, string.Empty, ' ', "Versão do Arquivo", "layout_arquivo"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 010, 006, string.Empty, ' ', "Seqüência do Registro no arquivo", "numero_sequencia_registro"));
            
            #endregion
        }
    }
}
