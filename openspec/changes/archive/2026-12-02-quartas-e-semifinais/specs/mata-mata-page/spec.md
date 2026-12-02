# Spec Delta

## ADDED Requirements

### Requirement: Página Quartas
A URL `/quartas` SHALL exibir o título "Quartas de Final", o resumo "4 partidas · 9 a 11 de julho de 2026 · horários de Brasília" e os 4 jogos das Quartas de Final ("Quartas 1" a "Quartas 4"). O título da aba do navegador SHALL ser "Quartas de Final — PortalCopa26". O resumo SHALL ser calculado a partir dos jogos carregados, como nas demais fases do mata-mata.

#### Scenario: Resumo das Quartas
- **WHEN** um visitante abre `/quartas`
- **THEN** o resumo exibido é "4 partidas · 9 a 11 de julho de 2026 · horários de Brasília"
- **AND** "Quartas 4" aparece no dia 11/07, às 22:00 (horário de Brasília), em Kansas City

#### Scenario: Abertura sem vencedores das Oitavas
- **GIVEN** que nenhum jogo das Oitavas tem resultado oficial
- **WHEN** um visitante abre `/quartas`
- **THEN** a página exibe os 4 jogos com as vagas descritas pelas Oitavas, sem bandeira: "Venc. Oitavas 1 x Venc. Oitavas 2", "Venc. Oitavas 3 x Venc. Oitavas 4", "Venc. Oitavas 5 x Venc. Oitavas 6" e "Venc. Oitavas 7 x Venc. Oitavas 8"

#### Scenario: Apenas um vencedor conhecido
- **GIVEN** que o Brasil venceu "Oitavas 1" e "Oitavas 2" não tem resultado
- **WHEN** um visitante abre `/quartas`
- **THEN** "Quartas 1" exibe "Brasil x Venc. Oitavas 2", com bandeira e código FIFA apenas do Brasil

#### Scenario: Ambos os vencedores conhecidos
- **GIVEN** que o Brasil venceu "Oitavas 1" e a Alemanha venceu "Oitavas 2"
- **WHEN** um visitante abre `/quartas`
- **THEN** "Quartas 1" exibe Brasil x Alemanha, com bandeira e código FIFA das duas seleções

#### Scenario: Jogo das Quartas sem resultado
- **WHEN** a página `/quartas` é exibida e nenhum resultado foi gravado
- **THEN** cada card mostra o selo "Agendado" e o placar "— : —"

### Requirement: Página Semifinais
A URL `/semifinais` SHALL exibir o título "Semifinais", o resumo "2 partidas · 14 a 15 de julho de 2026 · horários de Brasília" e os 2 jogos das Semifinais ("Semifinal 1" e "Semifinal 2"). O título da aba do navegador SHALL ser "Semifinais — PortalCopa26".

#### Scenario: Resumo das Semifinais
- **WHEN** um visitante abre `/semifinais`
- **THEN** o resumo exibido é "2 partidas · 14 a 15 de julho de 2026 · horários de Brasília"

#### Scenario: Abertura sem vencedores das Quartas
- **GIVEN** que nenhum jogo das Quartas tem resultado oficial
- **WHEN** um visitante abre `/semifinais`
- **THEN** a página exibe "Venc. Quartas 1 x Venc. Quartas 2" e "Venc. Quartas 3 x Venc. Quartas 4", sem bandeira

#### Scenario: Vencedor das Quartas alimenta a Semifinal
- **GIVEN** que o Brasil venceu "Quartas 1" e a Argentina venceu "Quartas 2"
- **WHEN** um visitante abre `/semifinais`
- **THEN** "Semifinal 1" exibe Brasil x Argentina, com bandeira e código FIFA das duas seleções
- **AND** "Semifinal 2" continua exibindo "Venc. Quartas 3 x Venc. Quartas 4"

#### Scenario: Vencedor de uma semifinal
- **GIVEN** que "Semifinal 1" foi decidida nos pênaltis, com Brasil 1 x 1 Argentina e Brasil 4 x 5 nos pênaltis
- **WHEN** a página `/semifinais` é exibida
- **THEN** o card mostra o selo "Encerrado", o placar "1 : 1" e a indicação "Pênaltis 4 : 5"

### Requirement: Registro de resultado nas Quartas e Semifinais
Os jogos das Quartas de Final e das Semifinais SHALL oferecer a ação "Informar resultado" quando as duas seleções estiverem definidas, com o mesmo editor e as mesmas validações das Oitavas. Ao salvar ou remover um resultado, a página SHALL recarregar os jogos a partir dos resultados oficiais, sem recarregar o navegador.

#### Scenario: Informar resultado de uma quarta de final
- **GIVEN** que o Brasil e a Alemanha estão definidos em "Quartas 1"
- **WHEN** o visitante informa Brasil 2 x 1 Alemanha e salva
- **THEN** o card passa a exibir "2 : 1" com o selo "Encerrado"
- **AND** a página `/semifinais` passa a exibir o Brasil como vaga de "Semifinal 1"

#### Scenario: Confronto indefinido não é editável
- **GIVEN** que "Quartas 2" tem uma vaga sem vencedor
- **WHEN** o card de "Quartas 2" é exibido
- **THEN** a ação "Informar resultado" não está disponível

#### Scenario: Remover resultado de quarta de final
- **GIVEN** que "Quartas 1" tem Brasil 2 x 1 Alemanha gravado, a Argentina venceu "Quartas 2", e "Semifinal 1" é Brasil x Argentina
- **WHEN** o resultado de "Quartas 1" é removido
- **THEN** o card de "Quartas 1" continua exibindo Brasil x Alemanha, com o placar "— : —" e o selo "Agendado"
- **AND** em `/semifinais`, "Semifinal 1" passa a exibir "Venc. Quartas 1 x Argentina", com bandeira apenas da Argentina
