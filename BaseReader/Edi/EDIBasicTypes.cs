using BaseReader.EDI;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using BaseReader.Edi.Enuns;

namespace BaseReader.Edi
{
    // Classes básicas para manipulação de registros para geração/interpretação de EDI
    /// <inheritdoc />
    /// <summary>
    /// Classe para ordenação pela propriedade Posição no Registro EDI
    /// </summary>
    internal class OrdenacaoPorPosEdi : IComparer<FieldRegisterEdi>
    {
        public int Compare(FieldRegisterEdi x, FieldRegisterEdi y)
        {
            if (x != null) return x.RegisterOrder.CompareTo(y.RegisterOrder);
            return 0;
        }
    }

    public class FieldRegisterEdi
    {
        #region Variáveis Privadas

        #endregion

        #region Propriedades
        public string NameField { get; set; }

        public string NameFile { get; set; }

        /// <summary>
        /// Descrição do campo no registro EDI (meramente descritivo)
        /// </summary>
        public string DescriptionField { get; set; }

        /// <summary>
        /// Tipo de dado de ORIGEM das informações do campo EDI.
        /// </summary>
        public TypeDataEdi FieldType { get; set; }

        /// <summary>
        /// Tamanho em caracteres do campo no arquivo EDI (DESTINO)
        /// </summary>
        public int FieldLength { get; set; }

        /// <summary>
        /// Quantidade de casas decimais do campo, caso ele seja do tipo numérico sem decimais. Caso
        /// não se aplique ao tipo de dado, o valor da propriedade será ignorado nas funções de formatação.
        /// </summary>
        public int QtyDecimals { get; set; }

        /// <summary>
        /// Valor de ORIGEM do campo, sem formatação, no tipo de dado adequado ao campo. O valor deve ser atribuido
        /// com o tipo de dado adequado ao seu proposto, por exemplo, Double para representar valor, DateTime para
        /// representar datas e/ou horas, etc.
        /// </summary>
        public object NaturalValue { get; set; }

        /// <summary>
        /// Valor formatado do campo, pronto para ser utilizado no arquivo EDI. A formatação será de acordo
        /// com a especificada na propriedade TipoCampo, com numéricos alinhados à direita e zeros à esquerda
        /// e campos alfanuméricos alinhados à esquerda e com brancos à direita.
        /// Também pode receber o valor vindo do arquivo EDI, para ser decodificado e o resultado da decodificação na propriedade
        /// ValorNatural
        /// </summary>
        public string FormatedValue { get; set; }

        /// <summary>
        /// Número de ordem do campo no registro EDI
        /// </summary>
        public int RegisterOrder { get; set; }

        /// <summary>
        /// Caractere separador dos elementos de campos com o tipo DATA. Colocar null caso esta propriedade
        /// não se aplique ao tipo de dado.
        /// </summary>
        public string DateSeparator { get; set; }

        /// <summary>
        /// Caractere separador dos elementos de campos com o tipo HORA. Colocar null caso esta propriedade
        /// não se aplique ao tipo de dado.
        /// </summary>
        public string TimeSeparator { get; set; }

        /// <summary>
        /// Posição do caracter inicial do campo no arquivo EDI
        /// </summary>
        public int InitialPosition { get; set; }

        /// <summary>
        /// Posição do caracter final.
        /// </summary>
        public int FinalPosition { get; set; }

        /// <summary>
        /// Caractere de Preenchimento do campo da posição inicial até a posição final
        /// </summary>
        public char Fill { get; set; } = ' ';

        #endregion

        #region Construtores
        /// <summary>
        /// Cria um objeto TCampoRegistroEDI
        /// </summary>
        public FieldRegisterEdi()
        {
        }

