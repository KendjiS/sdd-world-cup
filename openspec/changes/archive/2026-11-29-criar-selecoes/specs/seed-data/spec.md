# Spec Delta

## MODIFIED Requirements

### Requirement: Elencos
Os jogadores de cada seleção SHALL ser carregados com nome e posição.
- A idade e os gols marcados pela seleção SHALL ser carregados quando disponíveis nas fontes e SHALL ficar sem valor quando não houver informação.
- As participações em Copas SHALL ser carregadas quando disponíveis nas fontes e SHALL valer 0 quando não houver informação.

Cada seleção SHALL ter no mínimo 26 jogadores, completados conforme o requisito "Complemento de elencos incompletos".

#### Scenario: Jogador com dados completos
- **WHEN** o elenco da Argentina é consultado após a carga
- **THEN** ele inclui Lionel Messi, Atacante, 38 anos, 20 gols

#### Scenario: Participações em Copas sem informação
- **WHEN** um jogador sem participações informadas nas fontes é consultado
- **THEN** suas participações em Copas são 0

#### Scenario: Mínimo de 26 jogadores por seleção
- **WHEN** os elencos são consultados após a carga
- **THEN** cada uma das 48 seleções tem no mínimo 26 jogadores

### Requirement: Carga idempotente
A carga inicial SHALL poder ser executada em todo início da aplicação sem duplicar nem alterar dados oficiais já carregados. As únicas etapas que modificam tabelas já populadas são as dos requisitos "Complemento de elencos incompletos" e "Remoção de jogadores gerados". Elas SHALL apenas:
- inserir complementos ainda ausentes;
- remover os jogadores gerados das seleções que já têm 26 ou mais jogadores oficiais.

Quando os elencos já estão completos, um novo início SHALL NOT alterar nada.

#### Scenario: Segundo início não duplica dados
- **GIVEN** que a carga inicial já foi executada
- **WHEN** a aplicação é iniciada novamente
- **THEN** a quantidade de grupos, seleções, estádios, jogos, jogadores e entradas do ranking permanece a mesma

#### Scenario: Complemento não se repete
- **GIVEN** que os elencos já foram completados
- **WHEN** a aplicação é iniciada novamente
- **THEN** nenhum jogador é inserido ou removido, e o Brasil continua com 27 e as demais seleções com 26

## ADDED Requirements

### Requirement: Complemento de elencos incompletos
Elencos com menos de 26 jogadores no arquivo principal SHALL ser completados:
1. com todos os convocados de `selecoes_jogadores_convocados.txt` de nome exato ausente, mesmo passando de 26;
2. se ainda faltar, com jogadores gerados, marcados como gerados, até 26.

Quem já está no arquivo principal SHALL manter seus dados, inclusive a posição. Nomes SHALL NOT se repetir na seleção, e jogadores oficiais SHALL NOT ser alterados.

#### Scenario: Elenco completado só com convocados oficiais
- **WHEN** o elenco da Escócia é consultado após a carga
- **THEN** ele tem 26 jogadores e nenhum está marcado como gerado
- **AND** inclui Scott McTominay e John McGinn, Meio-campistas, sem idade nem gols informados

#### Scenario: Jogador com posições diferentes nas duas fontes
- **WHEN** o elenco da Escócia é consultado após a carga
- **THEN** Findlay Curtis aparece uma única vez, como Atacante, que é a posição do arquivo principal

#### Scenario: Convocados oficiais excedem 26
- **WHEN** o elenco do Brasil é consultado após a carga
- **THEN** ele tem 27 jogadores e nenhum está marcado como gerado
- **AND** inclui Ederson como Goleiro e Éderson como Meio-campista, como dois jogadores distintos
- **AND** inclui Roger, que está no arquivo principal das fontes
- **AND** Marquinhos tem as participações em Copas informadas nas fontes

#### Scenario: Elenco completado com jogador gerado
- **WHEN** o elenco da Nova Zelândia é consultado após a carga
- **THEN** ele tem 26 jogadores: os 25 oficiais das fontes e 1 marcado como gerado
- **AND** o jogador gerado tem 0 participações em Copas

#### Scenario: Oficiais e gerado na mesma seleção
- **WHEN** o elenco dos Estados Unidos é consultado após a carga
- **THEN** ele tem 26 jogadores, incluindo Mark McKenzie, que não está marcado como gerado, e exatamente 1 jogador marcado como gerado

#### Scenario: Elenco oficial completo não recebe complementos
- **WHEN** o elenco da Argentina é consultado após a carga
- **THEN** ele tem os 26 jogadores do arquivo principal e nenhum está marcado como gerado

#### Scenario: Banco já populado antes desta mudança
- **GIVEN** um banco em que os elencos do arquivo principal já foram carregados, sem complementos
- **WHEN** a aplicação é iniciada
- **THEN** os elencos com menos de 26 jogadores recebem os complementos oficiais e, se ainda faltar, os gerados
- **AND** os jogadores já existentes permanecem inalterados

### Requirement: Remoção de jogadores gerados
Uma seleção com 26 ou mais jogadores oficiais SHALL NOT ter jogadores gerados. A carga SHALL remover os gerados dessa seleção, mesmo que ela não apareça mais no arquivo de complementos.

#### Scenario: Gerados removidos quando a seleção passa a ter 26 oficiais
- **GIVEN** uma seleção com jogadores gerados, que passa a ter 26 ou mais jogadores oficiais
- **WHEN** a aplicação é iniciada
- **THEN** os jogadores gerados dessa seleção são removidos, mesmo que ela não apareça mais no arquivo de complementos
- **AND** os jogadores oficiais permanecem inalterados
