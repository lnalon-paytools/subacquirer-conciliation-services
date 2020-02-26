using BaseReader.Context;
using BaseReader.Edi;
using BaseReader.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaseReader.Helpers;
using BaseReader.Services;
using FirstDataReader.Lines;
using FirstDataReader.Models;
using System.Reflection;

namespace FirstDataReader.Files
{
    /// <summary>
    /// O processamento dos arquivos é diário (segunda à sexta), independentemente se o estabelecimento efetua ou não vendas. 
    /// Caso o estabelecimento não efetue vendas, o arquivo será composto do header e do trailer. 
    /// O arquivo de Movimentação de Vendas organiza os dados financeiros por Grupo, Matriz ou Filial do estabelecimento e por tipo de transação: débito e crédito.
    /// 000 – Header do arquivo Identifica o tipo de arquivo e o nome do estabelecimento.
    /// 101 – Header Matriz Identifica a Matriz do estabelecimento.
    /// 102 – Header Regional Identifica a Regional do estabelecimento.
    /// 103 – Header Centralizadora\ Subsidiária Identifica a centralizadora (3º nível da hierarquia).
    /// 010 – Resumo de vendas cartão débito Identifica o Resumo de Vendas que agrupa os comprovantes de vendas das transações de débito.
    /// 011 – Comprovante de vendas débito Identifica a transação de débito.
    /// 012 – Resumo de vendas crédito Identifica o Resumo de Vendas que agrupa os comprovantes de vendas das transações de crédito.
    /// 013 – Comprovante de vendas - cartão crédito Identifica a transação de crédito.
    /// 014 – Resumo de vendas crédito parcelado Identifica o Resumo de Vendas que agrupa os comprovantes de vendas das transações de parcelado loja(parcelado sem juros).
    /// 015 – Parcelas do Resumo de vendas crédito parcelado Identifica as parcelas que constam no Resumo de Vendas.
    /// 016 – Comprovante de vendas parcelado Identifica a transação de parcelado loja.
    /// 017 – Parcelas do Comprovante de Venda Parcelado Identifica as parcelas dos Comprovantes de Vendas.
    /// 203 – Trailer Centralizadora-Subsidiária Indica a Matriz do estabelecimento.
    /// 202 – Trailer Regional Indica a Regional do estabelecimento.
    /// 201 – Trailer Matriz Indica a centralizadora.
    /// 999 – Trailer do arquivo Indica o final do arquivo.
    /// </summary>
    [FileType("Movimentação de Vendas", "BIN-FISRTDATA", 6, "O processamento dos arquivos é diário (segunda à sexta).", 1)]
    public class MovimentacaoVendas : AbstractTypeFile, ITypeFile
    {
        public Line000 Header { get; set; }
        public List<Line012> ResumoVendasCredito { get; set; }
        public List<Line013> ComprovanteVendasCredito { get; set; }
        public List<Line010> ResumoVendasDebito { get; set; }
        public List<Line011> ComprovanteVendasDebito { get; set; }
        public List<Line014> ResumoVendasCreditoParcelado { get; set; }
        public List<Line015> ParcelasVendasCreditoParcelado { get; set; }
        public List<Line016> ComprovanteVendasCreditoParcelado { get; set; }
        public List<Line017> ParcelasComprovanteVendasCreditoParcelado { get; set; }
        public Line999 Trailer { get; set; }

        public MovimentacaoVendas(List<RecordEdi> lines) : base(lines)
        {
            Header = GetRecord<Line000>();

            ResumoVendasCredito = GetRecords<Line012>();
            ComprovanteVendasCredito = GetRecords<Line013>();
            ResumoVendasDebito = GetRecords<Line010>();
            ComprovanteVendasDebito = GetRecords<Line011>();
            ResumoVendasCreditoParcelado = GetRecords<Line014>();
            ParcelasVendasCreditoParcelado = GetRecords<Line015>();
            ComprovanteVendasCreditoParcelado = GetRecords<Line016>();
            ParcelasComprovanteVendasCreditoParcelado = GetRecords<Line017>();

            Trailer = GetRecord<Line999>();
        }

        public void Import()
        {
            throw new NotImplementedException();
        }

        public void Import(string merchantId, WebhookModel webhookModel)
        {
            throw new NotImplementedException();
        }

        public void Import( new_conciliationEntities db)
        {

        }

