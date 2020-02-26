using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using FirstDataReader.Models;

namespace FirstDataReader.Lines
{
    [LineType("017", "Registro 017 - Parcelas do Comprovante de Venda Parcelado", DelimitationType.Comma, TypeRecordEdi.TreHeader, typeof(Line017Model))]
    public class Line017 : RecordEdi
    {
        public Line017Model Model { get; set; }

        public Line017()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos

            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 003, string.Empty, ' ', "Número do Registro", "tipo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 002, 008, string.Empty, ' ', "Código do Cliente", "codigo_cliente"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 003, 008, string.Empty, ' ', "Data da Venda", "data_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 004, 015, string.Empty, ' ', "Nº do Resumo de Vendas Crédito Parcelado", "numero_resumo_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 005, 012, string.Empty, ' ', "Nº do Comprovante de Venda Crédito Parcelado", "numero_comprovante_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 006, 003, string.Empty, ' ', "Bandeira do Cartão", "bandeira_cartao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 007, 015, string.Empty, ' ', "Valor líquido", "valor_liquido_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 008, 002, string.Empty, ' ', "Nº da parcela do comprovante", "parcela_comprovante"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 009, 003, string.Empty, ' ', "Nº de parcelas da venda (total)", "total_parcelas_comprovante"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 010, 015, string.Empty, ' ', "Valor Líquido da Parcela do comprovante", "valor_liquido_parcela"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 011, 008, string.Empty, ' ', "Data de pagamento-liquidação da Parcela", "data_credito_parcela"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 012, 006, string.Empty, ' ', "Número do Registro no Arquivo", "numero_sequencia_registro"));
            
            #endregion
        }
    }
}
