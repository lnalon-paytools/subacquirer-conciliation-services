using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;

namespace FirstDataReader.Lines
{
    [LineType("032", "Registro 032 Solicitação de Comprovante Chargeback - Evidencia da Venda", DelimitationType.Comma, TypeRecordEdi.TreHeader)]
    public class Line032 : RecordEdi
    {
        public Line032()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos

            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 003, string.Empty, ' ', "Número do Registro", "tipo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 002, 008, string.Empty, ' ', "Código do Cliente para o Ajuste", "codigo_cliente_ajustado"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 003, 008, string.Empty, ' ', "Data da solicitação", "data_pedido_copia"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 004, 012, string.Empty, ' ', "Número do Comprovante de Venda", "numero_comprovante_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 005, 003, string.Empty, ' ', "Código Bandeira do Cartão", "bandeira_cartao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 006, 019, string.Empty, ' ', "Número do Cartão Mascarado", "numero_cartao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 007, 020, string.Empty, ' ', "Número de Controle do Cliente", "numero_controle_cliente"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 008, 006, string.Empty, ' ', "Número da autorização do emissor do cartão", "autorizacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 009, 001, string.Empty, ' ', "Tipo de Venda do Resumo (Débito, Crédito, Parcelado)", "tipo_venda_comprovante"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 010, 008, string.Empty, ' ', "Data da Venda", "data_comprovante_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 011, 015, string.Empty, ' ', "Valor Bruto da Venda", "valor_bruto_comprovante"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 012, 015, string.Empty, ' ', "Número do Processo de Chargeback", "numero_processo_chargeback"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 013, 005, string.Empty, ' ', "Código do Motivo do Chargeback (tabela das bandeiras)", "codigo_motivo_chargeback"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataDDMMAAAA_________, 014, 008, string.Empty, ' ', "Data Limite para envio\resposta", "data_limite_resposta"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediInteiro______________, 015, 006, string.Empty, ' ', "Seqüência do Registro no arquivo", "numero_sequencia_registro"));
                        
            #endregion
        }
    }
}
