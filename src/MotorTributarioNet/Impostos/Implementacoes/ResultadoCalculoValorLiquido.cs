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

namespace MotorTributarioNet.Impostos.Implementacoes
{
    /// <summary>
    /// Implementação do resultado do cálculo do valor líquido do item - NT 2026.008.
    /// Aqui o arredondamento faz parte da regra, porque a SEFAZ confere vProdLiq contra vUnComLiq × qCom.
    /// </summary>
    public class ResultadoCalculoValorLiquido : IResultadoCalculoValorLiquido
    {
        private const int CasasDecimaisValor = 2;
        private const int CasasDecimaisValorUnitario = 10;
        private const decimal ToleranciaConferencia = 0.01m;

        /// <param name="valorTributosDeduzidos">Total dos tributos deduzidos, com precisão cheia</param>
        /// <param name="valorProdutoLiquido">Valor líquido do item, com precisão cheia</param>
        /// <param name="quantidade">Quantidade comercial do item (qCom), maior que zero</param>
        public ResultadoCalculoValorLiquido(decimal valorTributosDeduzidos, decimal valorProdutoLiquido, decimal quantidade)
        {
            ValorTributosDeduzidos = valorTributosDeduzidos;
            ValorProdutoLiquidoSemArredondamento = valorProdutoLiquido;
            ValorProdutoLiquido = Math.Round(valorProdutoLiquido, CasasDecimaisValor, MidpointRounding.AwayFromZero);

            // O unitário sai sempre do valor cheio, nunca do arredondado a 2 casas
            ValorUnitarioLiquido = Math.Round(valorProdutoLiquido / quantidade, CasasDecimaisValorUnitario, MidpointRounding.AwayFromZero);

            ConfereComValorUnitario = Math.Abs(ValorProdutoLiquido - ValorUnitarioLiquido * quantidade) <= ToleranciaConferencia;
        }

        public decimal ValorTributosDeduzidos { get; }
        public decimal ValorProdutoLiquidoSemArredondamento { get; }
        public decimal ValorProdutoLiquido { get; }
        public decimal ValorUnitarioLiquido { get; }
        public bool ConfereComValorUnitario { get; }
    }
}
