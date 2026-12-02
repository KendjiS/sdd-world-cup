# Spec Delta

## MODIFIED Requirements

### Requirement: Registro de resultado de jogo eliminatório
O sistema SHALL permitir gravar, alterar ou remover o resultado oficial de um jogo da Segunda Fase, das Oitavas, das Quartas de Final ou das Semifinais, com gols de 0 a 30 para os dois lados. Com gols iguais, os pênaltis (0 a 30 para os dois lados, diferentes entre si) SHALL ser obrigatórios; com gols diferentes, SHALL NOT haver pênaltis. Resultado com seleção indefinida SHALL ser rejeitado. As mensagens de erro terminam com ponto final.

#### Scenario: Resultado com vencedor nos gols
- **WHEN** o resultado França 2 x 1 Suécia é gravado em "Segundafase 2"
- **THEN** o resultado é gravado sem pênaltis e a França é a vencedora

#### Scenario: Empate sem pênaltis é rejeitado
- **WHEN** se tenta gravar França 1 x 1 Suécia em "Segundafase 2" sem informar pênaltis
- **THEN** nada é gravado e o erro "Em caso de empate, informe os pênaltis." é retornado

#### Scenario: Pênaltis empatados são rejeitados
- **WHEN** se tenta gravar França 1 x 1 Suécia com 4 x 4 nos pênaltis
- **THEN** nada é gravado e o erro "Os pênaltis não podem terminar empatados." é retornado

#### Scenario: Pênaltis sem empate são rejeitados
- **WHEN** se tenta gravar França 2 x 1 Suécia com pênaltis informados
- **THEN** nada é gravado e o erro "Pênaltis só valem com empate no placar." é retornado

#### Scenario: Valor fora da faixa
- **WHEN** se tenta gravar 31 gols ou um valor negativo em qualquer campo
- **THEN** nada é gravado e o erro "Informe de 0 a 30." é retornado

#### Scenario: Gols de um lado só
- **WHEN** se tenta gravar apenas os gols da França em "Segundafase 2"
- **THEN** nada é gravado e o erro "Informe os gols das duas seleções." é retornado

#### Scenario: Pênaltis de um lado só
- **WHEN** se tenta gravar França 1 x 1 Suécia com pênaltis informados só para a França
- **THEN** nada é gravado e o erro "Informe os pênaltis das duas seleções." é retornado

#### Scenario: Confronto indefinido
- **GIVEN** que "Segundafase 1" ainda não tem vencedor
- **WHEN** se tenta gravar um resultado em "Oitavas 1"
- **THEN** nada é gravado e o erro "O confronto ainda não está definido." é retornado

#### Scenario: Remover resultado
- **GIVEN** que "Segundafase 2" tem resultado gravado
- **WHEN** o resultado é removido (gols e pênaltis vazios)
- **THEN** o jogo fica sem resultado e sem vencedor

#### Scenario: Resultado de uma semifinal
- **GIVEN** que "Quartas 1" tem resultado oficial com vencedor, e "Semifinal 1" tem as duas vagas definidas
- **WHEN** se grava um resultado em "Semifinal 1"
- **THEN** o resultado é gravado com as mesmas regras de gols e pênaltis das demais fases

#### Scenario: Jogo fora das fases liberadas
- **WHEN** se tenta gravar um resultado em um jogo da fase de grupos, na disputa do terceiro lugar ou na final por este registro
- **THEN** nada é gravado e a operação é rejeitada

#### Scenario: Vitória na prorrogação em uma quarta de final
- **GIVEN** que "Quartas 1" é Brasil x Alemanha, empatado em 1 x 1 no tempo regulamentar, e o Brasil marcou mais um gol na prorrogação
- **WHEN** se grava Brasil 2 x 1 Alemanha em "Quartas 1", sem pênaltis
- **THEN** o resultado é gravado e o Brasil é o vencedor

### Requirement: Propagação de mudança de vencedor
Quando a gravação ou a remoção de um resultado mudar o vencedor de um jogo, ou deixá-lo sem vencedor, os resultados oficiais dos jogos que dependem dele SHALL ser removidos na mesma operação, de forma transitiva, porque o confronto deixou de ser o mesmo. Se o vencedor não mudar, os jogos dependentes SHALL ficar intactos.

#### Scenario: Vencedor alterado limpa as Oitavas
- **GIVEN** que "Segundafase 9" tem Brasil 2 x 0 Japão e "Oitavas 5" tem resultado gravado
- **WHEN** o resultado de "Segundafase 9" é alterado para Brasil 0 x 1 Japão
- **THEN** o mandante de "Oitavas 5" passa a ser o Japão
- **AND** o resultado de "Oitavas 5" é removido

#### Scenario: Placar alterado sem mudar o vencedor
- **GIVEN** que "Segundafase 9" tem Brasil 2 x 0 Japão e "Oitavas 5" tem resultado gravado
- **WHEN** o resultado de "Segundafase 9" é alterado para Brasil 3 x 1 Japão
- **THEN** o resultado de "Oitavas 5" é mantido

#### Scenario: Resultado de origem removido
- **GIVEN** que "Segundafase 9" e "Oitavas 5" têm resultados gravados
- **WHEN** o resultado de "Segundafase 9" é removido
- **THEN** o mandante de "Oitavas 5" volta a "Venc. Segundafase 9"
- **AND** o resultado de "Oitavas 5" é removido

#### Scenario: Cascata em três níveis
- **GIVEN** que o Brasil venceu "Oitavas 1" e "Quartas 1", e "Semifinal 1" tem resultado gravado
- **WHEN** o resultado de "Oitavas 1" é alterado e o Brasil deixa de ser o vencedor
- **THEN** o mandante de "Quartas 1" passa a ser o novo vencedor de "Oitavas 1" e o resultado de "Quartas 1" é removido
- **AND** o mandante de "Semifinal 1" volta a "Venc. Quartas 1" e o resultado de "Semifinal 1" é removido

#### Scenario: Placar de uma quarta alterado sem mudar o vencedor
- **GIVEN** que "Quartas 1" tem Brasil 2 x 1 Alemanha e "Semifinal 1" tem resultado gravado
- **WHEN** o resultado de "Quartas 1" é alterado para Brasil 3 x 0 Alemanha
- **THEN** o resultado de "Semifinal 1" é mantido

#### Scenario: Falha na gravação não deixa estado parcial
- **WHEN** a gravação de um resultado falha depois de iniciada
- **THEN** nem o resultado do jogo nem os resultados dos jogos dependentes são alterados