        public void Import(new_conciliationEntities db, Importer importer)
        {
            var fileService = new FileService();
            var merchantService = new MerchantService();
            var companyId = Header.Model.CodigoCliente.CompanyId;

            if (Header.Model.CodigoCliente != null)
            {
                var file = new AcquirerFile();

                var merchantFile = new MerchantFile()
                {
                    FileId = file.FileId,
                    FileVersion = Header.Model.LayoutArquivo,
                    MovementDate = Header.Model.DataProcessamento,
                    Sequence = Convert.ToInt32(Header.Model.NumeroArquivo),
                    TotalRecords = Trailer.Model.NumeroSequenciaRegistro,
                    AffiliationId = Header.Model.CodigoCliente.AffiliationId,
                    CompanyId = companyId
                };

                db.MerchantFile.Add(merchantFile);
                db.SaveChanges();

                foreach (var resumo in ResumoVendasCredito)
                {
                    var vendas = ComprovanteVendasCredito.Where(c => c.Model.NumeroResumoVenda == resumo.Model.NumeroResumoVenda).ToList();

                    foreach (var item in vendas)
                    {
                        var brandId = item.Model.BandeiraCartao?.BrandId ?? 1;
                        var tax = merchantService.GetAffiliationTax(Header.Model.CodigoCliente.AffiliationId, brandId, companyId, 1, 1);


                        var searchAmount = TaxHelper.SearchTax(item.Model.ValorBruto, item.Model.ValorLiquido);
                        var originalamount = TaxHelper.ApplyTax(item.Model.ValorBruto, tax.Rate);

                        //var productType = saleService.GetProduct(Header.Model.NomeAdministradora.AcquirerId, Convert.ToInt32(item.Model.CodigoProduto).ToString());

                        var clientTransaction = db.ClientTransaction.FirstOrDefault(t => t.Nsu == item.Model.NumeroControleCliente);

                        var sale = new Sale()
                        {
                            SalesId = Guid.NewGuid(),
                            OrderId = "",
                            CardNumber = item.Model.NumeroCartao.Number,
                            IssueDate = item.Model.DataVenda.ToUniversalTime(),
                            ParcelQtd = item.Model.CodigoCliente,
                            Expiration = item.Model.DataCredito.ToUniversalTime(),
                            TaxCouponNumber = "",
                            UniqueTransactionNumber = Guid.NewGuid(),
                            NsuDoc = item.Model.NumeroComprovanteVenda.ToString(),
                            Tid = item.Model.NumeroControleCliente,

                            // Valor original caluclado pelo cadastro.
                            OriginalGrossValue = originalamount.GrossAmount,
                            OriginalTax = originalamount.Tax,
                            OriginalValueTax = originalamount.TaxAmount,
                            OriginalValueLiquid = originalamount.NetAmount,

                            // Valor recebido pela adquirente
                            GrossValueReceived = searchAmount.GrossAmount,
                            ReceivedTax = searchAmount.Tax,
                            ValueTaxReceived = searchAmount.TaxAmount,
                            LiquidValueReceived = searchAmount.NetAmount,
                            CurrencyId = 1,
                            Reconciled = false,
                            AuthorizationCode = item.Model.Autorizacao,
                            AntecipationPlan = "",
                            Rejected = "",
                            PayValue = 0,
                            ImportDate = DateTime.UtcNow,
                            CaptureLocalDateTime = item.Model.DataVenda.ToUniversalTime(),
                            CancellationCharges = 0,
                            Cancellations = 0,
                            Captures = 1,
                            ChargebackRefunds = 0,
                            Chargebacks = 0,
                            Payments = 0,
                            AdjustedAmount = 0,
                            CompanyId = companyId,
                            BinId = item.Model.NumeroCartao.Bin?.BinId,
                            MerchantFileId = merchantFile.MerchantFileId,
                            TransactionId = clientTransaction?.TransactionId,
                            AcquirerId = 6,
                            BrandId = item.Model.BandeiraCartao?.BrandId ?? 1,
                            CaptureMethodId = item.Model.TipoCaptura.CaptureMethodId,
                            TypeSaleId = 1,
                            AffiliationId = Header.Model.CodigoCliente.AffiliationId,
                            ImporterId = importer.ImporterId,
                            LastPaymentDate = null,
                            LastStatusId = 1,
                            PaymentGatewayid = 1,
                            TerminalId = 1,
                            ProductTypeId = 1,
                            ResumeNumber = item.Model.NumeroResumoVenda.ToString()
                        };

                        db.Sale.Add(sale);


                        var metadata = item.Model.ListProperties();

                        foreach (var meta in metadata)
                        {
                            var metaData = new SaleMetadata()
                            {
                                CompanyId = companyId,
                                Name = meta.Key,
                            };

                            if (meta.Value != null)
                            {
                                metaData.Value = meta.Value.ToString();
                            }

                            sale.SaleMetadata.Add(metaData);
                        }
                    }

                    db.SaveChanges();
                }
            }
            else
            {
                fileService.UnprocessedFiles(1);
            }
        }

        public void Import(new_conciliationEntities db, Importer importer, int fileId)

