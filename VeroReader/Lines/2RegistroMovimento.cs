using BaseReader.Edi;
using BaseReader.Edi.Enuns;
using BaseReader.EDI;
using VeroReader.Models;

namespace VeroReader.Lines
{
    [LineType("10", "Registro de Movimento", DelimitationType.TextEdi, TypeRecordEdi.TreDetalhe,typeof(RegistroMovimentoModel))]
    public class RegistroMovimento : RecordEdi
    {
        public RegistroMovimentoModel Model { get; set; }

        public RegistroMovimento()
        {
            /*
             * Aqui é que iremos informar as características de cada campo do arquivo
             * Na classe base, TCampoRegistroEDI, temos a propriedade CamposEDI, que é uma coleção de objetos
             * TCampoRegistroEDI.
             */
            #region TODOS os Campos
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 001, 002, 0, string.Empty, ' ', "Tipo Registro", "tipo_registro"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 003, 014, 0, string.Empty, ' ', "CNPJ Estabelecimento", "cnpj_estabelecimento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 017, 011, 0, string.Empty, ' ', "Rede", "rede"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 028, 015, 0, string.Empty, ' ', "Estabelecimento", "estabelecimento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 043, 008, 0, string.Empty, ' ', "Terminal", "terminal"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataAAAAMMDD_________, 051, 008, 0, string.Empty, ' ', "Data Movimento", "data_movimento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 059, 008, 0, string.Empty, ' ', "NSU movimento", "nsu_movimento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 067, 002, 0, string.Empty, ' ', "Parcela", "parcela"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 069, 002, 0, string.Empty, ' ', "Qtde Parcelas", "quantidade_parcelas"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediHoraHHMMSS___________, 071, 006, 0, string.Empty, ' ', "Hora Movimento", "hora_movimento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataAAAAMMDD_________, 077, 008, 0, string.Empty, ' ', "Data Origem", "data_origem"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediHoraHHMM_____________, 085, 004, 0, string.Empty, ' ', "Hora Origem", "hora_origem"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 089, 006, 0, string.Empty, ' ', "NSU Origem", "nsu_origem"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 095, 004, 0, string.Empty, ' ', "Cod Mensagem", "codigo_mensagem"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 099, 006, 0, string.Empty, ' ', "Cod Processamento", "codigo_processamento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 105, 004, 0, string.Empty, ' ', "Serviço", "servico"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 109, 002, 0, string.Empty, ' ', "Situação", "situacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 111, 015, 0, string.Empty, ' ', "Valor", "valor"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 126, 015, 0, string.Empty, ' ', "Valor Parcela", "valor_parcela"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataAAAAMMDD_________, 141, 008, 0, string.Empty, ' ', "Data Previsão Crédito ", "data_credito"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 149, 006, 0, string.Empty, ' ', "Tarifa Admin Fixa", "tarifa_administrativa_fixa"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 155, 006, 0, string.Empty, ' ', "Taxa Administração", "taxa_administrativa"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 161, 010, 0, string.Empty, ' ', "Tarifa Admin Cobrada", "tarifa_administrativa_cobrada"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 171, 006, 0, string.Empty, ' ', "Tarifa Comunicação", "tarifa_comunicacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediNumericoSemSeparador_, 177, 015, 0, string.Empty, ' ', "Valor Líquido", "valor_liquido"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 192, 003, 0, string.Empty, ' ', "Prazo", "prazo"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 195, 003, 0, string.Empty, ' ', "Prazo Ùltima Parcela", "prazo_ultima_parcela"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediDataAAAAMMDD_________, 198, 008, 0, string.Empty, ' ', "Data Confirmação", "data_confirmacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediHoraHHMMSS___________, 206, 006, 0, string.Empty, ' ', "Hora Confirmação", "hora_confirmacao"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 212, 040, 0, string.Empty, ' ', "Id Pedido B2B", "id_pedido_b2b"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 252, 014, 0, string.Empty, ' ', "CNPJ/CPF B2B", "cnpj_cpf"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 266, 009, 0, string.Empty, ' ', "Data do movimento ", "data_movimento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 269, 006, 0, string.Empty, ' ', "NSU Formato Antigo ", "nsu_formato_antigo"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 275, 015, 0, string.Empty, ' ', "Rede Estabelecimento", "rede_estabelecimento"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 290, 001, 0, string.Empty, ' ', "Rede Própria", "rede_propria"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 291, 003, 0, string.Empty, ' ', "Bandeira", "bandeira"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 294, 006, 0, string.Empty, ' ', "Bin", "bin"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 300, 004, 0, string.Empty, ' ', "Pan", "pan"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 304, 008, 0, string.Empty, ' ', "Reserva", "reserva"));
            this.Fields.Add(new FieldRegisterEdi(TypeDataEdi.ediAlphaAliDireita______, 312, 009, 0, string.Empty, ' ', "Seqüência Registro", "sequencaia_registro"));

            #endregion
        }
    }
}
