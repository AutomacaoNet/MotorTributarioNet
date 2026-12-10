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
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using MotorTributarioNet.Facade;
using MotorTributarioNet.Flags;
using TestCalculosTributarios.Entidade;
using Xunit;

namespace TestCalculosTributarios.Cenarios
{
    /// <summary>
    /// Cenários com 8 casas decimais no preço unitário e na quantidade, conferindo que o cálculo bate
    /// com a nota SEM DIFERENÇA DE CENTAVO.
    ///
    /// Como bater com a nota:
    /// 1. A nota leva vProd com 2 casas. A aplicação informa esse valor em
    ///    ITributavelIbsCbs.ValorProdutoInformado; o motor parte dele, e não de preço × quantidade cheio.
    /// 2. A aplicação informa também o ICMS, o PIS e a COFINS destacados na nota (2 casas).
    /// 3. Com tudo em 2 casas, a base do IBS/CBS é exata (não há o que arredondar).
    /// 4. O tributo a 2 casas sai de "ValorSemArredondamento" com o arredondamento comum (meio para cima).
    ///    "Valor" usa o arredondamento bancário de sempre e só difere quando o tributo cai exatamente
    ///    em meio centavo (ex.: 0,025).
    ///
    /// Em todos os testes o valor de referência é calculado à parte, a partir dos números da nota.
    /// </summary>
    public class CenariosOitoCasasDecimaisTest
    {
        private const decimal PercentualIbsUf = 0.10m;
        private const decimal PercentualCbs = 0.90m;
        private const decimal PercentualIbsSn = 0.0144m;
        private const decimal PercentualCbsSn = 1.2954m;

