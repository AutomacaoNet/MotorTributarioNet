//                      Projeto: Motor Tributario
//          Biblioteca C# para Cálculos Tributários Do Brasil
//                    NF-e, NFC-e, CT-e, SAT-Fiscal
//
//  Esta biblioteca é software livre; você pode redistribuí-la e/ou modificá-la
// sob os termos da Licença Pública Geral Menor do GNU conforme publicada pela
// Free Software Foundation; tanto a versão 2.1 da Licença, ou (a seu critério)
// qualquer versão posterior.
//
//  Esta biblioteca é distribuída na expectativa de que seja útil, porém, SEM
// NENHUMA GARANTIA; nem mesmo a garantia implícita de COMERCIABILIDADE OU
// ADEQUAÇÃO A UMA FINALIDADE ESPECÍFICA. Consulte a Licença Pública Geral Menor
// do GNU para mais detalhes. (Arquivo LICENÇA.TXT ou LICENSE.TXT)
//
//  Você deve ter recebido uma cópia da Licença Pública Geral Menor do GNU junto
// com esta biblioteca; se não, escreva para a Free Software Foundation, Inc.,
// no endereço 59 Temple Street, Suite 330, Boston, MA 02111-1307 USA.
// Você também pode obter uma copia da licença em:
// https://github.com/AutomacaoNet/MotorTributarioNet/blob/master/LICENSE

using MotorTributarioNet.Facade;
using MotorTributarioNet.Flags;
using TestCalculosTributarios.Entidade;
using Xunit;

namespace TestCalculosTributarios
{
    /// <summary>
    /// Testes da base de cálculo do IBS/CBS com os valores de ICMS, PIS, COFINS e ISSQN
    /// informados pela aplicação (interface opcional ITributavelIbsCbs)
    /// </summary>
    public class CalculoBaseIbsCbsValoresInformadosTest
    {
        private static ProdutoIbsCbs NovoProduto(decimal valorProduto)
        {
            return new ProdutoIbsCbs
            {
                ValorProduto = valorProduto,
                QuantidadeProduto = 1.000m,
                PercentualIbsUF = 0.10m,
                PercentualIbsMunicipal = 0.00m,
                PercentualCbs = 0.90m
            };
        }

        private static void VerificaResultado(Produto produto, decimal baseEsperada, decimal ibsUfEsperado, decimal cbsEsperada)
        {
            var facade = new FacadeCalculadoraTributacao(produto, TipoDesconto.Incondicional);

            var ibs = facade.CalculaIbs();
            var ibsMunicipal = facade.CalculaIbsMunicipal();
            var cbs = facade.CalculaCbs();

            Assert.Equal(baseEsperada, ibs.BaseCalculo);
            Assert.Equal(baseEsperada, ibsMunicipal.BaseCalculo);
            Assert.Equal(baseEsperada, cbs.BaseCalculo);
            Assert.Equal(ibsUfEsperado, ibs.Valor);
            Assert.Equal(cbsEsperada, cbs.Valor);
        }

        [Fact]
        public void BaseComIcmsPisCofinsInformados()
        {
            var produto = NovoProduto(1000.00m);
            produto.Frete = 50.00m;
            produto.Seguro = 10.00m;
            produto.OutrasDespesas = 20.00m;
            produto.Desconto = 30.00m;
            produto.ValorIcmsInformado = 180.00m;
            produto.ValorPisInformado = 16.50m;
            produto.ValorCofinsInformado = 76.00m;

            // 1000 + 50 + 10 + 20 - 30 - 180 - 16,50 - 76 = 777,50
            VerificaResultado(produto, 777.50m, 0.78m, 7.00m);
        }

        [Fact]
        public void ValorInformadoZeroNaoCaiNoRecalculo()
        {
            var produto = NovoProduto(1000.00m);
            produto.Frete = 50.00m;
            produto.Desconto = 30.00m;
            produto.PercentualIcms = 18.00m;
            produto.ValorIcmsInformado = 0m;
            produto.ValorPisInformado = 0m;
            produto.ValorCofinsInformado = 0m;

            // 1000 + 50 - 30 = 1020 (zero informado não é o mesmo que nulo)
            VerificaResultado(produto, 1020.00m, 1.02m, 9.18m);
        }

        [Fact]
        public void SimplesNacionalCsosn102ComIcmsInformadoZero()
        {
            var produto = NovoProduto(1000.00m);
            produto.Csosn = MotorTributarioNet.Flags.Csosn.Csosn102;
            produto.PercentualIcms = 18.00m;
            produto.ValorIcmsInformado = 0m;

            VerificaResultado(produto, 1000.00m, 1.00m, 9.00m);
        }

