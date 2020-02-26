using BaseReader.Edi;
using BaseReader.EDI;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using BaseReader.Edi.Enuns;
using GlobalReader.Models;

namespace GlobalReader.Lines
{
    [LineType("AJ", "Registro AJ – Ajuste a Crédito e Ajuste a Débito ", DelimitationType.TextEdi, TypeRecordEdi.TreDetalhe, typeof(AjustmentModel))]
    public class RegistroAjEdiGlobal : RecordEdi
    {
        public AjustmentModel Model { get; set; }

        public RegistroAjEdiGlobal()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 002, 0, string.Empty, ' ', "Código do registro", "codigo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 003, 015, 0, string.Empty, ' ', "Identificação da Loja", "identificacao_loja"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 018, 012, 0, string.Empty, ' ', "NSU Host da transação original ", "nsu_host_transacao_original"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataAAAAMMDD_________, 030, 008, 0, string.Empty, ' ', "Data da transação", "data_transacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 038, 002, 0, string.Empty, ' ', "Número da Parcela", "numero_parcela"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 040, 012, 0, string.Empty, ' ', "NSU Host da transação", "nsu_host_transacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataAAAAMMDD_________, 052, 008, 0, string.Empty, ' ', "Data da transação AJ ", "data_transacao_aj"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediHoraHHMMSS___________, 060, 006, 0, string.Empty, ' ', "Horário da transação", "horario_transacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 066, 001, 0, string.Empty, ' ', "Tipo de lançamento", "tipo_lancamento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataAAAAMMDD_________, 067, 008, 0, string.Empty, ' ', "Data de lançamento", "data_lancamento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 075, 001, 0, string.Empty, ' ', "Meio de Captura", "meio_captura"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 076, 001, 0, string.Empty, ' ', "Tipo de Ajuste", "tipo_ajuste"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 077, 003, 0, string.Empty, ' ', "Código do Ajuste", "codigo_ajuste"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 080, 030, 0, string.Empty, ' ', "Descrição do Motivo do Ajuste ", "descricao_motivo_ajuste"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 110, 011, 0, string.Empty, ' ', "Valor Bruto ", "valor_bruto_venda"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 121, 011, 0, string.Empty, ' ', "Valor do Desconto", "valor_desconto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 132, 011, 0, string.Empty, ' ', "Valor Líq", "valor_liquido"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 143, 003, 0, string.Empty, ' ', "Banco", "banco"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 146, 006, 0, string.Empty, ' ', "Agência", "agencia"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 152, 011, 0, string.Empty, ' ', "Conta", "conta"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 163, 019, 0, string.Empty, ' ', "Número do Cartão", "numero_cartao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 182, 003, 0, string.Empty, ' ', "Código da Bandeira", "codigo_bandeira"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 185, 003, 0, string.Empty, ' ', "Código do Produto", "codigo_produto"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 188, 011, 0, string.Empty, ' ', "Valor Tx de antecipação", "valor_tx_antecipacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 199, 011, 0, string.Empty, ' ', "Valor líquido antecipado", "valor_liquido_antecipado"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 210, 030, 0, string.Empty, ' ', "Código do Pedido", "codigo_pedido"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 240, 006, 0, string.Empty, ' ', "NSEQ", "nseq"));

            #endregion
        }
    }
}
