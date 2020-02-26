using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CieloReader.Models
{
    /// <summary>
    /// Tabela I - Tipo de opção de extrato
    /// </summary>
    public enum OpcaoExtrato
    {
        VendaComCv = 01,
        VendaSemCv = 02,
        VendaComCvParceladoFuturo = 03,
        PagamentoComCv = 04,
        PagamentoSemCv = 05,
        AntecipaçãoDeRecebíveisComCVouSemCv = 06,
        CessãodeRecebíveis = 07,
        ParcelasPendentes = 08,
        SaldoEmAberto = 09
    }
}
