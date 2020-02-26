using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using FirstDataReader.Models;

namespace FirstDataReader.Lines
{
    [LineType("016", "Registro 016 - Comprovante de Venda Parcelado ", DelimitationType.Comma, TypeRecordEdi.TreHeader, typeof(Line016Model))]
    public class Line016 : RecordEdi
    {
        public Line016Model Model { get; set; }

        public Line016()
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
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 007, 019, string.Empty, ' ', "Nº do Cartão Mascarado", "numero_cartao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 008, 020, string.Empty, ' ', "Nº de Controle do Cliente", "numero_controle_cliente"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 009, 006, string.Empty, ' ', "Nº da autorização do emissor do cartão", "autorizacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 010, 008, string.Empty, ' ', "Horário da transação", "horario_transacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 011, 008, string.Empty, ' ', "Nº de terminal onde a transação foi capturada", "terminal"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 012, 003, string.Empty, ' ', "Tecnologia utilizada para captura da transação", "tipo_captura"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 013, 001, string.Empty, ' ', "Indica se emissor do cartão nacional ou internacional", "emissor_cartao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 014, 002, string.Empty, ' ', "Total de parcelas do comprovante de vendas crédito parcelado", "total_parcelas_comprovante"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 015, 015, string.Empty, ' ', "Valor bruto da venda", "valor_bruto_comprovante"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 016, 015, string.Empty, ' ', "Valor de Desconto", "valor_desconto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 017, 015, string.Empty, ' ', "Valor líquido", "valor_liquido_comprovante"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 018, 015, string.Empty, ' ', "Valor líquido da primeira parcela da venda", "valor_primeira_parcela_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 019, 008, string.Empty, ' ', "Data de pagamento-liquidação da primeira parcela", "data_credito_primeira_parcela"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 020, 006, string.Empty, ' ', "Número do Registro no Arquivo", "numero_sequencia_registro"));

            #endregion
        }
    }
}
