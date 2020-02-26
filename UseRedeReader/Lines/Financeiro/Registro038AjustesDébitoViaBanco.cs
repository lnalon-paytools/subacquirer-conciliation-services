using BaseReader.Edi;
using BaseReader.EDI;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;

namespace CieloReader.Lines
{
    [LineType("38", "Ajustes a Débito via Banco")]
    public class Header030Rede : TRegistroEDI
    {
        public HeaderEdiCielo()
        {
            this.TipoRegistro = TipoRegistroEdi.TreHeader;

            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 001, 003, 0, string.Empty, ' ', "Tipo de Registro", "tipo_registro"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 004, 009, 0, string.Empty, ' ', "Número do PV", "numero_pv"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 013, 011, 0, string.Empty, ' ', "Número do documento", "numero_documento"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 024, 008, 0, string.Empty, ' ', "Data da emissão (DDMMAAAA)", "data_emissao_ddmmaaaa"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 032, 015, 0, string.Empty, ' ', "Valor do débito", "valor_debito"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 047, 001, 0, string.Empty, ' ', "D (Débito)", "d_debito"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 048, 003, 0, string.Empty, ' ', "Banco", "banco"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 051, 006, 0, string.Empty, ' ', "Agência", "agencia"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 057, 011, 0, string.Empty, ' ', "Conta-Corrente", "conta_corrente"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 068, 009, 0, string.Empty, ' ', "Número do RV original", "data_geração_arquivo"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 077, 008, 0, string.Empty, ' ', "Data RV original", "data_rv_original"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 085, 015, 0, string.Empty, ' ', "Valor do crédito original", "valor_credito_original"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 100, 002, 0, string.Empty, ' ', "Motivo do débito (Cód. da tabela item III)", "motivo_debito_codigo_tabela_item_iii"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 102, 028, 0, string.Empty, ' ', "Motivo do débito (String - tabela item III)", "motivo_debito_string_tabela_item_iii"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 130, 016, 0, string.Empty, ' ', "Número do cartão", "numero_cartao"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 146, 015, 0, string.Empty, ' ', "Número de referência	da carta/fax", "numero_referencia_carta_fax"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 161, 006, 0, string.Empty, ' ', "Mês de referência (serviços, POS, etc.)", "mes_referencia_servicos_pos_etc"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 167, 008, 0, string.Empty, ' ', "Data da carta", "data_carta"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 175, 015, 0, string.Empty, ' ', "Valor do cancelamento solicitado", "valor_cancelamento_solicitado"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 190, 015, 0, string.Empty, ' ', "Número do processo", "numero_processo"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 205, 009, 0, string.Empty, ' ', "Nº PV original", "numero_pv_original"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 214, 008, 0, string.Empty, ' ', "Data da transação CV", "data_transacao_cv"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 222, 012, 0, string.Empty, ' ', "Número do NSU (motivos 16, 18 e 23)", "numero_nsu_motivos_16_18_23"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 234, 009, 0, string.Empty, ' ', "Número do resumo do débito", "numero_resumo_debito"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 243, 008, 0, string.Empty, ' ', "Data do débito (DDMMAAAA)", "data_debito_ddmmaaaa"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 251, 015, 0, string.Empty, ' ', "Valor da transação original", "valor_transacao_original"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 266, 006, 0, string.Empty, ' ', "Número da autorização", "numero_autorizacao"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 272, 001, 0, string.Empty, ' ', "Tipo de débito", "tipo_debito"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 273, 015, 0, string.Empty, ' ', "Valor do débito total", "valor debito_total"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 288, 015, 0, string.Empty, ' ', "Valor pendente", "valor_pendente"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 301, 001, 0, string.Empty, ' ', "Bandeira do RV de origem (2)", "bandeira_rv_origem_2"));

            #endregion
        }

        protected void ValidaHeader()
        {

        }

        /// <summary>
        /// Aqui iremos atribuir os valores das propriedades em cada campo correspondente do Registro EDI
        /// e codificaremos a linha para obter uma string formatada com o nosso layout.
        /// Repare que declarei as propriedades em uma ordem tal que a adição dos objetos TCampoRegistroEDI na propriedade
        /// _CamposEDI siga a mesma ordem. Portanto, utilizarei o índice na atribuição.
        /// </summary>
        public override void CodificarLinha()
        {
            #region Todos os Campos
            //PARA LEITURA DO RETORNO BANCÁRIO NÃO PRECISAMOS IMPLEMENTAR ESSE MÉTODO           
            #endregion
            //
            base.CodificarLinha(); //Aqui que eu chamo efetivamente a rotina de codificação; o resultado será exibido na propriedade LinhaRegistro.
        }

        /// <summary>
        /// Agora, faço o inverso da codificação. Decodifico o valor da propriedade LinhaRegistro e separo em cada campo.
        /// Cada campo é separado na propriedade ValorNatural de cada item da prop. _CamposEDI. Como esta é do tipo object, para atribuir
        /// nas propriedades do registro é necessário fazer um cast para o tipo de dado adequado. Caso ocorra algum erro na decodificação,
        /// uma exceção será disparada, provavelmente por causa de impossibilidade de fazer um cast na classe pai. Portanto, o layout deve estar
        /// correto!
        /// </summary>
        public override void DecodificarLinha()
        {
            base.DecodificarLinha();
        }
    }
}
