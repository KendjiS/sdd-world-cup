# chaveamento-mata-mata Specification

## Purpose

Define como o mata-mata da Copa 2026 é encadeado: como cada vaga de um jogo eliminatório é resolvida a partir do jogo de origem, como o vencedor e o perdedor de um jogo são determinados a partir do resultado oficial, e como o registro de resultados se propaga entre as fases.

## Requirements

### Requirement: Participante resolvido pelo jogo de origem
Uma vaga de jogo eliminatório que referencia um jogo de origem SHALL ser ocupada pelo vencedor (ou pelo perdedor, conforme o tipo da vaga) desse jogo. O participante SHALL ser calculado a cada consulta e SHALL NOT ser gravado no jogo que recebe a vaga. Enquanto o jogo de origem não tiver vencedor, a vaga SHALL ficar indefinida e exibir sua descrição (ex.: "Venc. Segundafase 1").

#### Scenario: Vencedor ocupa a vaga das Oitavas
- **GIVEN** que o resultado oficial Brasil 2 x 0 Japão está gravado no jogo "Segundafase 9"
- **WHEN** o jogo "Oitavas 5" é consultado
- **THEN** o mandante de "Oitavas 5" é o Brasil
- **AND** o visitante continua indefinido, descrito como "Venc. Segundafase 10"

#### Scenario: Jogo de origem sem resultado
- **GIVEN** que o jogo "Segundafase 1" não tem resultado oficial
- **WHEN** o jogo "Oitavas 1" é consultado
- **THEN** o mandante de "Oitavas 1" é indefinido, descrito como "Venc. Segundafase 1"

#### Scenario: Seleção não é copiada para a fase seguinte
- **GIVEN** que o Brasil venceu "Segundafase 9"
- **WHEN** o registro gravado de "Oitavas 5" é lido diretamente
- **THEN** ele não guarda nenhuma seleção, apenas a referência a "Segundafase 9"

### Requirement: Encadeamento entre fases
A resolução de participantes SHALL seguir a referência ao jogo de origem em qualquer profundidade, de modo que uma vaga cujo jogo de origem também tem vagas resolvidas por referência funcione sem regra específica de fase.

#### Scenario: Vaga resolvida em dois níveis
- **GIVEN** um jogo A cujos dois lados têm seleção definida, um jogo B cujo mandante é "Venc. A", e um jogo C cujo mandante é "Venc. B"
- **AND** que A e B têm resultado oficial com vencedor
- **WHEN** C é consultado
- **THEN** o mandante de C é o vencedor de B, que por sua vez enfrentou o vencedor de A

### Requirement: Vencedor de um jogo eliminatório
Um jogo eliminatório com resultado oficial SHALL ter exatamente um vencedor e um perdedor. Os gols informados SHALL incluir a prorrogação. Vence quem marcar mais gols. Com gols iguais, vence quem marcar mais na disputa de pênaltis. Um jogo sem resultado oficial SHALL NOT ter vencedor nem perdedor.

#### Scenario: Vitória no tempo regulamentar ou na prorrogação
- **GIVEN** que "Segundafase 9" tem o resultado oficial Brasil 2 x 1 Japão
- **WHEN** o vencedor de "Segundafase 9" é consultado
- **THEN** o vencedor é o Brasil e o perdedor é o Japão

#### Scenario: Vitória nos pênaltis
- **GIVEN** que "Segundafase 9" tem o resultado oficial Brasil 1 x 1 Japão, com Japão 5 x 4 nos pênaltis
- **WHEN** o vencedor de "Segundafase 9" é consultado
- **THEN** o vencedor é o Japão e o perdedor é o Brasil

#### Scenario: Jogo sem resultado
- **WHEN** o vencedor de um jogo eliminatório sem resultado oficial é consultado
- **THEN** não há vencedor nem perdedor

