using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppTesteCielo.AcquirersLayouts.Detalhes
{
    public class DetalheBandeiraSaldoAberto
    {
        public string TipoRegistro { get; set; }
        public string EstabelecimentoMatriz { get; set; }
        public string DataBase { get; set; }
        public string TipoPlataforma { get; set; }
        public string CódigoBandeira { get; set; }
        public int QuantidadeFiliais { get; set; }
        public string SinalValorBruto { get; set; }
        public decimal ValorBruto { get; set; }
        public string SinalValorLíquido { get; set; }
        public decimal ValorLíquido { get; set; }
        public string SinalValorArv { get; set; }
        public decimal ValorArv { get; set; }
        public string SinalValorCompensar { get; set; }
        public decimal ValorCompensar { get; set; }
        public string SinalValorCessão { get; set; }
        public decimal ValorCessão { get; set; }
        public string UsoCielo { get; set; }
    }
}
