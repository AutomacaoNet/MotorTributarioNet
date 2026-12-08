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

using System;
using MotorTributarioNet.Facade;
using MotorTributarioNet.Flags;
using MotorTributarioNet.Impostos;
using TestCalculosTributarios.Entidade;
using Xunit;

namespace TestCalculosTributarios
{
    /// <summary>
    /// Testes do valor líquido do item (vProdLiq e vUnComLiq - NT 2026.008) pela dedução integral
    /// </summary>
    public class CalculoValorLiquidoTest
    {
        /// <summary>
        /// Monta o item a partir do valor total (vProd) e da quantidade (qCom), como na nota
        /// </summary>
        private static ProdutoIbsCbs NovoProduto(decimal valorTotalProduto, decimal quantidade)
        {
            return new ProdutoIbsCbs
            {
                ValorProduto = valorTotalProduto / quantidade,
                QuantidadeProduto = quantidade
            };
        }

        private static IResultadoCalculoValorLiquido Calcula(Produto produto)
        {
            return new FacadeCalculadoraTributacao(produto, TipoDesconto.Incondicional).CalculaValorLiquido();
        }

        private static void Verifica(IResultadoCalculoValorLiquido resultado, decimal valorLiquidoEsperado, decimal valorUnitarioEsperado)
        {
            Assert.Equal(valorLiquidoEsperado, resultado.ValorProdutoLiquido);
            Assert.Equal(valorUnitarioEsperado, resultado.ValorUnitarioLiquido);
            Assert.True(resultado.ConfereComValorUnitario);
        }

        [Fact]
        public void IcmsInformadoSaiDoValorDoProduto()
        {
            var produto = NovoProduto(250.00m, 2m);
            produto.ValorIcmsInformado = 45.00m;

            Verifica(Calcula(produto), 205.00m, 102.50m);
        }

        [Fact]
        public void IcmsInformadoComReducaoDeBase()
        {
            var produto = NovoProduto(250.00m, 2m);
            produto.ValorIcmsInformado = 27.00m;

            Verifica(Calcula(produto), 223.00m, 111.50m);
        }

        [Fact]
        public void ValorUnitarioSaiDoValorCheio()
        {
            var produto = NovoProduto(93.8828391734m, 2m);
            produto.ValorIcmsInformado = 10.20m;

            // 93,8828391734 - 10,20 = 83,6828391734 -> 83,68; ÷ 2 = 41,8414195867
            Verifica(Calcula(produto), 83.68m, 41.8414195867m);
        }

        [Fact]
        public void IpiEIcmsStNaoSaemDoValorLiquido()
        {
            var produto = NovoProduto(80.5145868176m, 2m);
            produto.ValorIcmsInformado = 14.3901011291m;
            produto.ValorIpi = 7.75m;
            produto.PercentualIpi = 10.00m;
            produto.PercentualMva = 40.00m;
            produto.PercentualIcmsSt = 18.00m;

            // 80,5145868176 - 14,3901011291 = 66,1244856885 -> 66,12; ÷ 2 = 33,06224284425 -> 33,0622428443
            Verifica(Calcula(produto), 66.12m, 33.0622428443m);
        }

        [Fact]
        public void IcmsPisCofinsInformadosSaemDoValorDoProduto()
        {
            var produto = NovoProduto(1000.00m, 1m);
            produto.ValorIcmsInformado = 180.00m;
            produto.ValorPisInformado = 16.50m;
            produto.ValorCofinsInformado = 76.00m;

            var resultado = Calcula(produto);

            Verifica(resultado, 727.50m, 727.50m);
            Assert.Equal(272.50m, resultado.ValorTributosDeduzidos);
        }

        [Fact]
        public void TributosNaoInformadosSaoRecalculados()
        {
            var produto = new Produto
            {
                ValorProduto = 1000.00m,
                QuantidadeProduto = 1m,
                PercentualIcms = 18.00m,
                PercentualPis = 1.65m,
                PercentualCofins = 7.60m
            };

            // 1000 - ICMS 180 - PIS 16,50 - COFINS 76 = 727,50
            Verifica(Calcula(produto), 727.50m, 727.50m);
        }

        [Fact]
        public void IssqnInformadoSaiDoValorDoServico()
        {
            var produto = NovoProduto(1000.00m, 1m);
            produto.IsServico = true;
            produto.PercentualIssqn = 5.00m;
            produto.ValorIssqnInformado = 50.00m;

            Verifica(Calcula(produto), 950.00m, 950.00m);
        }

        [Fact]
        public void DizimaNoValorUnitarioFechaDentroDaTolerancia()
        {
            var produto = NovoProduto(100.00m, 3m);

            // 33,3333333333 × 3 = 99,9999999999, dentro da tolerância de 0,01
            Verifica(Calcula(produto), 100.00m, 33.3333333333m);
        }

        [Fact]
        public void ValorUnitarioMantemMaisDeDuasCasas()
        {
            var produto = NovoProduto(3637.04m, 100m);

            // O unitário não pode sair 36,37 (daria 3.637,00)
            Verifica(Calcula(produto), 3637.04m, 36.3704m);
        }

        [Fact]
        public void TributosMaioresQueOValorDoProdutoZeramOValorLiquido()
        {
            var produto = NovoProduto(100.00m, 2m);
            produto.ValorIcmsInformado = 150.00m;

            var resultado = Calcula(produto);

            Verifica(resultado, 0.00m, 0m);
            Assert.Equal(0m, resultado.ValorProdutoLiquidoSemArredondamento);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void QuantidadeZeroOuNegativaGeraErro(double quantidade)
        {
            var produto = new Produto { ValorProduto = 100.00m, QuantidadeProduto = (decimal)quantidade };

            var erro = Assert.Throws<ArgumentOutOfRangeException>(() => Calcula(produto));
            Assert.Contains("quantidade", erro.Message);
        }

        [Fact]
        public void DescontoEFreteNaoAlteramOValorLiquido()
        {
            var produto = NovoProduto(93.8828391734m, 2m);
            produto.ValorIcmsInformado = 10.20m;
            produto.Desconto = 8.00m;
            produto.Frete = 5.00m;

            Verifica(Calcula(produto), 83.68m, 41.8414195867m);
        }

        [Fact]
        public void BaseDoIbsCbsEOValorLiquidoMaisFreteMenosDesconto()
        {
            var produto = NovoProduto(93.8828391734m, 2m);
            produto.ValorIcmsInformado = 10.20m;
            produto.Desconto = 8.00m;
            produto.Frete = 5.00m;
            produto.PercentualCbs = 0.90m;

            var facade = new FacadeCalculadoraTributacao(produto, TipoDesconto.Incondicional);
            var valorLiquido = facade.CalculaValorLiquido();
            var cbs = facade.CalculaCbs();

            // vBC = vProdLiq + vFrete + vSeg + vOutro − vDesc = 83,6828391734 + 5,00 − 8,00 = 80,6828391734
            Assert.Equal(80.6828391734m, cbs.BaseCalculoSemArredondamento);
            Assert.Equal(valorLiquido.ValorProdutoLiquidoSemArredondamento + produto.Frete + produto.Seguro + produto.OutrasDespesas - produto.Desconto,
                cbs.BaseCalculoSemArredondamento);
        }
    }
}