        {
            var fileService = new FileService();
            var merchantService = new MerchantService();
            var companyId = Header.Model.CodigoCliente.CompanyId;

            if (Header.Model.CodigoCliente != null)
            {
                //var file = new AcquirerFile();

                var merchantFile = new MerchantFile()
                {
                    FileId = fileId,
                    FileVersion = Header.Model.LayoutArquivo,
                    MovementDate = Header.Model.DataProcessamento,
                    Sequence = Convert.ToInt32(Header.Model.NumeroArquivo),
                    TotalRecords = Trailer.Model.NumeroSequenciaRegistro,
                    AffiliationId = Header.Model.CodigoCliente.AffiliationId,
                    CompanyId = companyId
                };

                db.MerchantFile.Add(merchantFile);
                db.SaveChanges();

                foreach (var resumo in ResumoVendasCredito)
                {
                    var vendas = ComprovanteVendasCredito.Where(c => c.Model.NumeroResumoVenda == resumo.Model.NumeroResumoVenda).ToList();

                    foreach (var item in vendas)
                    {
                        var brandId = item.Model.BandeiraCartao?.BrandId ?? 1;
                        var tax = merchantService.GetAffiliationTax(Header.Model.CodigoCliente.AffiliationId, 2, companyId, 1, 1);


                        var searchAmount = TaxHelper.SearchTax(item.Model.ValorBruto, item.Model.ValorLiquido);
                        var originalamount = TaxHelper.ApplyTax(item.Model.ValorBruto, tax.Rate);

                        //var productType = saleService.GetProduct(Header.Model.NomeAdministradora.AcquirerId, Convert.ToInt32(item.Model.CodigoProduto).ToString());

                        var clientTransaction = db.ClientTransaction.FirstOrDefault(t => t.Nsu == item.Model.NumeroControleCliente);

                        var sale = new Sale()
                        {
                            SalesId = Guid.NewGuid(),
                            OrderId = "",
                            CardNumber = item.Model.NumeroCartao.Number,
                            IssueDate = item.Model.DataVenda.ToUniversalTime(),
                            ParcelQtd = item.Model.CodigoCliente,
                            Expiration = item.Model.DataCredito.ToUniversalTime(),
                            TaxCouponNumber = "",
                            UniqueTransactionNumber = Guid.NewGuid(),
                            NsuDoc = item.Model.NumeroComprovanteVenda.ToString(),
                            Tid = item.Model.NumeroControleCliente,

                            // Valor original caluclado pelo cadastro.
                            OriginalGrossValue = originalamount.GrossAmount,
                            OriginalTax = originalamount.Tax,
                            OriginalValueTax = originalamount.TaxAmount,
                            OriginalValueLiquid = originalamount.NetAmount,

                            // Valor recebido pela adquirente
                            GrossValueReceived = searchAmount.GrossAmount,
                            ReceivedTax = searchAmount.Tax,
                            ValueTaxReceived = searchAmount.TaxAmount,
                            LiquidValueReceived = searchAmount.NetAmount,
                            CurrencyId = 1,
                            Reconciled = false,
                            AuthorizationCode = item.Model.Autorizacao,
                            AntecipationPlan = "",
                            Rejected = "",
                            PayValue = 0,
                            ImportDate = DateTime.UtcNow,
                            CaptureLocalDateTime = item.Model.DataVenda.ToUniversalTime(),
                            CancellationCharges = 0,
                            Cancellations = 0,
                            Captures = 1,
                            ChargebackRefunds = 0,
                            Chargebacks = 0,
                            Payments = 0,
                            AdjustedAmount = 0,
                            CompanyId = companyId,
                            BinId = item.Model.NumeroCartao.Bin?.BinId,
                            MerchantFileId = merchantFile.MerchantFileId,
                            TransactionId = clientTransaction?.TransactionId,
                            AcquirerId = 6,
                            BrandId = item.Model.BandeiraCartao?.BrandId ?? 1,
                            CaptureMethodId = item.Model.TipoCaptura.CaptureMethodId,
                            TypeSaleId = 1,
                            AffiliationId = Header.Model.CodigoCliente.AffiliationId,
                            ImporterId = importer.ImporterId,
                            LastPaymentDate = null,
                            LastStatusId = 1,
                            PaymentGatewayid = 1,
                            TerminalId = 1,
                            ProductTypeId = 1,
                            ResumeNumber = item.Model.NumeroResumoVenda.ToString()
                        };

                        db.Sale.Add(sale);


                        var metadata = item.Model.ListProperties();

                        foreach (var meta in metadata)
                        {
                            var metaData = new SaleMetadata()
                            {
                                CompanyId = companyId,
                                Name = meta.Key,
                            };

                            if (meta.Value != null)
                            {
                                metaData.Value = meta.Value.ToString();
                            }

                            sale.SaleMetadata.Add(metaData);
                        }
                    }

                    db.SaveChanges();
                }
            }
            else
            {
                fileService.UnprocessedFiles(1);
            }
        }
    }
}
