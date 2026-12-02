# mata-mata-page Specification

## Purpose

Define as páginas Fase2 e Oitavas do PortalCopa26: a consulta dos jogos da Segunda Fase e das Oitavas de Final da Copa 2026, com o confronto atual de cada jogo e o registro dos resultados oficiais.

## Requirements

### Requirement: Página Fase2
A URL `/fase2` SHALL exibir o título "Segunda Fase", o resumo "16 partidas · 28 de junho a 3 de julho de 2026 · horários de Brasília" e os 16 jogos da Segunda Fase. O título da aba do navegador SHALL ser "Segunda Fase — PortalCopa26".

#### Scenario: Abertura da página
- **WHEN** um visitante abre `/fase2`
- **THEN** a página exibe os 16 jogos da Segunda Fase, com as seleções definidas nas fontes oficiais

#### Scenario: Jogo do Brasil
- **WHEN** a página `/fase2` é exibida
- **THEN** o jogo "Segundafase 9" aparece como Brasil x Japão, em 29/06/2026 às 14:00, no NRG Stadium, em Houston

### Requirement: Página Oitavas
A URL `/oitavas` SHALL exibir o título "Oitavas de Final", o resumo "8 partidas · 4 a 7 de julho de 2026 · horários de Brasília" e os 8 jogos das Oitavas de Final. O resumo de cada página SHALL ser calculado a partir dos jogos carregados (quantidade e primeira/última data em Brasília). O título da aba do navegador SHALL ser "Oitavas de Final — PortalCopa26".

#### Scenario: Resumo das Oitavas
- **WHEN** um visitante abre `/oitavas`
- **THEN** o resumo exibido é "8 partidas · 4 a 7 de julho de 2026 · horários de Brasília"

#### Scenario: Abertura sem resultados da Segunda Fase
- **GIVEN** que nenhum jogo da Segunda Fase tem resultado oficial
- **WHEN** um visitante abre `/oitavas`
- **THEN** a página exibe os 8 jogos, cada vaga descrita pelo jogo de origem (ex.: "Venc. Segundafase 1 x Venc. Segundafase 2"), sem bandeira

#### Scenario: Vencedor já definido
- **GIVEN** que o Brasil venceu "Segundafase 9"
- **WHEN** um visitante abre `/oitavas`
- **THEN** o jogo "Oitavas 5" exibe o Brasil, com bandeira e código FIFA, como mandante

### Requirement: Card de jogo eliminatório
Cada jogo SHALL ser exibido em um card no layout de `../prototipo/jogos.html`: jogos agrupados por data (horário de Brasília), cada card com mandante e visitante (bandeira, nome e código FIFA quando definidos), selo de situação ("Agendado" ou "Encerrado"), placar, horário de Brasília, rótulo do jogo, estádio e cidade.

#### Scenario: Jogo sem resultado
- **WHEN** um jogo sem resultado oficial é exibido
- **THEN** o card mostra o selo "Agendado" e o placar "— : —"

#### Scenario: Jogo decidido nos pênaltis
- **GIVEN** que "Segundafase 9" tem Brasil 1 x 1 Japão, com Japão 5 x 4 nos pênaltis
- **WHEN** o card do jogo é exibido
- **THEN** o card mostra o selo "Encerrado", o placar "1 : 1" e a indicação "Pênaltis 4 : 5"
- **AND** o Japão aparece destacado como classificado

#### Scenario: Agrupamento por dia
- **WHEN** a página `/fase2` é exibida
- **THEN** os jogos aparecem agrupados por data em ordem cronológica, com a quantidade de jogos de cada dia

### Requirement: Informar resultado pela página
Cada card com as duas seleções definidas SHALL oferecer a ação "Informar resultado", que abre um editor com os gols de cada lado e, quando os gols forem iguais, os pênaltis de cada lado. O editor SHALL ter as ações Salvar, Limpar e Cancelar. Os erros de validação de "Registro de resultado de jogo eliminatório" e de "Placar de pênaltis possível" SHALL ser exibidos no editor, e nada SHALL ser gravado enquanto houver erro.

#### Scenario: Salvar resultado
- **WHEN** o visitante informa França 2 x 1 Suécia em "Segundafase 2" e salva
- **THEN** o card passa a exibir "2 : 1" com o selo "Encerrado", sem recarregar o navegador

#### Scenario: Campos de pênaltis no empate
- **WHEN** o visitante informa gols iguais para os dois lados no editor
- **THEN** os campos de pênaltis aparecem e são obrigatórios para salvar

#### Scenario: Placar de pênaltis impossível no editor
- **WHEN** o visitante informa França 1 x 1 Suécia com 4 x 0 nos pênaltis e salva
- **THEN** o editor exibe "Placar de pênaltis impossível em uma disputa oficial." e nada é gravado

#### Scenario: Confronto indefinido não é editável
- **GIVEN** que "Segundafase 1" não tem vencedor
- **WHEN** o card de "Oitavas 1" é exibido
- **THEN** a ação "Informar resultado" não está disponível

#### Scenario: Falha ao gravar
- **WHEN** a gravação do resultado falha
- **THEN** a página exibe a mensagem "Não foi possível salvar o resultado. Tente novamente." e mantém o placar anterior

### Requirement: Atualização imediata das Oitavas
Ao salvar ou remover um resultado, a página SHALL recarregar os jogos a partir dos resultados oficiais, sem recarregar o navegador. Ao abrir ou recarregar `/oitavas`, os confrontos SHALL refletir os vencedores atuais da Segunda Fase.

#### Scenario: Oitavas refletem a Segunda Fase
- **GIVEN** que o visitante alterou em `/fase2` o vencedor de "Segundafase 9" para o Japão
- **WHEN** ele navega para `/oitavas`
- **THEN** "Oitavas 5" exibe o Japão como mandante, sem o resultado que estava gravado antes
