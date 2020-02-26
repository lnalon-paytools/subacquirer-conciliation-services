using System;
using ConsoleAppTesteCielo.EDI;

namespace ConsoleAppTesteCielo.AcquirersLayouts.Cielo.Detalhes
{
    /// <summary>
    /// Tabela L - Tipo 7 - Detalhe de informações de débitos de ROs da data antecipada
    /// OBS:Apresenta os Débitos compençados nas datas Antecipadas
    /// </summary>
    public class DetalheInformacoesDebitosROsAntecipada : TRegistroEDI
    {
        #region Atributos e Propriedades
        /// <summary>
        /// Constante “7” - Identifi ca o tipo de registro que apresenta as informações de um RO que foi antecipado
        /// </summary>
        public int TipoRegistroArquivo { get; set; }

        /// <summary>
        /// Número do estabelecimento e/ou fi lial onde a venda foi realizada.
        /// </summary>
        public int EstabelecimentoSubmissor { get; set; }

        /// <summary>
        /// Número único do RO original da venda.
        /// </summary>
        public string NúmeroÚnicoRoOriginalVenda { get; set; }

        /// <summary>
        /// Número do RO da venda original.
        /// </summary>
        public int NúmeroRoAntecipado { get; set; }

        /// <summary>
        /// AAAAMMDD - Data de Pagamento do RO Antecipado.
        /// </summary>
        public string DataPagamentoRoAntecipado { get; set; }

        /// <summary>
        /// Sinal do valor do ajuste a débito “+” identifi ca valor positivo. “-” identifi ca valor negativo.
        /// </summary>
        public string SinalValorRoAntecipado { get; set; }

        /// <summary>
        /// Valor do RO antecipado.
        /// </summary>
        public string ValorRoAntecipado { get; set; }

        /// <summary>
        /// Número único do RO da venda que originou o ajuste.
        /// </summary>
        public string NÚnicoRoVendaOriginouAjuste { get; set; }

        /// <summary>
        /// Número do RO que apresenta os valores retidos para a operação de antecipação
        /// </summary>
        public string NroAjusteDébito { get; set; }

        /// <summary>
        /// Data de pagamento do ajuste AAAAMMDD.
        /// </summary>
        public string DataPagamentoAjuste { get; set; }

        /// <summary>
        /// Sinal do valor do ajuste a débito “+” identifi ca valor positivo. “-” identifi ca valor negativo
        /// </summary>
        public string SinalValorAjusteDébito { get; set; }

        /// <summary>
        /// Valor total do débito.
        /// </summary>
        public decimal ValorAjusteDébito { get; set; }

        /// <summary>
        /// Sinal do valor compensado “+” identifi ca valor positivo. “-” identifi ca valor negativo.
        /// </summary>
        public string SinalValorCompensado { get; set; }

        /// <summary>
        /// Valor compensado do RO antecipado
        /// </summary>
        public decimal ValorCompensado { get; set; }

        /// <summary>
        /// Sinal do saldo do RO antecipado “+” identifi ca valor positivo. “-” identifi ca valor negativo.
        /// </summary>
        public string SinalSaldoRoAntecipado { get; set; }

        /// <summary>
        /// Valor do saldo do RO antecipado Resultado do total de débito - valor compensado.
        /// </summary>
        public decimal ValorSaldoRoAntecipado { get; set; }

        /// <summary>
        /// Reservado para Cielo.
        /// </summary>
        public string UsoCielo { get; set; }
        #endregion

        public DetalheInformacoesDebitosROsAntecipada()
        {
            this.TipoRegistro = new TipoRegistroEdiCielo().DetalheDebitosdeROsAntecipados;

            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 001, 001, 0, string.Empty, ' ', "Tipo de Registro","tipo_registro"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 002, 010, 0, string.Empty, ' ', "Estabelecimento Submissor","estabelecimento_submissor"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 012, 022, 0, string.Empty, ' ', "Número Único do RO original da venda ","numero_unico_ro"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 034, 007, 0, string.Empty, ' ', "Número do RO antecipado ","numero_ro_antecipado"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 041, 008, 0, string.Empty, ' ', "Data de pagamento do RO antecipado","data_pagamento_ro_antecipado"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 049, 001, 0, string.Empty, ' ', "Sinal do valor do RO antecipado ","sinal_valor_ro_antecipado"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 050, 013, 0, string.Empty, ' ', "Valor do RO antecipado ","valor_ro_antecipado"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 063, 022, 0, string.Empty, ' ', "Nº Único do RO da venda que originou o ajuste ","numero_unico_ro_venda_originou_ajuste"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 085, 007, 0, string.Empty, ' ', "Nº do RO de ajuste a débito","numero_ro_ajuste_debito"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 092, 008, 0, string.Empty, ' ', "Data de pagamento do ajuste","data_pagamento_ajuste"));//Tabela VIII (anexo)
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 100, 001, 0, string.Empty, ' ', "Sinal do valor do ajuste a débito","sinal_valor_ajuste_debito"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 101, 113, 0, string.Empty, ' ', "Valor do ajuste a débito ","valor_ajuste_debito"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 114, 001, 0, string.Empty, ' ', "Sinal do valor compensado","sinal_valor_compensado"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 115, 013, 0, string.Empty, ' ', "Valor compensado ","valor_compensado"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 128, 001, 0, string.Empty, ' ', "Sinal do saldo do RO antecipado ","sinal_saldo_ro_antecipado"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 129, 013, 0, string.Empty, ' ', "Valor do saldo do RO antecipado ","valor_saldo_ro_antecipado"));
            this._CamposEDI.Add(new TCampoRegistroEDI(TTiposDadoEDI.ediAlphaAliDireita______, 142, 008, 0, string.Empty, ' ', "Uso Cielo ","uso_cielo"));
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
            this.NúmeroÚnicoRoOriginalVenda = Convert.ToString(this._CamposEDI[2].ValorNatural);
            this.NúmeroRoAntecipado = Convert.ToInt32(this._CamposEDI[3].ValorNatural);
            this.DataPagamentoRoAntecipado = Convert.ToString(this._CamposEDI[4].ValorNatural);
            this.SinalValorRoAntecipado = Convert.ToString(this._CamposEDI[5].ValorNatural);
            this.ValorRoAntecipado = Convert.ToString(this._CamposEDI[6].ValorNatural);
            this.NÚnicoRoVendaOriginouAjuste = Convert.ToString(this._CamposEDI[7].ValorNatural);
            this.NroAjusteDébito = Convert.ToString(this._CamposEDI[8].ValorNatural);
            this.DataPagamentoAjuste = Convert.ToString(this._CamposEDI[9].ValorNatural);
            //this.ValorAjusteDébito = Convert.ToDecimal(this._CamposEDI[10].ValorNatural);
            this.SinalValorCompensado = Convert.ToString(this._CamposEDI[11].ValorNatural);
            //this.ValorCompensado = Convert.ToDecimal(this._CamposEDI[12].ValorNatural);
            this.SinalSaldoRoAntecipado = Convert.ToString(this._CamposEDI[13].ValorNatural);
            //this.ValorSaldoRoAntecipado = Convert.ToDecimal(this._CamposEDI[14].ValorNatural);
            //this.UsoCielo = Convert.ToString(this._CamposEDI[15].ValorNatural);
            //
        }
    }
}
