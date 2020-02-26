using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using Newtonsoft.Json.Linq;
using RedeReader.Models.Financeiro;
using System;
using System.Collections.Generic;

namespace RedeReader.Lines.Financeiro
{
    [LineType("052", "Registro Trailer do Arquivo", DelimitationType.TextEdi, TypeRecordEdi.TreHeader, typeof(TrailerModel))]
    public class Trailer052Rede : RecordEdi
    {
        public TrailerModel Model { get; set; }

        public Trailer052Rede()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 003, 0, string.Empty, ' ', "Tipo de Registro", "tipo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 004, 004, 0, string.Empty, ' ', "Quantidade de matrizes no arquivo", "quantidade_matrizes_arquivo"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 008, 006, 0, string.Empty, ' ', "Quantidade de registros no arquivo", "quantidade_registros_arquivo"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 014, 009, 0, string.Empty, ' ', "Número PV grupo", "numero_pv_grupo"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 023, 004, 0, string.Empty, ' ', "Quantidade total de resumos grupo", "quantidade_total_resumos_grupo"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 027, 015, 0, string.Empty, ' ', "Valor total dos créditos normais", "valor_total_creditos_normais"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 042, 006, 0, string.Empty, ' ', "Quantidade de créditos antecipados", "quantidade_creditos_antecipados"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 048, 015, 0, string.Empty, ' ', "Valor total antecipado", "valor_total_antecipado"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 063, 004, 0, string.Empty, ' ', "Quantidade de ajustes a crédito", "quantidade_ajustes_credito"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 067, 015, 0, string.Empty, ' ', "Valor total de ajustes a crédito", "valor_total_ajustes_credito"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 082, 004, 0, string.Empty, ' ', "Quantidade de ajustes a débito", "quantidade_ajustes_debito"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 086, 015, 0, string.Empty, ' ', "Valor total de ajustes a débito", "valor_total_ajustes_debito"));

            #endregion
        }
    }
}
