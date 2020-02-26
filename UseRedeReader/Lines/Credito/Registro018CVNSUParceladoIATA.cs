using BaseReader.Edi;
using BaseReader.EDI;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;

namespace RedeReader.Lines
{
    [LineType("018", "Registro CV NSU Parcelado IATA")]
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
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 013, 009, 0, string.Empty, ' ', "Número do RV", "numero_rv"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 022, 008, 0, string.Empty, ' ', "Data do CV/NSU (DDMMAAAA)", "data_cv_nsu"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 030, 008, 0, string.Empty, ' ', "Zeros", "zeros"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 038, 015, 0, string.Empty, ' ', "Valor do CV/NSU", "valor_cv_nsu"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 053, 015, 0, string.Empty, ' ', "Valor da taxa de embarque", "valor_taxa_embarque"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 068, 016, 0, string.Empty, ' ', "Número do cartão", "numero_cartao"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 084, 003, 0, string.Empty, ' ', "Status do CV/NSU (1)", "status_cv_nsu_1"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 087, 002, 0, string.Empty, ' ', "Número de parcelas", "numero_parcelas"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 089, 012, 0, string.Empty, ' ', "Número do CV/NSU", "numero_cv_nsu"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 101, 013, 0, string.Empty, ' ', "Número de referência", "numero_referencia"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 114, 015, 0, string.Empty, ' ', "Valor do desconto", "valor_desconto"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 129, 006, 0, string.Empty, ' ', "Número autorização", "numero_autorizacao"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 135, 006, 0, string.Empty, ' ', "Hora da transação (HHMMSS)", "hora_transacao"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 141, 016, 0, string.Empty, ' ', "Número do bilhete", "numero_bilhete"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 157, 016, 0, string.Empty, ' ', "Número do bilhete", "numero_bilhete"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 173, 016, 0, string.Empty, ' ', "Número do bilhete", "numero_bilhete"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 189, 016, 0, string.Empty, ' ', "Número do bilhete", "numero_bilhete"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 205, 001, 0, string.Empty, ' ', "Tipo de captura", "tipo_captura"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 206, 017, 0, string.Empty, ' ', "Valor líquido", "valor_liquido"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 221, 015, 0, string.Empty, ' ', "Valor líquido da primera parcela", "valor_liquido_primeira_parcela"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 236, 015, 0, string.Empty, ' ', "Valor líquido das demais parcelas", "valor_liquido_demais_parcelas"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 251, 008, 0, string.Empty, ' ', "Número do terminal", "numero_terminal"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 258, 003, 0, string.Empty, ' ', "Sigla do país", "sigla_pais"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 261, 001, 0, string.Empty, ' ', "Bandeira", "bandeira"));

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
