using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using FirstDataReader.Models;

namespace FirstDataReader.Lines
{
    [LineType("023", "Registro 023 - Comprovante de Venda Crédito", DelimitationType.Comma, TypeRecordEdi.TreHeader, typeof(Line023Model))]
    public class Line023 : RecordEdi
    {
        public Line023Model Model { get; set; }

        public Line023()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos

            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 003, string.Empty, ' ', "Número do Registro", "numero_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 002, 008, string.Empty, ' ', "Código do Cliente", "codigo_cliente"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 003, 008, string.Empty, ' ', "Data de Pagamento", "data_pagamento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 004, 012, string.Empty, ' ', "Nº do Comprovante de venda cartão de crédito", "numero_comprovante_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 005, 015, string.Empty, ' ', "Valor Líquido do Comprovante de Venda", "valor_liquido_comprovante"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 006, 015, string.Empty, ' ', "Valor Bruto do Comprovante", "valor_bruto_comprovante"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 007, 015, string.Empty, ' ', "Valor da taxa de Desconto", "valor_desconto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 008, 008, string.Empty, ' ', "Data do Comprovante de Venda", "data_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 009, 019, string.Empty, ' ', "Número do Cartão Mascarado", "numero_cartao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 010, 020, string.Empty, ' ', "Número de Controle do Cliente", "numero_controle_cliente"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 011, 006, string.Empty, ' ', "Nº da autorização do emissor do cartão", "autorizacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 012, 001, string.Empty, ' ', "Tipo do crédito", "tipo_pagamento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 013, 001, string.Empty, ' ', "Situação do pagamento", "status_pagamento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 014, 015, string.Empty, ' ', "Nº do Resumo de vendas débito", "numero_resumo_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 015, 050, string.Empty, ' ', "Nome da Operadora de telefonia", "nome_operadora_recarga"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 016, 008, string.Empty, ' ', "Código do Cliente que capturou a transação de recarga", "codigo_cliente_recarga"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 017, 008, string.Empty, ' ', "Nº do Terminal que capturou a transação de recarga", "terminal_recarga"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 018, 009, string.Empty, ' ', "Código autenticação-autorização recarga", "codigo_recarga"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 019, 006, string.Empty, ' ', "Seqüência do Registro no arquivo", "numero_sequencia_registro"));

            #endregion
        }
    }
}
