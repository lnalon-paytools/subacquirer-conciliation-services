using System;
using ConsoleAppTesteCielo.EDI;

namespace ConsoleAppTesteCielo.AcquirersLayouts.Cielo.Detalhes
{
    /// <summary>
    /// Tabela I - Tipo 5 - Detalhe da operação de antecipação de recebíveis
    /// </summary>
    public class DetalheOpArv : TRegistroEDI
    {
        #region Atributos e Propriedades
        /// <summary>
        /// Constante “5” - Identifi ca o tipo de registro que apresenta as informações de uma operação de antecipação.
        /// </summary>
        public string TipoRegistroArquivo { get; set; }

        /// <summary>
        /// Número do estabelecimento e/ou fi lial onde a venda foi realizada.
        /// </summary>
        public string EstabelecimentoPagamentoSubmissão { get; set; }

        /// <summary>
        /// Número da operação fi nanceira, também apresentado no registro tipo 1 na data de liquidação do RO.
        /// </summary>
        public string NúmeroOperaçãoFinanceira { get; set; }

        /// <summary>
        /// Data de crédito da operação AAAAMMDD - Data de pagamento da operação
        /// </summary>
        public string DataCréditoPperação { get; set; }

        /// <summary>
        /// Sinal do valor bruto da antecipação à vista “+” identifi ca valor positivo. “-” identifi ca valor negativo.
        /// </summary>
        public string SinalValorBrutoAntecipaçãoAvista { get; set; }

        /// <summary>
        /// Valor bruto da antecipação de agenda à vista. O valor bruto da antecipação corresponde à soma dos valores líquidos originais dos ROs antecipados dessa agenda.
        /// </summary>
        public decimal ValorBrutoAntecipaçãoAvista { get; set; }

        /// <summary>
        /// Sinal do valor bruto da antecipação parcelado “+” identifi ca valor positivo. “-” identifi ca valor negativo.
        /// </summary>
        public string SinalValorBrutoAntecipaçãoParcelado { get; set; }

        /// <summary>
        /// Valor bruto da antecipação da agenda do parcelado. O valor da antecipação corresponde à soma dos valores líquidos originais dos ROs antecipados dessa agenda.
        /// </summary>
        public decimal ValorBrutoAntecipaçãoParcelado { get; set; }

        /// <summary>
        /// Sinal do valor bruto da antecipação Eléctron Pré-Datado “+” identifi ca valor positivo. “-” identifi ca valor negativo.
        /// </summary>
        public string SinalValorBrutoAntecipaçãoEléctronPréDatado { get; set; }

        /// <summary>
        /// Valor bruto da antecipação da agenda do Electron-Pré datado. O valor bruto da antecipação corresponde à soma dos valores líquidos originais dos ROs antecipados dessa agenda.
        /// </summary>
        public decimal ValorBrutoAntecipaçãoEléctronPréDatado { get; set; }

        /// <summary>
        /// Sinal do valor bruto da antecipação total “+” identifi ca valor positivo. “-” identifi ca valor negativo.
        /// </summary>
        public string SinalValorBrutoAntecipaçãoTotal { get; set; }

        /// <summary>
        /// Valor bruto da antecipação das agendas à vista, parcelado e Electron Pré-Datado. O valor bruto da antecipação corresponde à soma dos valores líquidos originais dos ROs antecipados. 
        /// </summary>
        public decimal ValorBrutoAntecipaçãoTotal { get; set; }

        /// <summary>
        /// Sinal do valor líquido da antecipação à vista “+” identifi ca valor positivo. “-” identifi ca valor negativo.
        /// </summary>
        public string SinalValorLíquidoAntecipaçãoVista { get; set; }

        /// <summary>
        /// Valor líquido da antecipação da agenda à vista
        /// </summary>
        public decimal ValorLíquidoAntecipaçãoAvista { get; set; }

        /// <summary>
        /// Sinal do valor líquido da antecipação parcelado “+” identifi ca valor positivo. “-” identifi ca valor negativo.
        /// </summary>
        public string SinalValorLíquidoAntecipaçãoParcelado { get; set; }

        /// <summary>
        /// Valor líquido da antecipação da agenda do parcelado.
        /// </summary>
        public decimal ValorLíquidoAntecipaçãoParcelado { get; set; }

        /// <summary>
        /// Sinal do valor líquido da antecipação Pré-Datado “+” identifi ca valor positivo. “-” identifi ca valor negativo.
        /// </summary>
        public string SinalValorLíquidoAntecipaçãoPréDatado { get; set; }

