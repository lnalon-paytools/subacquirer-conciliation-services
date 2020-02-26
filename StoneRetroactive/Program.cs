using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SplitData.SplitContext;

namespace StoneRetroactive
{
    class Program
    {
        static void Main(string[] args)
        {
            var stoneApiService = new StoneReader.Api.StoneApiService();
            var db = new SplitContext();
            db.Database.CommandTimeout = 0;

            for (int i = 3; i < 3 + 1; i++)
            {
                Console.WriteLine("mês - " + i);

                for (int j = 1; j <= DateTime.DaysInMonth(2019, i); j++)
                {
                    var date = new DateTime(2019,02, 28);

                    if (date.Day > 25)
                    {


                        Console.WriteLine("data - " + date.ToString("d"));

                        var file = stoneApiService.GetFile(date);

                        var listUpdate = new List<SaleInstallment>();
                        var listUpdatePay = new List<SaleInstallment>();

                        var listSaleIds = file.FinancialTransactions.Select(a => a.AcquirerTransactionKey).ToList();
                        var sales = db.Sale.Where(s => listSaleIds.Contains(s.AcquirerTransactionKey)).ToList();
                        var saleid = sales.Select(s => s.SaleId).ToList();
                        var instalment = db.SaleInstallment.Where(s => saleid.Contains(s.SaleId)).ToList();

                        //data previsão
                        if (sales.Any())
                        {
                            foreach (var item in file.FinancialTransactions)
                            {
                                if (item.AcquirerTransactionKey == "29681696835194")
                                {
                                    var teste = "";
                                }


                                var sal = sales.FirstOrDefault(s => s.AcquirerTransactionKey == item.AcquirerTransactionKey);
                                if (sal != null)
                                {
                                    var inst = instalment.Where(s => s.SaleId == sal.SaleId).ToList();

                                    //if (item.Cancellations == null)
                                    {
                                        Console.WriteLine("previsão - " + item.AcquirerTransactionKey);

                                        foreach (var itemp in inst)
                                        {
                                            var number = itemp.InstalmentNumber.ToString();
                                            if (item.Installments != null)
                                            {
                                                var instalStone =
                                                                                       item.Installments.FirstOrDefault(t =>
                                                                                           t.InstallmentNumber == number);

                                                if (instalStone != null)
                                                {
                                                    if (!instalStone.IsSuspendedByChargeback())
                                                    {
                                                        var paymenteDate = DateTime.ParseExact(instalStone.PrevisionPaymentDate,
                                                                                                                                   "yyyyMMdd", CultureInfo.InvariantCulture);

                                                        itemp.AcquirerPrevisionDate = paymenteDate;

                                                        listUpdate.Add(itemp);
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }


                            db.BulkUpdate(listUpdate);

                            //data pagamento
                            foreach (var item in file.FinancialTransactionsAccounts)
                            {
                                if (item.AcquirerTransactionKey == "20281279497081")
                                {
                                    var teste = "";
                                }

                                var sal = sales.FirstOrDefault(s => s.AcquirerTransactionKey == item.AcquirerTransactionKey);
                                if (sal != null)
                                {
                                    var inst = instalment.Where(s => s.SaleId == sal.SaleId).ToList();

                                    if (item.Cancellations == null)
                                    {
                                        Console.WriteLine("pagamento - " + item.AcquirerTransactionKey);

                                        foreach (var itemp in item.Installments)
                                        {
                                            var number = Convert.ToInt32(itemp.InstallmentNumber);

                                            if (item.Installments != null)
                                            {
                                                var instalStone = inst.FirstOrDefault(t => t.InstalmentNumber == number);

                                                if (!itemp.IsSuspendedByChargeback())
                                                {
                                                    var paymenteDate = DateTime.ParseExact(
                                                        itemp.PaymentDate == null
                                                            ? itemp.PrevisionPaymentDate
                                                            : itemp.PaymentDate, "yyyyMMdd",
                                                        CultureInfo.InvariantCulture);

                                                    instalStone.AcquirerPaymentDate = paymenteDate;


                                                    listUpdatePay.Add(instalStone);

                                                }

                                            }
                                        }
                                    }
                                }
                            }

                            db.BulkUpdate(listUpdatePay);
                        }

                        var sw = new System.IO.StreamWriter(@"d://log_stone.txt", true);
                        sw.WriteLine(date);
                        sw.Close();
                    }
                }
            }
        }
    }
}
