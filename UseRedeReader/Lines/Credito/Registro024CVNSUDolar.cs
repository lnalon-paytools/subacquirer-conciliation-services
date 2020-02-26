using BaseReader.Edi;
using BaseReader.EDI;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;

namespace RedeReader.Lines
{
    [LineType("024", "Registro CV NSU Dólar")]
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
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 013, 009, 0, string.Empty, ' ', "Número do RV", "numero_RV"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 022, 008, 0, string.Empty, ' ', "Data do CV/NSU (DDMMAAAA)", "data_cv_nsu_ddmmaaaa"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 030, 008, 0, string.Empty, ' ', "Zeros", "zeros"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 038, 015, 0, string.Empty, ' ', "Valor do CV/NSU", "valor_cv_nsu"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 053, 015, 0, string.Empty, ' ', "Valor da gorjeta", "valor_gorjeta"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 068, 016, 0, string.Empty, ' ', "Número do cartão", "numero_cartao"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 084, 003, 0, string.Empty, ' ', "Status do CV/NSU (4)", "status_cv_nsu_4"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 087, 009, 0, string.Empty, ' ', "Cotação do dólar", "cotacao_dolar"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 096, 008, 0, string.Empty, ' ', "Data da cotação (DDMMAAAA)", "data_cotacao"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 104, 012, 0, string.Empty, ' ', "Número do CV/NSU", "numero_cv_nsu"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 116, 013, 0, string.Empty, ' ', "Número de referência", "numero_referencia"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 129, 015, 0, string.Empty, ' ', "Valor do desconto", "valor_desconto"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 144, 006, 0, string.Empty, ' ', "Número da autorização", "numero_autorizacao"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 150, 006, 0, string.Empty, ' ', "Hora da transação (HHMMSS)", "hora_transacao"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 156, 008, 0, string.Empty, ' ', "Número do terminal", "numero_terminal"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 164, 001, 0, string.Empty, ' ', "Tipo de captura", "tipo_captura"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 165, 003, 0, string.Empty, ' ', "Sigla do país", "sigla_pais"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 168, 001, 0, string.Empty, ' ', "Bandeira", "bandeira"));
            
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
