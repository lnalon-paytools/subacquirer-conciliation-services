using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using Newtonsoft.Json.Linq;
using RedeReader.Models.Financeiro;
using System;
using System.Collections.Generic;

namespace RedeReader.Lines.Financeiro
{
    [LineType("040", "Registro Serasa", DelimitationType.TextEdi, TypeRecordEdi.TreHeader, typeof(SerasaModel))]
    public class Serasa040 : RecordEdi
    {
        public SerasaModel Model { get; set; }

        public Serasa040()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 003, 0, string.Empty, ' ', "Tipo de Registro", "tipo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 004, 009, 0, string.Empty, ' ', "Número do PV", "numero_pv"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 013, 005, 0, string.Empty, ' ', "Quantidade de consultas realizadas no período", "quantidade_consultas_realizadas_periodo"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 018, 015, 0, string.Empty, ' ', "Valor total das consultas no período", "valor_total_consultas_periodo"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 033, 008, 0, string.Empty, ' ', "Início do período da consulta (DDMMAAAA)", "inicio_periodo_consulta_ddmmaaaa"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 041, 008, 0, string.Empty, ' ', "Fim do período da consulta (DDMMAAAA)", "fim_periodo_consulta_ddmmaaaa"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 049, 015, 0, string.Empty, ' ', "Valor por consulta deste período", "valor_consulta_deste_periodo"));
                        
            #endregion
        }
    }
}
