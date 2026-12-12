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

namespace MotorTributarioNet.Impostos
{
    /// <summary>
    /// Interface para resultado do cálculo do valor líquido do item (preço sem tributos) - NT 2026.008
    /// </summary>
    public interface IResultadoCalculoValorLiquido
    {
        /// <summary>
        /// Total dos tributos deduzidos do valor do produto, sem arredondamento.
        /// No critério do rateio, é a parcela dos tributos atribuída ao valor do produto.
        /// </summary>
        decimal ValorTributosDeduzidos { get; }

        /// <summary>
        /// Valor líquido do item com precisão cheia, nunca negativo
        /// </summary>
        decimal ValorProdutoLiquidoSemArredondamento { get; }

        /// <summary>
        /// Valor líquido do item (vProdLiq), arredondado a 2 casas, meio para cima
        /// </summary>
        decimal ValorProdutoLiquido { get; }

        /// <summary>
        /// Valor unitário líquido (vUnComLiq): valor líquido cheio dividido pela quantidade, arredondado a 10 casas
        /// </summary>
        decimal ValorUnitarioLiquido { get; }

        /// <summary>
        /// Indica se o par fecha na conferência da SEFAZ (rejeição 1279):
        /// |vProdLiq − vUnComLiq × qCom| ≤ 0,01. Quando falso, não informe os campos na nota.
        /// </summary>
        bool ConfereComValorUnitario { get; }
    }
}
