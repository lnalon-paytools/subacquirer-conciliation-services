using BaseReader.Edi;
using BaseReader.EDI;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;

namespace BanrisulReader.Lines
{
    [LineType("6", "Registro de Parcela do Lançamento")]
    public class HeaderEdiCielo : TRegistroEDI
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
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 001, 002, 0, string.Empty, ' ', "Tipo Registro", "tipo_registro"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 003, 011, 0, string.Empty, ' ', "Rede", "rede"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 014, 015, 0, string.Empty, ' ', "Estabelecimento", "estabelecimento"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 029, 008, 0, string.Empty, ' ', "Data Lançamento", "data_lancamento"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 037, 004, 0, string.Empty, ' ', "Cod Lançamento", "codigo_lancamento"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 041, 002, 0, string.Empty, ' ', "Seq Lançamento", "sequencia_lancamento"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 043, 008, 0, string.Empty, ' ', "Data Movimento", "data_movimento"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 051, 008, 0, string.Empty, ' ', "NSU movimento", "nsu_movimento"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 059, 002, 0, string.Empty, ' ', "Parcelas", "parcelas"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 061, 015, 0, string.Empty, ' ', "Valor", "valor"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 076, 006, 0, string.Empty, ' ', "Tarifa Admin Fixa", "tarifa_admin_fixa"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 082, 006, 0, string.Empty, ' ', "Taxa Administração", "taxa_administrativa"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 088, 010, 0, string.Empty, ' ', "Tarifa Administração", "tarifa_administrativa"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 098, 010, 0, string.Empty, ' ', "Tarifa Comunicação", "tarifa_comunicacao"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 108, 015, 0, string.Empty, ' ', "Valor Líquido", "valor_liquido"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 123, 040, 0, string.Empty, ' ', "Pedido", "pedido"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 163, 014, 0, string.Empty, ' ', "CNPJ Estab", "cnpj_estabelecimento"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 177, 135, 0, string.Empty, ' ', "Reserva", "reserva"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 312, 009, 0, string.Empty, ' ', "Seqüência Registro", "sequencia_registro"));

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
