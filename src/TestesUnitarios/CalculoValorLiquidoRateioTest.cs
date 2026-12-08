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
using TestCalculosTributarios.Entidade;
using Xunit;

namespace TestCalculosTributarios
{
    /// <summary>
    /// Testes do valor líquido do item (vProdLiq e vUnComLiq - NT 2026.008) pelo critério do rateio
    /// </summary>
    public class CalculoValorLiquidoRateioTest
    {
        private static ProdutoIbsCbs NovoProduto(decimal valorTotalProduto, decimal quantidade, decimal icmsInformado)
        {
            return new ProdutoIbsCbs
            {
                ValorProduto = valorTotalProduto / quantidade,
                QuantidadeProduto = quantidade,
                ValorIcmsInformado = icmsInformado,
                ValorPisInformado = 0m,
                ValorCofinsInformado = 0m
            };
        }

        [Theory]
        [InlineData("93.8828391734", "10.20", "83.35", "41.6730709728")]
        [InlineData("88.7427205212", "15.9176029963", "72.27", "36.1340930881")]
        [InlineData("80.5145868176", "14.3901011291", "65.57", "32.7837771699")]
        [InlineData("75.7928683615", "8.1697189925", "67.29", "33.6432260706")]
        [InlineData("82.3971721145", "8.9109359141", "73.15", "36.5747694863")]
        public void RateioComDescontoEFrete(string valorProduto, string icms, string valorLiquidoEsperado, string valorUnitarioEsperado)
        {
            var cultura = System.Globalization.CultureInfo.InvariantCulture;
            var produto = NovoProduto(decimal.Parse(valorProduto, cultura), 2m, decimal.Parse(icms, cultura));
            produto.Desconto = 8.00m;
            produto.Frete = 5.00m;

            var resultado = new FacadeCalculadoraTributacao(produto).CalculaValorLiquido(CriterioValorLiquido.Rateio);

            Assert.Equal(decimal.Parse(valorLiquidoEsperado, cultura), resultado.ValorProdutoLiquido);
            Assert.Equal(decimal.Parse(valorUnitarioEsperado, cultura), resultado.ValorUnitarioLiquido);
            Assert.True(resultado.ConfereComValorUnitario);
        }

        [Fact]
        public void RateioRetiraDoProdutoMaisQueOIcmsDaOperacaoQuandoHaDescontoMaiorQueOFrete()
        {
            var produto = NovoProduto(93.8828391734m, 2m, 10.20m);
            produto.Desconto = 8.00m;
            produto.Frete = 5.00m;

            var resultado = new FacadeCalculadoraTributacao(produto).CalculaValorLiquido(CriterioValorLiquido.Rateio);

            // t_embutida = 10,20 ÷ 90,8828391734 = 11,2232409251%; tributo do produto = 10,54
            Assert.Equal(10.54m, Math.Round(resultado.ValorTributosDeduzidos, 2));
        }

        [Fact]
        public void SemDescontoEFreteRateioIgualADeducaoIntegral()
        {
            var produto = NovoProduto(250.00m, 2m, 45.00m);
            var facade = new FacadeCalculadoraTributacao(produto);

            var rateio = facade.CalculaValorLiquido(CriterioValorLiquido.Rateio);
            var integral = facade.CalculaValorLiquido(CriterioValorLiquido.DeducaoIntegral);

            Assert.Equal(205.00m, rateio.ValorProdutoLiquido);
            Assert.Equal(102.50m, rateio.ValorUnitarioLiquido);
            Assert.Equal(integral.ValorProdutoLiquido, rateio.ValorProdutoLiquido);
            Assert.Equal(integral.ValorUnitarioLiquido, rateio.ValorUnitarioLiquido);
        }

        [Fact]
        public void ValorDaOperacaoZeroNaoRateiaENaoGeraErro()
        {
            var produto = NovoProduto(100.00m, 2m, 0m);
            produto.Desconto = 100.00m;

            var resultado = new FacadeCalculadoraTributacao(produto).CalculaValorLiquido(CriterioValorLiquido.Rateio);

            Assert.Equal(100.00m, resultado.ValorProdutoLiquido);
            Assert.Equal(50.00m, resultado.ValorUnitarioLiquido);
            Assert.True(resultado.ConfereComValorUnitario);
        }

        [Fact]
        public void TaxaEmbutidaMaiorQueUmZeraOValorLiquido()
        {
            var produto = NovoProduto(100.00m, 2m, 150.00m);

            var resultado = new FacadeCalculadoraTributacao(produto).CalculaValorLiquido(CriterioValorLiquido.Rateio);

            Assert.Equal(0.00m, resultado.ValorProdutoLiquido);
            Assert.Equal(0m, resultado.ValorUnitarioLiquido);
        }

        [Fact]
        public void CriterioNaoInformadoUsaADeducaoIntegral()
        {
            var produto = NovoProduto(93.8828391734m, 2m, 10.20m);
            produto.Desconto = 8.00m;
            produto.Frete = 5.00m;

            var resultado = new FacadeCalculadoraTributacao(produto).CalculaValorLiquido();

            Assert.Equal(83.68m, resultado.ValorProdutoLiquido);
            Assert.Equal(41.8414195867m, resultado.ValorUnitarioLiquido);
        }

        [Fact]
        public void BaseDoIbsCbsEOValorLiquidoMaisAcessoriasRateadas()
        {
            var produto = NovoProduto(93.8828391734m, 2m, 10.20m);
            produto.Desconto = 8.00m;
            produto.Frete = 5.00m;
            produto.PercentualCbs = 0.90m;

            var facade = new FacadeCalculadoraTributacao(produto);
            var valorLiquido = facade.CalculaValorLiquido(CriterioValorLiquido.Rateio);
            var cbs = facade.CalculaCbs();

            // vBC = vProdLiq + (vFrete + vSeg + vOutro − vDesc) × (1 − t_embutida)
            //     = 83,3461... + (−3,00) × (1 − 0,112232...) = 80,6828391734
            var valorOperacao = 93.8828391734m - 8.00m + 5.00m;
            var taxaEmbutida = 10.20m / valorOperacao;
            var acessorias = produto.Frete + produto.Seguro + produto.OutrasDespesas - produto.Desconto;
            var baseReconstruida = valorLiquido.ValorProdutoLiquidoSemArredondamento + acessorias * (1 - taxaEmbutida);

            Assert.Equal(80.6828391734m, cbs.BaseCalculoSemArredondamento);
            Assert.Equal(cbs.BaseCalculoSemArredondamento, Math.Round(baseReconstruida, 10));
        }
    }
}