### Requirement: Registro de resultado de jogo eliminatório
O sistema SHALL permitir gravar, alterar ou remover o resultado oficial de um jogo da Segunda Fase, das Oitavas, das Quartas de Final, das Semifinais, da disputa do terceiro lugar ou da final, com gols de 0 a 30 para os dois lados. Com gols iguais, os pênaltis (0 a 30 para os dois lados, diferentes entre si) SHALL ser obrigatórios; com gols diferentes, SHALL NOT haver pênaltis. Resultado com seleção indefinida SHALL ser rejeitado. As mensagens de erro terminam com ponto final.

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

#### Scenario: Resultado do terceiro lugar e da final
- **GIVEN** que as duas semifinais têm resultado oficial, e o terceiro lugar e a final têm as duas vagas definidas
- **WHEN** se grava um resultado no terceiro lugar e outro na final
- **THEN** os dois resultados são gravados com as mesmas regras de gols e pênaltis das demais fases

#### Scenario: Vitória na prorrogação na final
- **GIVEN** que a final é Alemanha x Brasil, empatada em 1 x 1 no tempo regulamentar, e a Alemanha marcou mais um gol na prorrogação
- **WHEN** se grava Alemanha 2 x 1 Brasil na final, sem pênaltis
- **THEN** o resultado é gravado e a Alemanha é a vencedora

#### Scenario: Terceiro lugar com confronto indefinido
- **GIVEN** que "Semifinal 2" ainda não tem resultado
- **WHEN** se tenta gravar um resultado no terceiro lugar ou na final
- **THEN** nada é gravado e o erro "O confronto ainda não está definido." é retornado

#### Scenario: Jogo fora das fases liberadas
- **WHEN** se tenta gravar um resultado em um jogo da fase de grupos por este registro
- **THEN** nada é gravado e a operação é rejeitada

#### Scenario: Vitória na prorrogação em uma quarta de final
- **GIVEN** que "Quartas 1" é Brasil x Alemanha, empatado em 1 x 1 no tempo regulamentar, e o Brasil marcou mais um gol na prorrogação
- **WHEN** se grava Brasil 2 x 1 Alemanha em "Quartas 1", sem pênaltis
- **THEN** o resultado é gravado e o Brasil é o vencedor

### Requirement: Placar de pênaltis possível
O placar dos pênaltis de um jogo eliminatório SHALL ser possível no formato oficial da disputa (`docs/RegrasCopa2026.md`, "Pênaltis"): até 5 cobranças alternadas por seleção, com fim antecipado quando uma não pode mais alcançar a outra, e morte súbita depois. Sendo V os pênaltis do vencedor e P os do perdedor: com V até 4, V − P SHALL ser no máximo 3; com V = 5, P SHALL ser 3 ou 4; com V a partir de 6, V − P SHALL ser 1.

#### Scenario: Placar de pênaltis impossível é rejeitado
- **WHEN** se tenta gravar França 1 x 1 Suécia com 4 x 0, 5 x 2 ou 7 x 5 nos pênaltis
- **THEN** nada é gravado e o erro "Placar de pênaltis impossível em uma disputa oficial." é retornado

#### Scenario: Placares de pênaltis possíveis são aceitos
- **WHEN** se grava França 1 x 1 Suécia com 3 x 0, 4 x 1, 5 x 3, 5 x 4 ou 8 x 7 nos pênaltis (em qualquer um dos lados)
- **THEN** o resultado é gravado e a seleção com mais pênaltis é a vencedora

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

#### Scenario: Vencedor de semifinal alterado limpa a final e o terceiro lugar
- **GIVEN** que "Semifinal 1" tem Alemanha 2 x 1 Espanha, "Semifinal 2" tem resultado gravado, e a final e o terceiro lugar têm resultados gravados
- **WHEN** o resultado de "Semifinal 1" é alterado para Alemanha 1 x 2 Espanha
- **THEN** a Espanha passa a ocupar a vaga "Venc. Semifinal 1" da final e a Alemanha, a vaga "Perd. Semifinal 1" do terceiro lugar
- **AND** os resultados da final e do terceiro lugar são removidos