        [Fact]
        public void IcmsInformadoComReducaoDeBase()
        {
            var produto = NovoProduto(1000.00m);
            produto.PercentualIcms = 18.00m;
            produto.ValorIcmsInformado = 120.00m;

            VerificaResultado(produto, 880.00m, 0.88m, 7.92m);
        }

        [Fact]
        public void SomenteIcmsInformadoMantemPisCofinsRecalculados()
        {
            var produto = NovoProduto(1000.00m);
            produto.PercentualIcms = 18.00m;
            produto.PercentualPis = 1.65m;
            produto.PercentualCofins = 7.60m;
            produto.ValorIcmsInformado = 120.00m;

            // 1000 - 120 (informado) - PIS 16,50 - COFINS 76,00 (recalculados) = 787,50
            // IBS UF = 0,7875 -> 0,79; CBS = 7,0875 -> 7,09
            VerificaResultado(produto, 787.50m, 0.79m, 7.09m);
        }

        [Fact]
        public void ServicoComIssqnInformado()
        {
            var produto = NovoProduto(1000.00m);
            produto.IsServico = true;
            produto.PercentualIssqn = 5.00m;
            produto.ValorIssqnInformado = 20.00m;

            VerificaResultado(produto, 980.00m, 0.98m, 8.82m);
        }

        [Theory]
        [InlineData(93.88, 10.20, 0, 0, 0, 0, 80.68, 0.04, 9.04)]
        [InlineData(80.51, 14.39, 7.75, 10, 40, 18, 63.12, 0.03, 7.07)]
        [InlineData(82.40, 8.91, 7.94, 10, 30, 12, 70.49, 0.04, 7.89)]
        public void IpiEIcmsStNaoAlteramABase(double valorProduto, double icmsInformado, double valorIpi,
            double percentualIpi, double percentualMva, double percentualIcmsSt,
            double baseEsperada, double ibsUfEsperado, double cbsEsperada)
        {
            var produto = new ProdutoIbsCbs
            {
                ValorProduto = (decimal)valorProduto,
                QuantidadeProduto = 1.000m,
                Desconto = 8.00m,
                Frete = 5.00m,
                PercentualIbsUF = 0.05m,
                PercentualIbsMunicipal = 0.05m,
                PercentualCbs = 11.20m,
                ValorIpi = (decimal)valorIpi,
                PercentualIpi = (decimal)percentualIpi,
                PercentualMva = (decimal)percentualMva,
                PercentualIcmsSt = (decimal)percentualIcmsSt,
                ValorIcmsInformado = (decimal)icmsInformado
            };

            // vProd + 5 (frete) - 8 (desconto) - ICMS informado; IPI e ICMS-ST ficam fora
            VerificaResultado(produto, (decimal)baseEsperada, (decimal)ibsUfEsperado, (decimal)cbsEsperada);
        }

        [Fact]
        public void DifalComIcmsEFcpDeDestinoInformados()
        {
            var produto = NovoProduto(1000.00m);
            produto.ValorIcmsInformado = 120.00m;
            produto.ValorIcmsUfDestinoInformado = 60.00m;
            produto.ValorFcpUfDestinoInformado = 20.00m;

            // 1000 - 120 - 60 - 20 = 800
            VerificaResultado(produto, 800.00m, 0.80m, 7.20m);
        }

        [Fact]
        public void FcpInformado()
        {
            var produto = NovoProduto(1000.00m);
            produto.ValorIcmsInformado = 180.00m;
            produto.ValorFcpInformado = 20.00m;

            VerificaResultado(produto, 800.00m, 0.80m, 7.20m);
        }

        [Fact]
        public void FcpInformadoZeroNaoCaiNaEstimativaPorPercentual()
        {
            var produto = NovoProduto(1000.00m);
            produto.PercentualFcp = 2.00m;
            produto.ValorIcmsInformado = 180.00m;
            produto.ValorFcpInformado = 0m;

            VerificaResultado(produto, 820.00m, 0.82m, 7.38m);
        }

        [Fact]
        public void SemValoresDeDestinoNadaEDeduzido()
        {
            var produto = NovoProduto(1000.00m);
            produto.ValorIcmsInformado = 120.00m;

            VerificaResultado(produto, 880.00m, 0.88m, 7.92m);
        }