        private static decimal D(string valor)
        {
            return decimal.Parse(valor, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Arredondamento da aplicação para a nota: 2 casas, meio para cima
        /// </summary>
        private static decimal Arredonda(decimal valor)
        {
            return Math.Round(valor, 2, MidpointRounding.AwayFromZero);
        }

        /// <summary>
        /// Monta o item como a aplicação faria: vProd da nota e tributos destacados, tudo com 2 casas
        /// </summary>
        private static ProdutoIbsCbs NovoItemComoNaNota(decimal preco, decimal quantidade, decimal frete = 0m, decimal desconto = 0m, decimal acrescimo = 0m)
        {
            var valorProdutoNota = Arredonda(preco * quantidade);
            var valorOperacao = valorProdutoNota + frete + acrescimo - desconto;

            return new ProdutoIbsCbs
            {
                ValorProduto = preco,
                QuantidadeProduto = quantidade,
                Frete = frete,
                Desconto = desconto,
                OutrasDespesas = acrescimo,
                PercentualIbsUF = PercentualIbsUf,
                PercentualCbs = PercentualCbs,
                ValorProdutoInformado = valorProdutoNota,
                ValorIcmsInformado = Arredonda(valorOperacao * 18.00m / 100),
                ValorPisInformado = Arredonda(valorOperacao * 1.65m / 100),
                ValorCofinsInformado = Arredonda(valorOperacao * 7.60m / 100)
            };
        }

        /// <summary>
        /// REGIME NORMAL, SIMPLES E VALOR LÍQUIDO - itens com 8 casas no preço e na quantidade.
        /// ICMS 18%, PIS 1,65% e COFINS 7,60% destacados sobre o vProd da nota. IBS UF 0,10%, CBS 0,90%,
        /// pIBSSN 0,0144 e pCBSSN 1,2954.
        ///
        ///   Preço × quantidade             vProd cheio             Nota     ICMS    PIS   COFINS  Base    IBS   CBS   vCBSSN vIBSSN  vUnComLiq
        ///   3,45678912 × 12,34567891       42,6764085351014592     42,68    7,68   0,70    3,24   31,06  0,03  0,28    0,55   0,01   2,5158600209
        ///   5,89912345 × 37,41398765       220,7097319041253925   220,71   39,73   3,64   16,77  160,57  0,16  1,45    2,86   0,03   4,2917104026
        ///   0,12345678 × 1.234,56789012    152,4157764056090136   152,42   27,44   2,51   11,58  110,89  0,11  1,00    1,97   0,02   0,0898209008
        ///   142,85714286 × 0,37512499      53,5892842867860714     53,59    9,65   0,88    4,07   38,99  0,04  0,35    0,69   0,01   103,9386898751
        ///   0,00123457 × 98.765,43210987   121,9328395198822059   121,93   21,95   2,01    9,27   88,70  0,09  0,80    1,58   0,02   0,0008980875
        ///   1,71870001 × 44,93080001       77,2225664264950001     77,22   13,90   1,27    5,87   56,18  0,06  0,51    1,00   0,01   1,2503672311
        ///   12,70730001 × 1,12410001       14,2842760683140001     14,28    2,57   0,24    1,09   10,38  0,01  0,09    0,18   0,00   9,2340538276
        /// </summary>
        [Theory]
        [InlineData("3.45678912", "12.34567891", "42.68", "7.68", "0.70", "3.24", "31.06", "0.03", "0.28", "0.55", "0.01", "2.5158600209")]
        [InlineData("5.89912345", "37.41398765", "220.71", "39.73", "3.64", "16.77", "160.57", "0.16", "1.45", "2.86", "0.03", "4.2917104026")]
        [InlineData("0.12345678", "1234.56789012", "152.42", "27.44", "2.51", "11.58", "110.89", "0.11", "1.00", "1.97", "0.02", "0.0898209008")]
        [InlineData("142.85714286", "0.37512499", "53.59", "9.65", "0.88", "4.07", "38.99", "0.04", "0.35", "0.69", "0.01", "103.9386898751")]
        [InlineData("0.00123457", "98765.43210987", "121.93", "21.95", "2.01", "9.27", "88.70", "0.09", "0.80", "1.58", "0.02", "0.0008980875")]
        [InlineData("1.71870001", "44.93080001", "77.22", "13.90", "1.27", "5.87", "56.18", "0.06", "0.51", "1.00", "0.01", "1.2503672311")]
        [InlineData("12.70730001", "1.12410001", "14.28", "2.57", "0.24", "1.09", "10.38", "0.01", "0.09", "0.18", "0.00", "9.2340538276")]
        public void ItensComOitoCasas_BatemComANota(string preco, string quantidade, string valorProdutoNota,
            string icms, string pis, string cofins, string baseCalculo, string ibs, string cbs,
            string cbsSimples, string ibsSimples, string valorUnitarioLiquido)
        {
            var item = NovoItemComoNaNota(D(preco), D(quantidade));

            // O que a aplicação destacou na nota
            Assert.Equal(D(valorProdutoNota), item.ValorProdutoInformado);
            Assert.Equal(D(icms), item.ValorIcmsInformado);
            Assert.Equal(D(pis), item.ValorPisInformado);
            Assert.Equal(D(cofins), item.ValorCofinsInformado);

            var facade = new FacadeCalculadoraTributacao(item);

            // Regime normal: a base é exata e o tributo bate no centavo
            var resultadoIbs = facade.CalculaIbs();
            var resultadoCbs = facade.CalculaCbs();
            Assert.Equal(D(baseCalculo), resultadoCbs.BaseCalculoSemArredondamento);
            Assert.Equal(D(baseCalculo), resultadoCbs.BaseCalculo);
            Assert.Equal(D(baseCalculo), resultadoIbs.BaseCalculo);
            Assert.Equal(D(ibs), Arredonda(resultadoIbs.ValorSemArredondamento));
            Assert.Equal(D(cbs), Arredonda(resultadoCbs.ValorSemArredondamento));
            Assert.Equal(D(ibs), resultadoIbs.Valor);
            Assert.Equal(D(cbs), resultadoCbs.Valor);

            // Simples Nacional: o valor da operação é o vProd da nota
            var simples = facade.CalculaIbsCbsSimplesNacional(PercentualIbsSn, PercentualCbsSn);
            Assert.Equal(D(valorProdutoNota), simples.ValorOperacao);
            Assert.Equal(D(cbsSimples), Arredonda(simples.ValorCbs));
            Assert.Equal(D(ibsSimples), Arredonda(simples.ValorIbs));

            // Valor líquido: vProd da nota menos os tributos da nota, e o par fecha na conferência da SEFAZ
            var liquido = facade.CalculaValorLiquido();
            Assert.Equal(D(valorProdutoNota) - D(icms) - D(pis) - D(cofins), liquido.ValorProdutoLiquido);
            Assert.Equal(liquido.ValorProdutoLiquido, liquido.ValorProdutoLiquidoSemArredondamento);
            Assert.Equal(D(valorUnitarioLiquido), liquido.ValorUnitarioLiquido);
            Assert.True(liquido.ConfereComValorUnitario);
        }

        /// <summary>
        /// NOTA COMPLETA COM ITENS DE 8 CASAS, FRETE, DESCONTO E ACRÉSCIMO - totais batendo.
        ///
        /// Como cada item parte de valores de 2 casas, a soma das bases dos itens é exatamente
        /// a base calculada com os totais da nota.
        /// </summary>
        [Fact]
        public void NotaComItensDeOitoCasas_TotaisBatemComASomaDosItens()
        {
            var itens = new[]
            {
                NovoItemComoNaNota(3.45678912m, 12.34567891m, frete: 4.37m),
                NovoItemComoNaNota(5.89912345m, 37.41398765m, desconto: 11.03m),
                NovoItemComoNaNota(0.12345678m, 1234.56789012m, acrescimo: 2.29m),
                NovoItemComoNaNota(142.85714286m, 0.37512499m, frete: 1.11m, desconto: 0.53m, acrescimo: 0.07m)
            };

            var bases = itens.Select(item => new FacadeCalculadoraTributacao(item).CalculaCbs()).ToList();

            // Totais da nota (cada um é a soma dos campos de 2 casas dos itens)
            var totalProdutos = itens.Sum(i => i.ValorProdutoInformado.Value);
            var totalFrete = itens.Sum(i => i.Frete);
            var totalDesconto = itens.Sum(i => i.Desconto);
            var totalAcrescimo = itens.Sum(i => i.OutrasDespesas);
            var totalTributos = itens.Sum(i => i.ValorIcmsInformado.Value + i.ValorPisInformado.Value + i.ValorCofinsInformado.Value);

            Assert.Equal(469.40m, totalProdutos);

            // Base total da nota = fórmula aplicada sobre os totais = soma das bases dos itens
            var baseTotalPelosTotais = totalProdutos + totalFrete + totalAcrescimo - totalDesconto - totalTributos;
            Assert.Equal(baseTotalPelosTotais, bases.Sum(b => b.BaseCalculo));
            Assert.Equal(baseTotalPelosTotais, bases.Sum(b => b.BaseCalculoSemArredondamento));

            // Cada item: tributo do motor = base da nota × alíquota, no centavo
            foreach (var resultado in bases)
                Assert.Equal(Arredonda(resultado.BaseCalculo * PercentualCbs / 100), Arredonda(resultado.ValorSemArredondamento));
        }

        /// <summary>
        /// VARREDURA - 20.000 itens gerados com preço e quantidade de 8 casas, frete, desconto e acréscimo.
        /// Para cada um, o resultado do motor é comparado com a conta feita à parte a partir dos números
        /// da nota. Nenhuma diferença é aceita, nem de 1 centavo, em: base do IBS/CBS, IBS, CBS,
        /// IBS e CBS do Simples, valor líquido (dedução integral) e conferência do unitário líquido.
        /// </summary>
        [Fact]
        public void Varredura_VinteMilItensComOitoCasas_SemDiferencaDeCentavo()
        {
            var diferencas = new List<string>();
            ulong semente = 20261208UL;

            // Gerador determinístico simples (mesmo resultado em qualquer versão do .NET)
            Func<int, int> proximo = limite =>
            {
                semente = semente * 6364136223846793005UL + 1442695040888963407UL;
                return (int)((semente >> 33) % (ulong)limite);
            };

            for (var i = 0; i < 20000; i++)
            {
                // Preço de 0,00000001 a 999,99999999 e quantidade de 0,00000001 a 99,99999999
                var preco = (proximo(1000) * 100000000m + proximo(100000000) + 1) / 100000000m;
                var quantidade = (proximo(100) * 100000000m + proximo(100000000) + 1) / 100000000m;
                var frete = proximo(3) == 0 ? proximo(5000) / 100m : 0m;
                var acrescimo = proximo(4) == 0 ? proximo(2000) / 100m : 0m;
                var valorProdutoNota = Arredonda(preco * quantidade);
                var desconto = proximo(3) == 0 ? Arredonda(valorProdutoNota * proximo(30) / 100) : 0m;

                var item = NovoItemComoNaNota(preco, quantidade, frete, desconto, acrescimo);
                var facade = new FacadeCalculadoraTributacao(item, TipoDesconto.Incondicional);

                // Referência: conta feita só com os números de 2 casas da nota
                var tributos = item.ValorIcmsInformado.Value + item.ValorPisInformado.Value + item.ValorCofinsInformado.Value;
                var valorOperacao = valorProdutoNota + frete + acrescimo - desconto;
                var baseEsperada = Math.Max(0m, valorOperacao - tributos);
                var liquidoEsperado = Math.Max(0m, valorProdutoNota - tributos);

                var ibs = facade.CalculaIbs();
                var cbs = facade.CalculaCbs();
                var simples = facade.CalculaIbsCbsSimplesNacional(PercentualIbsSn, PercentualCbsSn);
                var liquido = facade.CalculaValorLiquido();

                var bate =
                    cbs.BaseCalculoSemArredondamento == baseEsperada &&
                    cbs.BaseCalculo == baseEsperada &&
                    ibs.BaseCalculo == baseEsperada &&
                    Arredonda(ibs.ValorSemArredondamento) == Arredonda(baseEsperada * PercentualIbsUf / 100) &&
                    Arredonda(cbs.ValorSemArredondamento) == Arredonda(baseEsperada * PercentualCbs / 100) &&
                    simples.ValorOperacao == Math.Max(0m, valorOperacao) &&
                    Arredonda(simples.ValorIbs) == Arredonda(Math.Max(0m, valorOperacao) * PercentualIbsSn / 100) &&
                    Arredonda(simples.ValorCbs) == Arredonda(Math.Max(0m, valorOperacao) * PercentualCbsSn / 100) &&
                    liquido.ValorProdutoLiquido == liquidoEsperado &&
                    liquido.ConfereComValorUnitario;

                if (!bate)
                    diferencas.Add(string.Format(CultureInfo.InvariantCulture, "preço {0} × quantidade {1} (frete {2}, desconto {3}, acréscimo {4})",
                        preco, quantidade, frete, desconto, acrescimo));
            }

            Assert.Empty(diferencas);
        }

        /// <summary>
        /// O ÚNICO CASO EM QUE "Valor" DIFERE DO ARREDONDAMENTO COMUM: tributo exatamente em meio centavo.
        ///
        /// Varre as mesmas 20.000 bases e conta quantas vezes "Valor" (bancário) difere de
        /// "ValorSemArredondamento" arredondado meio para cima. Só pode diferir quando o valor cheio
        /// termina exatamente em meio centavo, e a diferença é sempre de 1 centavo para menos.
        /// Para não ter essa diferença, a aplicação usa "ValorSemArredondamento".
        /// </summary>
        [Fact]
        public void Varredura_ValorBancarioSoDifereEmMeioCentavoExato()
        {
            for (var centavos = 1; centavos <= 20000; centavos++)
            {
                var item = new ProdutoIbsCbs
                {
                    ValorProduto = 1m,
                    QuantidadeProduto = 1m,
                    ValorProdutoInformado = centavos / 100m,
                    ValorIcmsInformado = 0m,
                    ValorPisInformado = 0m,
                    ValorCofinsInformado = 0m,
                    PercentualCbs = PercentualCbs
                };

                var cbs = new FacadeCalculadoraTributacao(item).CalculaCbs();
                var comum = Arredonda(cbs.ValorSemArredondamento);

                if (cbs.Valor == comum)
                    continue;

                // Diferença só em meio centavo exato (ex.: base 5,00 × 0,90% = 0,045 -> bancário 0,04; comum 0,05)
                var milesimos = cbs.ValorSemArredondamento * 1000m;
                Assert.Equal(5m, milesimos % 10m);
                Assert.Equal(0.01m, comum - cbs.Valor);
            }
        }
    }
}