        /// <summary>
        /// Cria um objeto do tipo TCampoRegistroEDI inicializando as propriedades básicas.
        /// </summary>
        /// <param name="pTipoCampo">Tipo de dado de origem dos dados</param>
        /// <param name="pPosicaoInicial">Posição Inicial do Campo no Arquivo</param>
        /// <param name="pTamanho">Tamanho em caracteres do campo (destino)</param>
        /// <param name="pDecimais">Quantidade de decimais do campo (destino)</param>
        /// <param name="pValor">Valor do campo (Origem), no tipo de dado adequado ao propósito do campo</param>
        /// <param name="pPreenchimento">Caractere de Preenchimento do campo caso o valor não ocupe todo o tamanho</param>
        /// <param name="pSeparadorHora">Separador de hora padrão; null para sem separador</param>
        /// <param name="pSeparadorData">Separador de data padrão; null para sem separador</param>
        public FieldRegisterEdi(TypeDataEdi pTipoCampo, int pPosicaoInicial, int pTamanho, int pDecimais, object pValor, char pPreenchimento, string pSeparadorHora, string pSeparadorData, string pDescricao)
        {
            this.FieldType = pTipoCampo;
            this.FieldLength = pTamanho;
            this.QtyDecimals = pDecimais;
            this.NaturalValue = pValor;
            this.TimeSeparator = pSeparadorHora;
            this.DateSeparator = pSeparadorData;
            this.RegisterOrder = 0;
            this.DescriptionField = pDescricao;
            this.InitialPosition = pPosicaoInicial - 1; //Compensa a indexação com base em zero
            this.FinalPosition = pPosicaoInicial + this.FieldLength;
            this.Fill = pPreenchimento;
        }

        /// <summary>
        /// Cria um objeto do tipo TCampoRegistroEDI inicializando as propriedades básicas.
        /// </summary>
        /// <param name="pTipoCampo">Tipo de dado de origem dos dados</param>
        /// <param name="pDescricao"></param>
        /// <param name="pPosicaoInicial">Posição Inicial do Campo no Arquivo</param>
        /// <param name="pTamanho">Tamanho em caracteres do campo (destino)</param>
        /// <param name="pDecimais">Quantidade de decimais do campo (destino)</param>
        /// <param name="pValor">Valor do campo (Origem), no tipo de dado adequado ao propósito do campo</param>
        /// <param name="pPreenchimento">Caractere de Preenchimento do campo caso o valor não ocupe todo o tamanho</param>
        public FieldRegisterEdi(TypeDataEdi pTipoCampo, int pPosicaoInicial, int pTamanho, int pDecimais, object pValor, char pPreenchimento, string pDescricao, string pNome = null)
        {
            this.FieldType = pTipoCampo;
            this.FieldLength = pTamanho;
            this.QtyDecimals = pDecimais;
            this.NaturalValue = pValor;
            this.TimeSeparator = null;
            this.DateSeparator = null;
            this.RegisterOrder = 0;
            this.DescriptionField = pDescricao;
            this.InitialPosition = pPosicaoInicial - 1; //Compensa a indexação com base em zero
            this.FinalPosition = pPosicaoInicial + this.FieldLength;
            this.Fill = pPreenchimento;





            if (pNome == "data_prevista_pagamento")
            {

            }

            if (pNome != null)
            {
                this.NameField = pNome;
            }
        }

        public FieldRegisterEdi(TypeDataEdi pTipoCampo, int pPosicao, int pTamanho, object pValor, char pPreenchimento, string pDescricao, string pNome = null)
        {
            this.FieldType = pTipoCampo;
            this.FieldLength = pTamanho;
            //this._QtdDecimais = pDecimais;
            //this._TipoDelimitacao = pTipoDelimitacao;
            this.NaturalValue = pValor;
            this.TimeSeparator = null;
            this.DateSeparator = null;
            this.RegisterOrder = 0;
            this.DescriptionField = pDescricao;
            this.InitialPosition = pPosicao - 1; //Compensa a indexação com base em zero
            //this._PosicaoFinal = pPosicaoInicial + this._TamanhoCampo;
            this.Fill = pPreenchimento;

            if (pNome != null)
            {
                this.NameField = pNome;
            }
        }
        #endregion