        [Fact]
        public void FcpNaoInformadoContinuaEstimadoPeloPercentual()
        {
            var produto = NovoProduto(1000.00m);
            produto.PercentualFcp = 2.00m;
            produto.ValorIcmsInformado = 180.00m;

            // 1000 - 180 - FCP estimado 20 (2% de 1000) = 800
            VerificaResultado(produto, 800.00m, 0.80m, 7.20m);
        }

        [Fact]
        public void ImpostoDeImportacaoInformadoSomaNaBase()
        {
            var produto = NovoProduto(1000.00m);
            produto.ValorIcmsInformado = 0m;
            produto.ValorImpostoImportacaoInformado = 100.00m;

            // 1000 + 100 (II) = 1100
            VerificaResultado(produto, 1100.00m, 1.10m, 9.90m);
        }

        [Fact]
        public void IcmsMonofasicoInformadoSubtraiDaBase()
        {
            var produto = NovoProduto(1000.00m);
            produto.ValorIcmsInformado = 0m;
            produto.ValorIcmsMonofasicoInformado = 150.00m;

            VerificaResultado(produto, 850.00m, 0.85m, 7.65m);
        }

        [Fact]
        public void ImpostoSeletivoInformadoSomaNaBase()
        {
            var produto = NovoProduto(1000.00m);
            produto.PercentualIbsUF = 0.05m;
            produto.PercentualIbsMunicipal = 0.05m;
            produto.PercentualCbs = 8.80m;
            produto.ValorIcmsInformado = 250.00m;
            produto.ValorPisInformado = 0m;
            produto.ValorCofinsInformado = 0m;
            produto.ValorImpostoSeletivoInformado = 187.50m;

            // 1000 - 250 + 187,50 (IS) = 937,50
            // IBS UF e IBS Mun = 0,46875 -> 0,47; CBS = 82,50
            VerificaResultado(produto, 937.50m, 0.47m, 82.50m);

            var ibsMunicipal = new FacadeCalculadoraTributacao(produto, TipoDesconto.Incondicional).CalculaIbsMunicipal();
            Assert.Equal(0.47m, ibsMunicipal.Valor);
        }

        [Theory]
        [InlineData(true, true, 820.00, 0.82, 7.38)]
        [InlineData(false, false, 727.50, 0.73, 6.55)]
        [InlineData(true, false, 744.00, 0.74, 6.70)]
        [InlineData(false, true, 803.50, 0.80, 7.23)]
        public void PisStECofinsStSomandoNoTotalNaoSaoDeduzidos(bool pisStSoma, bool cofinsStSoma,
            double baseEsperada, double ibsUfEsperado, double cbsEsperada)
        {
            var produto = NovoProduto(1000.00m);
            produto.ValorIcmsInformado = 180.00m;
            produto.ValorPisInformado = 16.50m;
            produto.ValorCofinsInformado = 76.00m;
            produto.PisStSomaNoTotal = pisStSoma;
            produto.CofinsStSomaNoTotal = cofinsStSoma;

            VerificaResultado(produto, (decimal)baseEsperada, (decimal)ibsUfEsperado, (decimal)cbsEsperada);
        }

        [Fact]
        public void PisStECofinsStSomandoNoTotalTambemNaoDeduzemOValorRecalculado()
        {
            var produto = NovoProduto(1000.00m);
            produto.PercentualPis = 1.65m;
            produto.PercentualCofins = 7.60m;
            produto.ValorIcmsInformado = 180.00m;
            produto.PisStSomaNoTotal = true;
            produto.CofinsStSomaNoTotal = true;

            // PIS e COFINS não informados seriam recalculados (16,50 e 76,00), mas não são deduzidos
            VerificaResultado(produto, 820.00m, 0.82m, 7.38m);
        }

        [Fact]
        public void TributavelSemAInterfaceContinuaRecalculando()
        {
            var produto = new Produto
            {
                ValorProduto = 1000.00m,
                QuantidadeProduto = 1.000m,
                PercentualIbsUF = 0.10m,
                PercentualCbs = 0.90m,
                PercentualIcms = 18.00m,
                PercentualPis = 1.65m,
                PercentualCofins = 7.60m
            };

            // 1000 - ICMS 180 - PIS 16,50 - COFINS 76 = 727,50 (comportamento anterior)
            VerificaResultado(produto, 727.50m, 0.73m, 6.55m);
        }

        [Fact]
        public void InterfaceComTodosOsValoresNulosContinuaRecalculando()
        {
            var produto = NovoProduto(1000.00m);
            produto.PercentualIcms = 18.00m;
            produto.PercentualPis = 1.65m;
            produto.PercentualCofins = 7.60m;

            VerificaResultado(produto, 727.50m, 0.73m, 6.55m);
        }
    }
}
