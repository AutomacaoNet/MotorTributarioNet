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
using TestCalculosTributarios.Entidade;
using Xunit;

namespace TestCalculosTributarios
{
    /// <summary>
    /// Testes das propriedades sem arredondamento dos resultados de IBS UF, IBS Municipal e CBS
    /// </summary>
    public class CalculoIbsCbsSemArredondamentoTest
    {
        [Theory]
        [InlineData(25.00, 0.02, 0.025)]
        [InlineData(5.00, 0.00, 0.005)]
        [InlineData(15.00, 0.02, 0.015)]
        public void IbsExpoeValorCheioEMantemValorArredondado(double valorProduto, double valorEsperado, double valorCheioEsperado)
        {
            var produto = new Produto
            {
                ValorProduto = (decimal)valorProduto,
                QuantidadeProduto = 1.000m,
                PercentualIbsUF = 0.10m,
                PercentualIbsMunicipal = 0.10m
            };

            var facade = new FacadeCalculadoraTributacao(produto);
            var ibs = facade.CalculaIbs();
            var ibsMunicipal = facade.CalculaIbsMunicipal();

            // Valor continua com o arredondamento bancário de sempre
            Assert.Equal((decimal)valorEsperado, ibs.Valor);
            Assert.Equal((decimal)valorCheioEsperado, ibs.ValorSemArredondamento);
            Assert.Equal((decimal)valorProduto, ibs.BaseCalculoSemArredondamento);

            Assert.Equal((decimal)valorEsperado, ibsMunicipal.Valor);
            Assert.Equal((decimal)valorCheioEsperado, ibsMunicipal.ValorSemArredondamento);
            Assert.Equal((decimal)valorProduto, ibsMunicipal.BaseCalculoSemArredondamento);
        }

        [Fact]
        public void CbsExpoeValorCheioEMantemValorArredondado()
        {
            var produto = new Produto
            {
                ValorProduto = 777.50m,
                QuantidadeProduto = 1.000m,
                PercentualCbs = 0.90m
            };

            var cbs = new FacadeCalculadoraTributacao(produto).CalculaCbs();

            Assert.Equal(777.50m, cbs.BaseCalculo);
            Assert.Equal(7.00m, cbs.Valor);
            Assert.Equal(6.9975m, cbs.ValorSemArredondamento);
        }

        [Fact]
        public void BaseCheiaComIcmsDeduzidoCorrespondeABaseArredondada()
        {
            var produto = new Produto
            {
                ValorProduto = 333.33m,
                QuantidadeProduto = 1.000m,
                PercentualIcms = 18.00m,
                PercentualCbs = 0.90m
            };

            var cbs = new FacadeCalculadoraTributacao(produto).CalculaCbs();

            // 333,33 - ICMS 60,00 (59,9994 já arredondado pelo cálculo do ICMS) = 273,33
            Assert.Equal(273.33m, cbs.BaseCalculoSemArredondamento);
            Assert.Equal(cbs.BaseCalculo, Math.Round(cbs.BaseCalculoSemArredondamento, 2));
            Assert.Equal(273.33m * 0.90m / 100, cbs.ValorSemArredondamento);
        }

        [Fact]
        public void BaseCheiaMantemCasasQueOArredondamentoDescarta()
        {
            var produto = new Produto
            {
                ValorProduto = 3.333m,
                QuantidadeProduto = 1.000m,
                PercentualIbsUF = 0.10m,
                PercentualCbs = 0.90m
            };

            var facade = new FacadeCalculadoraTributacao(produto);
            var ibs = facade.CalculaIbs();
            var cbs = facade.CalculaCbs();

            Assert.Equal(3.33m, ibs.BaseCalculo);
            Assert.Equal(3.333m, ibs.BaseCalculoSemArredondamento);
            Assert.Equal(0.003333m, ibs.ValorSemArredondamento);
            Assert.Equal(3.33m, cbs.BaseCalculo);
            Assert.Equal(3.333m, cbs.BaseCalculoSemArredondamento);
            Assert.Equal(0.029997m, cbs.ValorSemArredondamento);
        }
    }
}