#### Scenario: Placar de semifinal alterado sem mudar o vencedor
- **GIVEN** que "Semifinal 1" tem Alemanha 2 x 1 Espanha, e a final e o terceiro lugar têm resultados gravados
- **WHEN** o resultado de "Semifinal 1" é alterado para Alemanha 3 x 1 Espanha
- **THEN** os resultados da final e do terceiro lugar são mantidos

#### Scenario: Resultado de semifinal removido
- **GIVEN** que "Semifinal 1" e a final têm resultados gravados
- **WHEN** o resultado de "Semifinal 1" é removido
- **THEN** as vagas da final e do terceiro lugar que dependem de "Semifinal 1" voltam a "Venc. Semifinal 1" e "Perd. Semifinal 1"
- **AND** os resultados da final e do terceiro lugar são removidos

#### Scenario: Cascata das Quartas até a final
- **GIVEN** que a Alemanha venceu "Quartas 1" e "Semifinal 1", e a final e o terceiro lugar têm resultados gravados
- **WHEN** o resultado de "Quartas 1" é alterado e a Alemanha deixa de ser a vencedora
- **THEN** os resultados de "Semifinal 1", da final e do terceiro lugar são removidos
- **AND** a final volta a exibir "Venc. Semifinal 1" e o terceiro lugar, "Perd. Semifinal 1"

#### Scenario: Falha na gravação não deixa estado parcial
- **WHEN** a gravação de um resultado falha depois de iniciada
- **THEN** nem o resultado do jogo nem os resultados dos jogos dependentes são alterados

### Requirement: Resultados oficiais isolados das simulações
O registro de resultados do mata-mata SHALL alterar apenas resultados oficiais e SHALL NOT criar, alterar ou remover simulações nem resultados simulados.

#### Scenario: Simulação preservada
- **GIVEN** que existe uma simulação gravada
- **WHEN** um resultado oficial da Segunda Fase é gravado
- **THEN** a simulação e seus resultados simulados permanecem inalterados

### Requirement: Vaga de perdedor
Complementa "Participante resolvido pelo jogo de origem" para a disputa do terceiro lugar: a vaga do tipo perdedor SHALL ser ocupada pela seleção derrotada no jogo de origem, inclusive quando a derrota vier nos pênaltis, e SHALL exibir sua descrição (ex.: "Perd. Semifinal 1") enquanto o jogo de origem não tiver vencedor.

#### Scenario: Perdedor nos pênaltis vai ao terceiro lugar
- **GIVEN** que "Semifinal 1" tem Alemanha 1 x 1 Espanha, com Espanha 5 x 4 nos pênaltis
- **WHEN** o terceiro lugar e a final são consultados
- **THEN** o mandante do terceiro lugar é a Alemanha e o mandante da final é a Espanha

#### Scenario: Semifinal sem resultado
- **GIVEN** que "Semifinal 2" não tem resultado oficial
- **WHEN** o terceiro lugar é consultado
- **THEN** o visitante do terceiro lugar é indefinido, descrito como "Perd. Semifinal 2"

### Requirement: Campeão do mundo
O vencedor da final SHALL ser o campeão da Copa do Mundo FIFA 2026, calculado a cada consulta a partir do resultado oficial da final e nunca gravado. Sem vencedor na final, não SHALL haver campeão.

#### Scenario: Campeão nos pênaltis
- **GIVEN** que a final é Alemanha 2 x 2 Brasil, com Alemanha 5 x 3 nos pênaltis
- **WHEN** o campeão é consultado
- **THEN** o campeão é a Alemanha

#### Scenario: Final sem resultado
- **WHEN** o campeão é consultado e a final não tem resultado oficial
- **THEN** não há campeão
