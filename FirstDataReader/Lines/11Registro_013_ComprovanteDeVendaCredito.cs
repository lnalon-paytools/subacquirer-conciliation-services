using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using FirstDataReader.Models;

namespace FirstDataReader.Lines
{
    [LineType("013", "Registro 011 Comprovante de Venda Débito", DelimitationType.Comma, TypeRecordEdi.TreHeader, typeof(Line013Model))]
    public class Line013 : RecordEdi
    {
        public Line013Model Model { get; set; }

        public Line013()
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
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 004, 015, string.Empty, ' ', "Número do Resumo de Venda Cartão de Débito", "numero_resumo_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 005, 012, string.Empty, ' ', "Número do Comprovante de Venda Cartão Débito", "numero_comprovante_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 006, 003, string.Empty, ' ', "Bandeira do Cartão", "bandeira_cartao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 007, 019, string.Empty, ' ', "Número do Cartão Mascarado", "numero_cartao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 008, 020, string.Empty, ' ', "Número de Controle do Cliente", "numero_controle_cliente"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 009, 006, string.Empty, ' ', "Número da autorização do emissor", "autorizacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediHoraHHMMSS___________, 010, 008, string.Empty, ' ', "Horário da Transação", "horario_transacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 011, 008, string.Empty, ' ', "Nº de Terminal onde a transação foi capturada", "terminal"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 012, 003, string.Empty, ' ', "Tecnologia utilizada para captura da transação", "tipo_captura"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 013, 001, string.Empty, ' ', "Indica se emissor do cartão nacional ou internacional", "emissor_cartao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 014, 015, string.Empty, ' ', "Valor Bruto das Vendas", "valor_bruto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 015, 015, string.Empty, ' ', "Valor de Desconto", "valor_desconto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 016, 015, string.Empty, ' ', "Valor Líquido", "valor_liquido"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 017, 008, string.Empty, ' ', "Data de pagamento-liquidação", "data_credito"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 018, 050, string.Empty, ' ', "Nome da Operadora de Telefonia", "nome_operadora_recarga"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 019, 015, string.Empty, ' ', "Código do Cliente que capturou a transação de recarga", "codigo_cliente_recarga"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 020, 008, string.Empty, ' ', "Número do Terminal que capturou a transação de recarga", "terminal_recarga"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 021, 009, string.Empty, ' ', "Código autenticação\autorização Recarga", "codigo_recarga"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 022, 006, string.Empty, ' ', "Número do Registro no arquivo", "sequencia_registro"));

            #endregion
        }
    }
}
