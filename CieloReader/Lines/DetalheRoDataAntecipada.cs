using System;
using System.Collections.Generic;
using ConsoleAppTesteCielo.EDI;

namespace ConsoleAppTesteCielo.AcquirersLayouts.Cielo.Detalhes
{
    /// <summary>
    /// Tabela J - Tipo 6 - Detalhe dos ROs da data antecipada
    /// </summary>
    public class DetalheRoDataAntecipada : TRegistroEDI
    {
        #region Atributos e Propriedades
        /// <summary>
        /// Constante “6” - Identifi ca o tipo de registro que apresenta as informações de um RO que foi antecipado
        /// </summary>
        public int TipoRegistroArquivo { get; set; }

        /// <summary>
        /// Número do estabelecimento e/ou fi lial onde a venda foi realizada.
        /// </summary>
        public int EstabelecimentoSubmissor { get; set; }

        /// <summary>
        /// Número de operação de antecipação
        /// </summary>
        public int NúmeroOperaçãoAntecipação { get; set; }

        /// <summary>
        /// AAAAMMDD - Data de vencimento original do RO que foi antecipado.
        /// </summary>
        public string DataVencimentoRo { get; set; }

        /// <summary>
        /// Número do RO antecipado
        /// </summary>
        public string NúmeroAntecipado { get; set; }

        /// <summary>
        /// Número da parcela antecipada no caso de RO parcelado, se RO de venda à vista será formatado com zeros
        /// </summary>
        public int ParcelaAntecipada { get; set; }

        /// <summary>
        /// Quantidade de parcelas do RO. No caso de RO de venda à vista, será formatado com zeros
        /// </summary>
        public int TotalParcelas { get; set; }

        /// <summary>
        /// Sinal do valor bruto original do RO “+” identifi ca valor positivo. “-” identifi ca valor negativo.    
        /// </summary>
        public string SinalValorBrutoOriginalRo { get; set; }

        /// <summary>
        /// Valor Bruto original do RO
        /// </summary>
        public decimal ValorBrutoOriginalRo { get; set; }

        /// <summary>
        /// Sinal do valor líquido original do RO “+” identifi ca valor positivo. “-” identifi ca valor negativo.
        /// </summary>
        public string TipoRSinalValorLíquidoOriginalRoRegistro { get; set; }

        /// <summary>
        /// Valor líquido Original do RO
        /// </summary>
        public decimal ValorLíquidoOriginalRo { get; set; }

        /// <summary>
        /// Sinal do valor bruto da antecipação do RO “+” identifi ca valor positivo. “-” identifi ca valor negativo.
        /// </summary>
        public string SinalValorBrutoAntecipaçãoRo { get; set; }

        /// <summary>
        /// Valor líquido original do RO, exceto em eventual débito.
        /// </summary>
        public decimal ValorBrutoAntecipaçãoRo { get; set; }

        /// <summary>
        /// Sinal do valor líquido da antecipação do RO “+” identifi ca valor positivo. “-” identifi ca valor negativo
        /// </summary>
        public string SinalValorLíquidoAntecipaçãoRo { get; set; }

        /// <summary>
        /// Valor líquido efetivamente pago ao estabelecimento, já descontada a taxa de desconto comercial da antecipação
        /// </summary>
        public decimal ValorlíquidoAntecipaçãoRo { get; set; }

        /// <summary>
        /// Código da Bandeira - tabela VI.
        /// </summary>
        public string CódigoBandeira { get; set; }

        /// <summary>
        /// Número Único de identifi cação do RO
        /// </summary>
        public string NúmeroÚnicoRo { get; set; }

        /// <summary>
        /// Reservado para Cielo
        /// </summary>
        public string UsoCielo { get; set; }

        public List<DetalheCvEdiCielo> Cvs { get; set; }
        #endregion

