using BaseReader.Edi;
using BaseReader.EDI;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;

namespace RedeReader.Lines
{
    [LineType("016", "Registro RV IATA")]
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
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 022, 003, 0, string.Empty, ' ', "Número do banco", "numero_banco"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 025, 005, 0, string.Empty, ' ', "Número da agência", "numero_agencia"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 030, 011, 0, string.Empty, ' ', "Número da conta-corrente", "numero_conta-corrente"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 041, 008, 0, string.Empty, ' ', "Data do RV (DDMMAAAA)", "data_rv"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 049, 005, 0, string.Empty, ' ', "Quantidade de CV/NSUs", "quantidade_cv_nsus"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 054, 015, 0, string.Empty, ' ', "Valor bruto", "valor_bruto"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 069, 015, 0, string.Empty, ' ', "Valor da taxa de embarque", "valor_taxa_embarque"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 084, 015, 0, string.Empty, ' ', "Valor rejeitado", "valor_rejeitado"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 099, 015, 0, string.Empty, ' ', "Valor do desconto", "valor_desconto"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 114, 015, 0, string.Empty, ' ', "Valor líquido", "valor_liquido"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 129, 008, 0, string.Empty, ' ', "Data de crédito (DDMMAAAA)", "data_credito"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 137, 001, 0, string.Empty, ' ', "Bandeira (2)", "bandeira_2"));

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
