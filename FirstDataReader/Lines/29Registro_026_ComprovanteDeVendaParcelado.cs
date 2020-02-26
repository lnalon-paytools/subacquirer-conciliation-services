using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using FirstDataReader.Models;

namespace FirstDataReader.Lines
{
    [LineType("026", "Registro 026 Comprovante de Venda Parcelado", DelimitationType.Comma, TypeRecordEdi.TreHeader, typeof(Line026Model))]
    public class Line026 : RecordEdi
    {
        public Line026Model Model { get; set; }

        public Line026()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos

            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 003, string.Empty, ' ', "Número do Registro", "tipo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 002, 008, string.Empty, ' ', "Código do Cliente", "codigo_cliente"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 003, 008, string.Empty, ' ', "Data de Pagamento", "data_pagamento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 004, 012, string.Empty, ' ', "Nº do comprovante de venda crédito parcelado", "numero_comprovante_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 005, 015, string.Empty, ' ', "Valor líquido da parcela do comprovante", "valor_liquido_parcela"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 006, 002, string.Empty, ' ', "Nº da parcela do comprovante", "parcela_comprovante"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 007, 002, string.Empty, ' ', "Total de parcela do comprovante", "total_parcela_comprovante"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 008, 015, string.Empty, ' ', "Valor Bruto da Venda", "valor_bruto_comprovante"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 009, 015, string.Empty, ' ', "Valor de Desconto", "valor_desconto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 010, 008, string.Empty, ' ', "Data da Venda do comprovante", "data_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 011, 019, string.Empty, ' ', "Número do Cartão Mascarado", "numero_cartao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 012, 020, string.Empty, ' ', "Número de Controle do cliente", "numero_controle_cliente"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 013, 006, string.Empty, ' ', "Número da autorização do emissor do cartão", "autorizacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 014, 001, string.Empty, ' ', "Tipo do Crédito", "tipo_pagamento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 015, 001, string.Empty, ' ', "Situação do Pagamento", "status_pagamento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 016, 015, string.Empty, ' ', "Nº do Resumo de venda crédito parcelado", "numero_resumo_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 017, 002, string.Empty, ' ', "Nº da Parcela do resumo de venda crédito parcelado", "parcela_resumo_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 018, 006, string.Empty, ' ', "Seqüência do Registro no arquivo", "numero_sequencia_registro"));
                        
            #endregion
        }
    }
}