        #region Métodos Públicos

        public void CodificarNaturalParaDelimitado()
        {
            var este = this;
        }


        /// <summary>
        /// Aplica formatação ao valor do campo em ValorNatural, colocando o resultado na propriedade ValorFormatado
        /// </summary>
        public void CodificarNaturalParaEdi()
        {
            switch (this.FieldType)
            {
                case TypeDataEdi.EdiAlphaAliEsquerda_____:
                    {
                        if (this.NaturalValue != null)
                        {
                            this.FormatedValue = this.NaturalValue.ToString().Trim().Length >= this.FieldLength ? this.NaturalValue.ToString().Trim().Substring(0, this.FieldLength) : this.NaturalValue.ToString().Trim().PadRight(this.FieldLength, this.Fill);
                        }
                        else
                            this.FormatedValue = string.Empty.PadRight(this.FieldLength, this.Fill); //' '
                        break;
                    }
                case TypeDataEdi.ediAlphaAliDireita______:
                    {
                        if (this.NaturalValue != null)
                        {
                            this.FormatedValue = this.NaturalValue.ToString().Trim().Length >= this.FieldLength ? this.NaturalValue.ToString().Trim().Substring(0, this.FieldLength) : this.NaturalValue.ToString().Trim().PadLeft(this.FieldLength, this.Fill);
                        }
                        else
                            this.FormatedValue = string.Empty.PadLeft(this.FieldLength, this.Fill); //' '
                        break;
                    }
                case TypeDataEdi.ediInteiro______________:
                    {
                        this.FormatedValue = this.NaturalValue.ToString().Trim().PadLeft(this.FieldLength, this.Fill); //'0'
                        break;
                    }
                case TypeDataEdi.ediNumericoSemSeparador_:
                    {
                        if (this.NaturalValue == null)
                        {
                            var aux = "";
                            this.FormatedValue = aux.Trim().PadLeft(this.FieldLength, ' ');//Se o Número for NULL, preenche com espaços em branco
                        }
                        else
                        {
                            var Formatacao = "{0:f" + this.QtyDecimals.ToString() + "}";
                            this.FormatedValue = String.Format(Formatacao, this.NaturalValue).Replace(",", "").Replace(".", "").Trim().PadLeft(this.FieldLength, this.Fill); //'0'
                        }
                        break;
                    }
                case TypeDataEdi.ediNumericoComPonto_____:
                    {
                        var Formatacao = "{0:f" + this.QtyDecimals.ToString() + "}";
                        this.FormatedValue = String.Format(Formatacao, this.NaturalValue).Replace(",", ".").Trim().PadLeft(this.FieldLength, this.Fill); //'0'
                        break;
                    }
                case TypeDataEdi.ediNumericoComVirgula___:
                    {
                        var Formatacao = "{0:f" + this.QtyDecimals.ToString() + "}";
                        this.FormatedValue = String.Format(Formatacao, this.NaturalValue).Replace(".", ",").Trim().PadLeft(this.FieldLength, this.Fill); //'0'
                        break;
                    }
                case TypeDataEdi.ediDataAAAAMMDD_________:
                    {
                        if ((DateTime)this.NaturalValue != DateTime.MinValue)
                        {
                            var sep = (this.DateSeparator == null ? "" : this.DateSeparator.ToString());
                            var Formatacao = "{0:yyyy" + sep + "MM" + sep + "dd}";
                            this.FormatedValue = String.Format(Formatacao, this.NaturalValue);
                        }
                        else
                        {
                            this.NaturalValue = "";
                            goto case TypeDataEdi.EdiAlphaAliEsquerda_____;
                        }
                        break;
                    }
                case TypeDataEdi.ediDataAAMMDD___________:
                    {
                        if (!string.IsNullOrEmpty(this.NaturalValue.ToString()))
                        {
                            var sep = (this.DateSeparator == null ? "" : this.DateSeparator.ToString());
                            var Formatacao = "{0:yy" + sep + "MM" + sep + "dd}";
                            //var vf = String.Format(Formatacao, this._ValorNatural);
                            var datef = new DateTime();

                            if (DateTime.TryParseExact(this.NaturalValue.ToString(), "ddMMyyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out datef))
                            {
                                this.FormatedValue = String.Format(Formatacao, datef); ;
                            }
                        }
                        else
                        {
                            this.NaturalValue = "";
                            goto case TypeDataEdi.EdiAlphaAliEsquerda_____;
                        }
                        break;
                    }
                case TypeDataEdi.ediDataDDMM_____________:
                    {
                        if ((DateTime)this.NaturalValue != DateTime.MinValue)
                        {
                            var sep = (this.DateSeparator == null ? "" : this.DateSeparator.ToString());
                            var formatacao = "{0:dd" + sep + "MM}";
                            this.FormatedValue = String.Format(formatacao, this.NaturalValue);
                        }
                        else
                        {
                            this.NaturalValue = "";
                            goto case TypeDataEdi.EdiAlphaAliEsquerda_____;
                        }
                        break;
                    }
                case TypeDataEdi.ediDataDDMMAAAA_________:
                    {
                        if ((DateTime)this.NaturalValue != DateTime.MinValue)
                        {
                            var sep = (this.DateSeparator == null ? "" : this.DateSeparator.ToString());
                            var formatacao = "{0:dd" + sep + "MM" + sep + "yyyy}";
                            this.FormatedValue = String.Format(formatacao, this.NaturalValue);
                        }
                        else
                        {
                            this.NaturalValue = "";
                            goto case TypeDataEdi.EdiAlphaAliEsquerda_____;
                        }
                        break;
                    }
                case TypeDataEdi.ediDataDDMMAA___________:
                    {
                        if ((DateTime)this.NaturalValue != DateTime.MinValue)
                        {
                            var sep = (this.DateSeparator == null ? "" : this.DateSeparator.ToString());
                            var formatacao = "{0:dd" + sep + "MM" + sep + "yy}";
                            this.FormatedValue = String.Format(formatacao, this.NaturalValue);
                        }
                        else
                        {
                            this.NaturalValue = "";
                            goto case TypeDataEdi.EdiAlphaAliEsquerda_____;
                        }
                        break;
                    }
                case TypeDataEdi.ediDataMMAAAA___________:
                    {
                        if ((DateTime)this.NaturalValue != DateTime.MinValue)
                        {
                            var sep = (this.DateSeparator == null ? "" : this.DateSeparator.ToString());
                            var formatacao = "{0:MM" + sep + "yyyy}";
                            this.FormatedValue = String.Format(formatacao, this.NaturalValue);
                        }
                        else
                        {
                            this.NaturalValue = "";
                            goto case TypeDataEdi.EdiAlphaAliEsquerda_____;
                        }
                        break;
                    }
                case TypeDataEdi.ediDataMMDD_____________:
                    {
                        if ((DateTime)this.NaturalValue != DateTime.MinValue)
                        {
                            var sep = DateSeparator ?? "";
                            var formatacao = "{0:MM" + sep + "dd}";
                            this.FormatedValue = string.Format(formatacao, this.NaturalValue);
                        }
                        else
                        {
                            this.NaturalValue = "";
                            goto case TypeDataEdi.EdiAlphaAliEsquerda_____;
                        }
                        break;
                    }
                case TypeDataEdi.ediHoraHHMM_____________:
                    {
                        var sep = TimeSeparator ?? "";
                        var formatacao = "{0:HH" + sep + "mm}";
                        this.FormatedValue = String.Format(formatacao, this.NaturalValue);
                        break;
                    }
                case TypeDataEdi.ediHoraHHMMSS___________:
                    {
                        var sep = TimeSeparator ?? "";
                        var formatacao = "{0:HH" + sep + "mm" + sep + "ss}";
                        this.FormatedValue = String.Format(formatacao, this.NaturalValue);
                        break;
                    }
                case TypeDataEdi.ediDataDDMMAAAAWithZeros:
                    {
                        var sep = DateSeparator ?? "";
                        if ((this.NaturalValue != null) || (!this.NaturalValue.ToString().Trim().Equals("")))
                        {
                            var formatacao = "{0:dd" + sep + "MM" + sep + "yyyy}";
                            this.FormatedValue = String.Format(formatacao, this.NaturalValue);
                        }
                        else
                        {
                            this.FormatedValue = "00" + sep + "00" + sep + "0000";
                        }
                        break;
                    }
                case TypeDataEdi.ediDataAAAAMMDDWithZeros:
                    {
                        var sep = (this.DateSeparator == null ? "" : this.DateSeparator.ToString());
                        if (this.NaturalValue != null)
                        {
                            var formatacao = "{0:yyyy" + sep + "MM" + sep + "dd}";
                            this.FormatedValue = String.Format(formatacao, this.NaturalValue);
                        }
                        else
                        {
                            this.FormatedValue = "00" + sep + "00" + sep + "0000";
                        }
                        break;
                    }
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        /// <summary>
        /// Transforma o valor vindo do campo do registro EDI da propriedade ValorFormatado para o valor natural (com o tipo
        /// de dado adequado) na propriedade ValorNatural
        /// </summary>
        public void DecodificarEdiParaNatural()
        {
            if (this.FormatedValue.Trim().Equals(""))
            {
                this.NaturalValue = null;
            }
            else
            {
                switch (this.FieldType)
                {
                    case TypeDataEdi.EdiAlphaAliEsquerda_____:
                        {
                            this.NaturalValue = this.FormatedValue.ToString().Trim();
                            break;
                        }
                    case TypeDataEdi.ediAlphaAliDireita______:
                        {
                            this.NaturalValue = this.FormatedValue.ToString().Trim();
                            break;
                        }
                    case TypeDataEdi.ediInteiro______________:
                        {
                            this.NaturalValue = long.Parse(this.FormatedValue.ToString().Trim());
                            break;
                        }
                    case TypeDataEdi.ediNumericoSemSeparador_:
                        {
                            var s = this.FormatedValue.Substring(0, this.FormatedValue.Length - this.QtyDecimals) + "," + this.FormatedValue.Substring(this.FormatedValue.Length - this.QtyDecimals, this.QtyDecimals);
                            this.NaturalValue = Double.Parse(s.Trim());
                            break;
                        }
                    case TypeDataEdi.ediNumericoComPonto_____:
                        {
                            this.NaturalValue = Double.Parse(this.FormatedValue.ToString().Replace(".", ",").Trim());
                            break;
                        }
                    case TypeDataEdi.ediNumericoComVirgula___:
                        {
                            this.NaturalValue = Double.Parse(this.FormatedValue.ToString().Trim().Replace(".", ","));
                            break;
                        }
                    case TypeDataEdi.ediDataAAAAMMDD_________:
                        {
                            if (!this.FormatedValue.Trim().Equals(""))
                            {
                                var cAno = "";
                                var cMes = "";
                                var cDia = "";
                                if (this.DateSeparator != null)
                                {
                                    var split = this.FormatedValue.Split(this.DateSeparator.ToCharArray());
                                    cAno = split[0];
                                    cMes = split[1];
                                    cDia = split[2];
                                }
                                else
                                {
                                    cAno = this.FormatedValue.Substring(0, 4);
                                    cMes = this.FormatedValue.Substring(4, 2);
                                    cDia = this.FormatedValue.Substring(6, 2);
                                }
                                if ((cDia.Equals("00") && cMes.Equals("00") && cAno.Equals("0000")))
                                {
                                    this.NaturalValue = null;
                                }
                                else
                                {
                                    this.NaturalValue = new DateTime(Convert.ToInt32(cAno), Convert.ToInt32(cMes), Convert.ToInt32(cDia)); //Convert.ToDateTime(cDia + "/" + cMes + "/" + cAno);
                                }
                            }
                            else
                            {
                                this.NaturalValue = null;
                            }
                            break;
                        }
                    case TypeDataEdi.ediDataDDMM_____________:
                        {
                            if (!this.FormatedValue.Trim().Equals(""))
                            {
                                var cAno = "1900";
                                var cMes = "";
                                var cDia = "";
                                if (this.DateSeparator != null)
                                {
                                    var split = this.FormatedValue.Split(this.DateSeparator.ToCharArray());
                                    cMes = split[1];
                                    cDia = split[0];
                                }
                                else
                                {
                                    cMes = this.FormatedValue.Substring(2, 2);
                                    cDia = this.FormatedValue.Substring(0, 2);
                                }
                                this.NaturalValue = DateTime.Parse(cDia + "/" + cMes + "/" + cAno);
                            }
                            else
                            {
                                this.NaturalValue = null;
                            }
                            break;
                        }
                    case TypeDataEdi.ediDataDDMMAAAA_________:
                        {
                            var cDia = "";
                            var cMes = "";
                            var cAno = "";
                            if (this.DateSeparator != null)
                            {
                                var split = this.FormatedValue.Split(this.DateSeparator.ToCharArray());
                                cAno = split[2];
                                cMes = split[1];
                                cDia = split[0];
                            }
                            else
                            {
                                cDia = this.FormatedValue.Substring(0, 2);
                                cMes = this.FormatedValue.Substring(2, 2);
                                cAno = this.FormatedValue.Substring(4, 4);
                            }
                            if ((cDia.Equals("00") && cMes.Equals("00") && cAno.Equals("0000")) || this.FormatedValue.Trim().Equals(""))
                            {
                                this.NaturalValue = DateTime.Parse("01/01/1900"); //data start
                            }
                            else
                            {
                                this.NaturalValue = DateTime.Parse(cDia + "/" + cMes + "/" + cAno);
                            }
                            break;
                        }
                    case TypeDataEdi.ediDataDDMMAA___________:
                        {
                            var cDia = "";
                            var cMes = "";
                            var cAno = "";
                            if (this.DateSeparator != null)
                            {
                                var split = this.FormatedValue.Split(this.DateSeparator.ToCharArray());
                                cAno = split[2];
                                cMes = split[1];
                                cDia = split[0];
                            }
                            else
                            {
                                cDia = this.FormatedValue.Substring(0, 2);
                                cMes = this.FormatedValue.Substring(2, 2);
                                cAno = this.FormatedValue.Substring(4, 2);
                            }
                            this.NaturalValue = DateTime.Parse(cDia + "/" + cMes + "/" + cAno);
                            break;
                        }
                    case TypeDataEdi.ediDataMMAAAA___________:
                        {
                            var cDia = "01";
                            var cMes = "";
                            var cAno = "";
                            if (this.DateSeparator != null)
                            {
                                var split = this.FormatedValue.Split(this.DateSeparator.ToCharArray());
                                cAno = split[1];
                                cMes = split[0];
                            }
                            else
                            {
                                cMes = this.FormatedValue.Substring(0, 2);
                                cAno = this.FormatedValue.Substring(2, 4);
                            }
                            this.NaturalValue = DateTime.Parse(cDia + "/" + cMes + "/" + cAno);
                            break;
                        }
                    case TypeDataEdi.ediDataMMDD_____________:
                        {
                            var cDia = "";
                            var cMes = "";
                            var cAno = "1900";
                            if (this.DateSeparator != null)
                            {
                                var split = this.FormatedValue.Split(this.DateSeparator.ToCharArray());
                                cMes = split[0];
                                cDia = split[1];
                            }
                            else
                            {
                                cDia = this.FormatedValue.Substring(2, 2);
                                cMes = this.FormatedValue.Substring(0, 2);
                            }
                            this.NaturalValue = DateTime.Parse(cDia + "/" + cMes + "/" + cAno);
                            break;
                        }
                    case TypeDataEdi.ediHoraHHMM_____________:
                        {
                            var cHora = "";
                            var cMinuto = "";
                            if (this.TimeSeparator != null)
                            {
                                var split = this.FormatedValue.Split(this.TimeSeparator.ToCharArray());
                                cHora = split[0];
                                cMinuto = split[1];
                            }
                            else
                            {
                                cHora = this.FormatedValue.Substring(0, 2);
                                cMinuto = this.FormatedValue.Substring(2, 2);
                            }
                            this.NaturalValue = DateTime.Parse(cHora + ":" + cMinuto + ":00");
                            break;
                        }
                    case TypeDataEdi.ediHoraHHMMSS___________:
                        {
                            var cHora = "";
                            var cMinuto = "";
                            var cSegundo = "";
                            if (this.TimeSeparator != null)
                            {
                                var split = this.FormatedValue.Split(this.TimeSeparator.ToCharArray());
                                cHora = split[0];
                                cMinuto = split[1];
                                cSegundo = split[2];
                            }
                            else
                            {
                                cHora = this.FormatedValue.Substring(0, 2);
                                cMinuto = this.FormatedValue.Substring(2, 2);
                                cSegundo = this.FormatedValue.Substring(4, 2);
                            }
                            this.NaturalValue = TimeSpan.Parse(cHora + ":" + cMinuto + ":" + cSegundo);
                            break;
                        }
                    case TypeDataEdi.ediDataDDMMAAAAWithZeros:
                        {
                            goto case TypeDataEdi.ediDataDDMMAAAA_________;
                        }
                    case TypeDataEdi.ediDataAAAAMMDDWithZeros:
                        {
                            goto case TypeDataEdi.ediDataAAAAMMDD_________;
                        }
                    case TypeDataEdi.ediDataAAMMDD___________:
                        {
                            var day = "";
                            var month = "";
                            var year = "";
                            if (NameField == "data_apresentacao")
                            {

                            }
                            if (!string.IsNullOrEmpty(this.FormatedValue))
                            {


                                year = this.FormatedValue.Substring(0, 2);
                                month = this.FormatedValue.Substring(2, 2);
                                day = this.FormatedValue.Substring(4, 2);


                            }

                            if (day == "00" || month == "00" || year == "00")
                                this.NaturalValue = "";
                            else
                                this.NaturalValue = DateTime.Parse(day + "/" + month + "/" + year);
                            break;
                        }
                }
            }
        }

        #endregion

        #region Métodos Privados e Protegidos

        #endregion
    }




    /// <summary>
    /// Classe representativa de um registro (linha) de um arquivo EDI
    /// </summary>
    public abstract class RecordEdi : IRecordEdi
    {
        protected DelimitationType TypeDelimitation;
        protected int MaximumSize = 0;
        protected char FillCharacter = ' ';
        private string[] _array;

        #region custon attribute
        private LineTypeAttribute LineTypeAttribute
        {
            get
            {
                var lineType = this.GetType().GetCustomAttributes(true).FirstOrDefault() as LineTypeAttribute;

                return lineType;
            }

        }
        #endregion

        #region Propriedades
        public JObject Propertities { get; set; }

        /// <summary>
        /// Tipo de Registro da linha do arquivo EDI
        /// </summary>
        public TypeRecordEdi TypeRecord => this.LineTypeAttribute.TypeRecordEdi;

        /// <summary>
        /// Seta a linha do registro para a decodificação nos campos;
        /// Obtém a linha decodificada a partir dos campos.
        /// </summary>
        public string RecordLine { get; set; }

        public string NameFile { get; set; }

        /// <summary>
        /// Coleção dos campos do registro EDI
        /// </summary>
        public List<FieldRegisterEdi> Fields { get; set; } = new List<FieldRegisterEdi>();

        #endregion

        #region Métodos Privados e Protegidos

        protected RecordEdi()
        {

        }
        #endregion

        #region Métodos Públicos
        /// <summary>
        /// Codifica uma linha a partir dos campos; o resultado irá na propriedade LinhaRegistro
        /// </summary>
        public virtual void CodeLine()
        {
            this.RecordLine = "";

            foreach (var campos in this.Fields)
            {
                campos.CodificarNaturalParaEdi();
                this.RecordLine += campos.FormatedValue;
            }
        }

        public virtual void CodeLineDelimited()
        {
            this.RecordLine = "";
            foreach (var campos in this.Fields)
            {
                campos.CodificarNaturalParaDelimitado();

                this.RecordLine += campos.FormatedValue;
            }
        }

        /// <summary>
        /// Decodifica uma linha a partir da propriedade LinhaRegistro nos campos do registro
        /// </summary>
        public virtual void DecodificarLinha(string registerLine)
        {
            try
            {


                RecordLine = registerLine;

                switch (this.LineTypeAttribute.DelimitationType)
                {
                    case DelimitationType.Semicolon:
                        _array = RecordLine.Split(';');
                        break;
                    case DelimitationType.Comma:
                        _array = RecordLine.Split(',');
                        break;
                    case DelimitationType.TextEdi:
                        _array = Fields.Select(s => s.NaturalValue).Cast<string>().ToArray();
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }

                if (this.LineTypeAttribute.DelimitationType == DelimitationType.TextEdi)
                {
                    foreach (var campos in this.Fields)
                    {
                        if (this.MaximumSize > 0)
                        {
                            this.RecordLine =
                                this.RecordLine.PadRight(this.MaximumSize, this.FillCharacter);
                        }

                        campos.FormatedValue = this.RecordLine.Substring(campos.InitialPosition, campos.FieldLength);
                        campos.DecodificarEdiParaNatural();
                    }

                    _array = this.Fields.Select(s => s.NameField).ToArray();
                }
                else
                {
                    foreach (var campo in this.Fields)
                    {
                        if (this.MaximumSize > 0)
                        {
                            this.RecordLine = this.RecordLine.PadRight(this.MaximumSize, this.FillCharacter);
                        }

                        var field = this._array[campo.InitialPosition];

                        campo.FormatedValue = field;
                        campo.DecodificarEdiParaNatural();
                    }
                }

                var list = new Dictionary<string, object>();

                foreach (var item in this.Fields)
                {
                    if (item.NameField != null)
                    {
                        if (!list.ContainsKey(item.NameField))
                        {
                            list.Add(item.NameField, item.NaturalValue);
                        }

                    }
                    else
                    {
                        var campo = item.DescriptionField.Replace(" ", "");

                        if (!list.ContainsKey(campo))
                        {
                            list.Add(campo, item.NaturalValue);
                        }
                    }
                }

                var o = JObject.FromObject(list);

                var lineType = (LineTypeAttribute)this.GetType().GetCustomAttributes(true).FirstOrDefault();

                if (lineType != null && lineType.Model != null)
                {
                    var customModel = o.ToObject(lineType.Model);

                    var propertyInfo = this.GetType().GetProperty("Model");

                    if (propertyInfo != null)
                    {
                        propertyInfo.SetValue(this, Convert.ChangeType(customModel, lineType.Model), null);
                    }
                }

                Propertities = o;
            }
            catch (Exception e)
            {
               
            }
        }

        #endregion
    }
}
