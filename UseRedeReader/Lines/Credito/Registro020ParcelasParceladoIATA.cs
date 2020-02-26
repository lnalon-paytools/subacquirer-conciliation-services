using BaseReader.Edi;
using BaseReader.EDI;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;

namespace RedeReader.Lines
{
    [LineType("020", "Registro Parcelas Parcelado IATA")]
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
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 022, 008, 0, string.Empty, ' ', "Data do RV (DDMMAAAA)", "data_rv"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 030, 008, 0, string.Empty, ' ', "Brancos", "brancos"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 038, 002, 0, string.Empty, ' ', "Número da parcela", "numero_parcela"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 040, 015, 0, string.Empty, ' ', "Valor da parcela bruto", "valor_parcela_bruto"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 055, 015, 0, string.Empty, ' ', "Valor do desconto sobre a parcela", "valor_desconto_sobre_parcela"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 070, 015, 0, string.Empty, ' ', "Valor da parcela líquida", "valor_parcela_liquida"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 085, 008, 0, string.Empty, ' ', "Data do crédito (DDMMAAAA)", "data_credito"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 093, 932, 0, string.Empty, ' ', "Livre", "livre"));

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
