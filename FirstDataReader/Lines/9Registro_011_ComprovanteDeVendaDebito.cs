using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using FirstDataReader.Models;

namespace FirstDataReader.Lines
{
    [LineType("011", "Registro 011 Comprovante de Venda Débito", DelimitationType.Comma, TypeRecordEdi.TreDetalhe, typeof(Line011Model))]
    public class Line011 : RecordEdi
    {
        public Line011Model Model { get; set; }

        public Line011()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos

            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 003, string.Empty, ' ', "Número do Registro", "numero_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 002, 008, string.Empty, ' ', "Código do Cliente", "codigo_cliente"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 003, 008, string.Empty, ' ', "Data da Venda", "data_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 004, 015, string.Empty, ' ', "Número do Resumo de Venda Cartão de Débito", "numero_resumo_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 005, 012, string.Empty, ' ', "Número do Comprovante de Venda Cartão Débito", "numero_comprovante_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 006, 003, string.Empty, ' ', "Tipo de venda débito (avista-pré-datado)", "tipo_venda_comprovante"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 007, 003, string.Empty, ' ', "Bandeira do Cartão", "bandeira_cartao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 008, 019, string.Empty, ' ', "Número do Cartão Mascarado", "numero_cartao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 009, 020, string.Empty, ' ', "Número de Controle do Cliente", "numero_controle_cliente"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 010, 006, string.Empty, ' ', "Número da autorização do emissor", "autorizacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediHoraHHMMSS___________, 011, 008, string.Empty, ' ', "Horário da Transação", "horario_transacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 012, 008, string.Empty, ' ', "Nº de Terminal onde a transação foi capturada", "numero_terminal"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 013, 003, string.Empty, ' ', "Tecnologia utilizada para captura da transação", "tipo_captura"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 014, 001, string.Empty, ' ', "Indica se emissor do cartão nacional ou internacional", "emissor_cartao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 015, 015, string.Empty, ' ', "Valor Bruto das Vendas", "valor_bruto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 016, 015, string.Empty, ' ', "Valor de Desconto", "valor_desconto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 017, 015, string.Empty, ' ', "Valor Líquido", "valor_liquido"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 018, 008, string.Empty, ' ', "Data de pagamento-liquidação", "data_credito"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 019, 050, string.Empty, ' ', "Nome da Operadora de Telefonia", "nome_operadora_recarga"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 020, 015, string.Empty, ' ', "Código do Cliente que capturou a transação de recarga", "codigo_cliente_recarga"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 021, 008, string.Empty, ' ', "Número do Terminal que capturou a transação de recarga", "terminal_recarga"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 022, 009, string.Empty, ' ', "Código autenticação-autorização Recarga", "codigo_recarga"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 023, 006, string.Empty, ' ', "Número do Registro no arquivo", "sequencia_registro"));

            #endregion
        }
    }
}