        /// <summary>
        /// Valor líquido da antecipação da agenda do Electron Pré-Datado.
        /// </summary>
        public decimal ValorLíquidoAntecipaçãoPréDatado { get; set; }

        /// <summary>
        /// Sinal do valor líquido da antecipação total “+” identifi ca valor positivo. “-” identifi ca valor negativo.
        /// </summary>
        public string SinalValorLíquidoAntecipaçãoTotal { get; set; }

        /// <summary>
        /// Valor líquido da antecipação das agendas à vista, parcelado e Electron Pré-Datado.
        /// </summary>
        public decimal ValorLíquidoAntecipaçãoTotal { get; set; }

        /// <summary>
        /// Taxa de desconto comercial da antecipação.
        /// </summary>
        public decimal TaxaDescontoAntecipação { get; set; }

        /// <summary>
        /// Banco onde são liquidados os valores.
        /// </summary>
        public string CódigoBancoDomicílio { get; set; }

        /// <summary>
        /// Agência onde são liquidados os valores.
        /// </summary>
        public string CódigoAgênciaDomicílio { get; set; }

        /// <summary>
        /// Conta-corrente onde são liquidados os valores.
        /// </summary>
        public string CódigoContaCorrenteDomicílio { get; set; }

        /// <summary>
        /// Sinal do valor líquido da antecipação “+” identifi ca valor positivo. “-” identifi ca valor negativo.
        /// </summary>
        public string SinalValorLíquidoAntecipação { get; set; }

        /// <summary>
        /// Valor líquido da antecipação referente aos valores
        /// </summary>
        public string ValorLíquidoAntecipação { get; set; }

        /// <summary>
        /// Reservado para Cielo
        /// </summary>
        public string UsoCielo { get; set; }
        #endregion