        public DetalheRoDataAntecipada()
        {
            this.TipoRegistro = new TipoRegistroEdiCielo().DetalheROsAntecipados;

            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 001, 001, 0, string.Empty, ' ', "Tipo de Registro","tipo_registro"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 002, 010, 0, string.Empty, ' ', "Estabelecimento Submissor","estabelecimento_submissor"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 012, 009, 0, string.Empty, ' ', "Número da operação de antecipação","numero_operacao_antecipacao"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 021, 008, 0, string.Empty, ' ', "Data de vencimento RO","data_vencimento_ro"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 029, 007, 0, string.Empty, ' ', "Número do RO antecipado","numero_ro_antecipacao"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 036, 002, 0, string.Empty, ' ', "Parcela antecipada","parcela_antecipada"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 038, 002, 0, string.Empty, ' ', "Total de parcelas","total_de_parcelas"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 040, 001, 0, string.Empty, ' ', "Sinal do valor bruto original do RO","sinal_valor_bruto_original_ro"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 041, 013, 0, string.Empty, ' ', "Valor bruto original do RO","valor_bruto_original_ro"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 054, 001, 0, string.Empty, ' ', "Sinal do valor líquido original do RO ","sinal_valor_liquido_original_ro"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 055, 013, 0, string.Empty, ' ', "Valor líquido original do RO","valor_liquido_original_ro"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 068, 001, 0, string.Empty, ' ', "Sinal do valor bruto da antecipação do RO","sinal_valor_bruto_antecipacao_ro"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 069, 013, 0, string.Empty, ' ', "Valor bruto da antecipação do RO","valor_bruto_antecipacao_ro"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 082, 001, 0, string.Empty, ' ', "Sinal do valor líquido da antecipação do RO","sinal_valor_liquido_antecipacao_ro"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 083, 013, 0, string.Empty, ' ', "Valor líquido da antecipação do RO","valor_liquido_antecipacao_ro"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 096, 003, 0, string.Empty, ' ', "Código da Bandeira ","codigo_bandeira"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 099, 022, 0, string.Empty, ' ', "Número Único do RO ","numero_unico_ro"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 121, 130, 0, string.Empty, ' ', "Uso Cielo","uso_cielo"));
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

            //
            this.TipoRegistroArquivo = Convert.ToInt32(this._CamposEDI[0].ValorNatural);
            this.EstabelecimentoSubmissor = Convert.ToInt32(this._CamposEDI[1].ValorNatural);
            this.NúmeroOperaçãoAntecipação = Convert.ToInt32(this._CamposEDI[2].ValorNatural);
            this.DataVencimentoRo = Convert.ToString(this._CamposEDI[3].ValorNatural);
            this.NúmeroAntecipado = Convert.ToString(this._CamposEDI[4].ValorNatural);
            this.ParcelaAntecipada = Convert.ToInt32(this._CamposEDI[5].ValorNatural);
            this.TotalParcelas = Convert.ToInt32(this._CamposEDI[6].ValorNatural);
            this.SinalValorBrutoOriginalRo = Convert.ToString(this._CamposEDI[7].ValorNatural);
            this.ValorBrutoOriginalRo = Convert.ToInt32(this._CamposEDI[8].ValorNatural);
            this.TipoRSinalValorLíquidoOriginalRoRegistro = Convert.ToString(this._CamposEDI[9].ValorNatural);
            this.ValorLíquidoOriginalRo = Convert.ToDecimal(this._CamposEDI[10].ValorNatural);
            this.SinalValorBrutoAntecipaçãoRo = Convert.ToString(this._CamposEDI[11].ValorNatural);
            this.ValorBrutoAntecipaçãoRo = Convert.ToDecimal(this._CamposEDI[12].ValorNatural);
            this.SinalValorLíquidoAntecipaçãoRo = Convert.ToString(this._CamposEDI[13].ValorNatural);
            this.SinalValorLíquidoAntecipaçãoRo = Convert.ToString(this._CamposEDI[14].ValorNatural);
            this.CódigoBandeira = Convert.ToString(this._CamposEDI[15].ValorNatural);
            this.NúmeroÚnicoRo = Convert.ToString(this._CamposEDI[16].ValorNatural);
            //this.UsoCielo = Convert.ToString(this._CamposEDI[17].ValorNatural);
            //
        }
    }
}
