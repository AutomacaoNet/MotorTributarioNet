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
using MotorTributarioNet.Impostos.Tributacoes;
using TestCalculosTributarios.Entidade;
using Xunit;

namespace TestCalculosTributarios
{
    /// <summary>
    /// Testes do cálculo das alíquotas de IBS e CBS do Simples Nacional pelo faturamento (RBT12)
    /// </summary>
    public class CalculoAliquotasSimplesNacionalTest
    {
        [Fact]
        public void AliquotasComParcelaADeduzir()
        {
            var resultado = new CalculoAliquotasSimplesNacional(1000000.00m, 10.70m, 22500.00m, 0.17m, 15.33m).Calcula();

            // 1.000.000 × 10,70% − 22.500 = 84.500; ÷ 1.000.000 = 8,45%
            // CBS: 8,45 × 15,33% = 1,295385 -> 1,2954; IBS: 8,45 × 0,17% = 0,014365 -> 0,0144
            Assert.Equal(8.45m, resultado.PercentualAliquotaEfetiva);
            Assert.Equal(1.2954m, resultado.PercentualCbs);
            Assert.Equal(0.0144m, resultado.PercentualIbs);
        }

        [Fact]
        public void AliquotasNaPrimeiraFaixaSemParcelaADeduzir()
        {
            var resultado = new CalculoAliquotasSimplesNacional(180000.00m, 4.00m, 0m, 0.17m, 15.33m).Calcula();

            Assert.Equal(4.00m, resultado.PercentualAliquotaEfetiva);
            Assert.Equal(0.6132m, resultado.PercentualCbs);
            Assert.Equal(0.0068m, resultado.PercentualIbs);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1000)]
        public void ReceitaBrutaZeroOuNegativaGeraErro(double receitaBruta)
        {
            var calculo = new CalculoAliquotasSimplesNacional((decimal)receitaBruta, 4.00m, 0m, 0.17m, 15.33m);

            var erro = Assert.Throws<ArgumentOutOfRangeException>(() => calculo.Calcula());
            Assert.Contains("RBT12", erro.Message);
        }

        [Fact]
        public void AliquotaEfetivaNegativaGeraErro()
        {
            var calculo = new CalculoAliquotasSimplesNacional(100000.00m, 4.00m, 5000.00m, 0.17m, 15.33m);

            var erro = Assert.Throws<ArgumentException>(() => calculo.Calcula());
            Assert.Contains("faixa", erro.Message);
        }

        [Fact]
        public void ReparticaoDoIbsZeroResultaEmAliquotaDoIbsZero()
        {
            var resultado = new CalculoAliquotasSimplesNacional(1000000.00m, 10.70m, 22500.00m, 0m, 15.33m).Calcula();

            Assert.Equal(8.45m, resultado.PercentualAliquotaEfetiva);
            Assert.Equal(1.2954m, resultado.PercentualCbs);
            Assert.Equal(0m, resultado.PercentualIbs);
        }

        [Fact]
        public void AliquotasCalculadasAplicadasNoItem()
        {
            var aliquotas = new CalculoAliquotasSimplesNacional(1000000.00m, 10.70m, 22500.00m, 0.17m, 15.33m).Calcula();
            var produto = new Produto { ValorProduto = 2000.00m, QuantidadeProduto = 1.000m };

            var resultado = new FacadeCalculadoraTributacao(produto)
                .CalculaIbsCbsSimplesNacional(aliquotas.PercentualIbs, aliquotas.PercentualCbs);

            Assert.Equal(0.288m, resultado.ValorIbs);
            Assert.Equal(25.908m, resultado.ValorCbs);
        }
    }
}
