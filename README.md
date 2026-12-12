Sobre o uso? https://github.com/AutomacaoNet/MotorTributarioNet/wiki

[![Nuget count](http://img.shields.io/nuget/v/MotorTributarioNet.svg)](https://www.nuget.org/packages/MotorTributarioNet/)

[![GitHub issues](https://img.shields.io/github/issues/AutomacaoNet/MotorTributarioNet.svg)](https://github.com/AutomacaoNet/MotorTributarioNet/issues)

[![GitHub license](https://img.shields.io/badge/license-GPLv2-blue.svg)](https://raw.githubusercontent.com/AutomacaoNet/MotorTributarioNet/master/LICENSE)

[![executar-testes](https://github.com/AutomacaoNet/MotorTributarioNet/actions/workflows/executar-testes.yml/badge.svg)](https://github.com/AutomacaoNet/MotorTributarioNet/actions/workflows/executar-testes.yml)

[![publicar](https://github.com/AutomacaoNet/MotorTributarioNet/actions/workflows/publicar.yml/badge.svg?branch=master)](https://github.com/AutomacaoNet/MotorTributarioNet/actions/workflows/publicar.yml)


# MotorTributarioNet

# Solução para Cálculos Tributários Do Brasil

Cálculos para NF-e, NFC-e, CT-e, SAT-Fiscal

Cálculos de 

Pis/Cofins 

Icms

Crédito Icms

IcmsSt

Partilha (Difal)

Ipi

IBPT

## Mudanças de comportamento

### Base do IBS/CBS nunca negativa

Quando o desconto e os tributos deduzidos somam mais que o valor do item, a base de cálculo do IBS/CBS
passa a ser **zero**, e IBS UF, IBS municipal e CBS saem zero. Antes o motor devolvia base e tributo
negativos (por exemplo, produto 100,00 com desconto 150,00 e CBS 0,90% resultava em base -50,00 e
CBS -0,45), valores que o schema da NF-e não aceita.

Quem tratava o valor negativo na aplicação pode remover esse tratamento.

### Valor sem arredondamento nos resultados de IBS e CBS

`IResultadoCalculoIbs`, `IResultadoCalculoIbsMunicipal` e `IResultadoCalculoCbs` ganharam as propriedades
`BaseCalculoSemArredondamento` e `ValorSemArredondamento`, com a precisão cheia do cálculo. `BaseCalculo` e
`Valor` continuam iguais (`Math.Round(valor, 2)`, arredondamento bancário); as novas propriedades servem para
a aplicação arredondar pelo critério que preferir.

**Possível quebra de compilação:** quem tiver classe própria implementando uma dessas três interfaces precisa
acrescentar as duas propriedades.
