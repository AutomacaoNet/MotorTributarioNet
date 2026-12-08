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
using MotorTributarioNet.Impostos.Implementacoes;

namespace MotorTributarioNet.Impostos.Tributacoes
{
    /// <summary>
    /// Calcula as alíquotas de IBS e CBS do Simples Nacional (pIBSSN e pCBSSN - NT 2026.005)
    /// a partir do faturamento dos últimos 12 meses (RBT12).
    /// As tabelas dos Anexos da LC 123 (faixas, alíquotas nominais, parcelas a deduzir e repartição)
    /// não fazem parte do motor: quem chama informa os valores da faixa em que a empresa está.
    /// </summary>
    public class CalculoAliquotasSimplesNacional
    {
        /// <summary>
        /// Casas decimais aceitas pelo schema da NF-e em pIBSSN e pCBSSN
        /// </summary>
        private const int CasasDecimaisAliquota = 4;

        private readonly decimal _receitaBrutaDozeMeses;
        private readonly decimal _percentualAliquotaNominal;
        private readonly decimal _valorParcelaADeduzir;
        private readonly decimal _percentualReparticaoIbs;
        private readonly decimal _percentualReparticaoCbs;

        /// <param name="receitaBrutaDozeMeses">Receita bruta acumulada nos últimos 12 meses (RBT12)</param>
        /// <param name="percentualAliquotaNominal">Alíquota nominal da faixa, em percentual (ex.: 10,70)</param>
        /// <param name="valorParcelaADeduzir">Parcela a deduzir da faixa, em reais</param>
        /// <param name="percentualReparticaoIbs">Fatia do DAS que cabe ao IBS na faixa, em percentual (ex.: 0,17)</param>
        /// <param name="percentualReparticaoCbs">Fatia do DAS que cabe à CBS na faixa, em percentual (ex.: 15,33)</param>
        public CalculoAliquotasSimplesNacional(decimal receitaBrutaDozeMeses, decimal percentualAliquotaNominal,
            decimal valorParcelaADeduzir, decimal percentualReparticaoIbs, decimal percentualReparticaoCbs)
        {
            _receitaBrutaDozeMeses = receitaBrutaDozeMeses;
            _percentualAliquotaNominal = percentualAliquotaNominal;
            _valorParcelaADeduzir = valorParcelaADeduzir;
            _percentualReparticaoIbs = percentualReparticaoIbs;
            _percentualReparticaoCbs = percentualReparticaoCbs;
        }

        /// <summary>
        /// Calcula a alíquota efetiva (precisão cheia) e as alíquotas pIBSSN e pCBSSN (4 casas, meio para cima)
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">RBT12 zero ou negativo</exception>
        /// <exception cref="ArgumentException">Alíquota efetiva negativa: os parâmetros não são da mesma faixa</exception>
        public IResultadoCalculoAliquotasSimplesNacional Calcula()
        {
            if (_receitaBrutaDozeMeses <= 0m)
                throw new ArgumentOutOfRangeException("receitaBrutaDozeMeses", _receitaBrutaDozeMeses,
                    "A receita bruta dos últimos 12 meses (RBT12) deve ser maior que zero.");

            // alíquota efetiva = (RBT12 × alíquota nominal − parcela a deduzir) ÷ RBT12
            var valorDevido = _receitaBrutaDozeMeses * _percentualAliquotaNominal / 100 - _valorParcelaADeduzir;
            var percentualAliquotaEfetiva = valorDevido / _receitaBrutaDozeMeses * 100;

            if (percentualAliquotaEfetiva < 0m)
                throw new ArgumentException(
                    "A alíquota efetiva ficou negativa: a parcela a deduzir é maior que RBT12 × alíquota nominal. " +
                    "Verifique se a alíquota nominal e a parcela a deduzir são da faixa correspondente ao RBT12 informado.");

            // pIBSSN = alíquota efetiva × repartição do IBS; pCBSSN = alíquota efetiva × repartição da CBS
            var percentualIbs = ArredondaAliquota(percentualAliquotaEfetiva * _percentualReparticaoIbs / 100);
            var percentualCbs = ArredondaAliquota(percentualAliquotaEfetiva * _percentualReparticaoCbs / 100);

            return new ResultadoCalculoAliquotasSimplesNacional(percentualAliquotaEfetiva, percentualIbs, percentualCbs);
        }

        /// <summary>
        /// Aqui o arredondamento faz parte da regra: a alíquota do XML deve ser a mesma usada no cálculo do item
        /// </summary>
        private static decimal ArredondaAliquota(decimal percentual)
        {
            return Math.Round(percentual, CasasDecimaisAliquota, MidpointRounding.AwayFromZero);
        }
    }
}