        public DetalheOpArv()
        {
            this.TipoRegistro = new TipoRegistroEdiCielo().DetalheArv;

            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 001, 001, 0, string.Empty, ' ', "Tipo de Registro","tipo_registro"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 002, 010, 0, string.Empty, ' ', "Estabelecimento de pagamento ou submissão","estabelecimento_pagamento_submissao"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 012, 009, 0, string.Empty, ' ', "Número da operação financeira","numero_operacao_financeira"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 021, 008, 0, string.Empty, ' ', "Data de crédito da operação","data_credito_operacao"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 029, 001, 0, string.Empty, ' ', "Sinal do valor bruto da antecipação à vista ","sinal_valor_bruto_antecipacao_vista"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 030, 013, 0, string.Empty, ' ', "Valor bruto da antecipação à vista","valor_bruto_antecipacao_vista"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 043, 001, 0, string.Empty, ' ', "Sinal do valor bruto da antecipação parcelado","sinal_valor_bruto_antecipacao_parcelado"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 044, 013, 0, string.Empty, ' ', "Valor bruto da antecipação parcelado   ","valor_bruto_antecipacao_parcelado"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 057, 001, 0, string.Empty, ' ', "Sinal do valor bruto da antecipação Eléctron Pré-Datado ","sinal_valor_bruto_antecipacao_electron_predatado"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 058, 013, 0, string.Empty, ' ', "Valor bruto da antecipação Eléctron Pré-Datado","valor_bruto_antecipacao_electron_predatado"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 071, 001, 0, string.Empty, ' ', "Sinal do valor bruto da antecipação total","sinal_valor_bruto_antecipacao_total"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 072, 013, 0, string.Empty, ' ', "Valor bruto da antecipação total","valor_bruto_antecipacao_total"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 085, 001, 0, string.Empty, ' ', "Sinal do valor líquido da antecipação à vista","sinal_valor_liquido_antecipacao_vista"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 086, 013, 0, string.Empty, ' ', "Valor líquido da antecipação à vista","valor_liquido_antecipacao_vista"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 099, 001, 0, string.Empty, ' ', "Sinal do valor líquido da antecipação parcelado","sinal_valor_liquido_antecipacao_parcelado"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 100, 013, 0, string.Empty, ' ', "Valor líquido da antecipação parcelado ","valor_liquido_antecipacao_predatado"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 113, 001, 0, string.Empty, ' ', "Sinal do valor líquido da antecipação Pré-Datado ","sinal_valor_liquido_antecipacao_predatado"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 114, 013, 0, string.Empty, ' ', "Valor líquido da antecipação Pré-Datado","valor_liquido_antecipacao_predatado"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 127, 001, 0, string.Empty, ' ', "Sinal do valor líquido da antecipação total ","sinal_valor_liquido_antecipacao_total"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 128, 013, 0, string.Empty, ' ', "Valor líquido da antecipação total ","valor_liquido_antecipacao_total"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 141, 005, 0, string.Empty, ' ', "Taxa de desconto da antecipação "."taxa_desconto_antecipacao"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 146, 004, 0, string.Empty, ' ', "Código do banco do domicílio ","codigo_banco_domicilio"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 150, 005, 0, string.Empty, ' ', "Código da agência do domicílio","codigo_agencia_domicilio"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 155, 014, 0, string.Empty, ' ', "Código da conta-corrente do domicílio","codigo_conta_corrente_domicilio"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 169, 001, 0, string.Empty, ' ', "Sinal do valor líquido da antecipação","sinal_valor_liquido_antecipacao"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 170, 013, 0, string.Empty, ' ', "Valor líquido da antecipação","valor_liquido_antecipacao"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 183, 068, 0, string.Empty, ' ', "Uso Cielo ","uso_cielo"));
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
            this.TipoRegistroArquivo = Convert.ToString(this._CamposEDI[0].ValorNatural);
            this.EstabelecimentoPagamentoSubmissão = Convert.ToString(this._CamposEDI[1].ValorNatural);
            this.NúmeroOperaçãoFinanceira = Convert.ToString(this._CamposEDI[2].ValorNatural);
            this.DataCréditoPperação = Convert.ToString(this._CamposEDI[3].ValorNatural);
            this.SinalValorBrutoAntecipaçãoAvista = Convert.ToString(this._CamposEDI[4].ValorNatural);
            this.ValorBrutoAntecipaçãoAvista = Convert.ToDecimal(this._CamposEDI[5].ValorNatural);
            this.SinalValorBrutoAntecipaçãoParcelado = Convert.ToString(this._CamposEDI[6].ValorNatural);
            this.ValorBrutoAntecipaçãoParcelado = Convert.ToDecimal(this._CamposEDI[7].ValorNatural);
            this.SinalValorBrutoAntecipaçãoEléctronPréDatado = Convert.ToString(this._CamposEDI[8].ValorNatural);
            this.ValorBrutoAntecipaçãoEléctronPréDatado = Convert.ToDecimal(this._CamposEDI[9].ValorNatural);
            this.SinalValorBrutoAntecipaçãoTotal = Convert.ToString(this._CamposEDI[10].ValorNatural);
            this.ValorBrutoAntecipaçãoTotal = Convert.ToDecimal(this._CamposEDI[11].ValorNatural);
            this.SinalValorBrutoAntecipaçãoAvista = Convert.ToString(this._CamposEDI[12].ValorNatural);
            this.ValorLíquidoAntecipaçãoAvista = Convert.ToDecimal(this._CamposEDI[13].ValorNatural);
            this.SinalValorBrutoAntecipaçãoParcelado = Convert.ToString(this._CamposEDI[14].ValorNatural);
            this.ValorLíquidoAntecipaçãoParcelado = Convert.ToDecimal(this._CamposEDI[15].ValorNatural);
            this.SinalValorLíquidoAntecipaçãoPréDatado = Convert.ToString(this._CamposEDI[16].ValorNatural);
            this.ValorLíquidoAntecipaçãoPréDatado = Convert.ToDecimal(this._CamposEDI[17].ValorNatural);
            this.SinalValorLíquidoAntecipaçãoTotal = Convert.ToString(this._CamposEDI[18].ValorNatural);
            this.ValorLíquidoAntecipaçãoTotal = Convert.ToDecimal(this._CamposEDI[19].ValorNatural);
            this.TaxaDescontoAntecipação = Convert.ToDecimal(this._CamposEDI[20].ValorNatural);
            this.CódigoBancoDomicílio = Convert.ToString(this._CamposEDI[21].ValorNatural);
            this.CódigoAgênciaDomicílio = Convert.ToString(this._CamposEDI[22].ValorNatural);
            this.CódigoContaCorrenteDomicílio = Convert.ToString(this._CamposEDI[23].ValorNatural);
            this.SinalValorLíquidoAntecipação = Convert.ToString(this._CamposEDI[24].ValorNatural);
            //this.UsoCielo = Convert.ToString(this._CamposEDI[25].ValorNatural);
            //
        }
    }
}
