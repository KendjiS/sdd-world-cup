# Spec Delta

## MODIFIED Requirements

### Requirement: Carga idempotente
A carga inicial SHALL rodar em todo início sem duplicar nem alterar dados oficiais já carregados. Em tabelas já populadas, a carga SHALL apenas:
- inserir complementos de elenco ausentes;
- remover gerados de seleções com 26+ oficiais;
- inserir jogos do mata-mata ausentes;
- gravar vínculos de origem ausentes nas Oitavas.

Com tudo completo, um novo início SHALL NOT alterar nada.

#### Scenario: Segundo início não duplica dados
- **GIVEN** que a carga inicial já foi executada
- **WHEN** a aplicação é iniciada novamente
- **THEN** a quantidade de grupos, seleções, estádios, jogos, jogadores e entradas do ranking permanece a mesma

#### Scenario: Complemento não se repete
- **GIVEN** que os elencos já foram completados
- **WHEN** a aplicação é iniciada novamente
- **THEN** nenhum jogador é inserido ou removido, e o Brasil continua com 27 e as demais seleções com 26

#### Scenario: Vínculos não se repetem
- **GIVEN** que os vínculos das Oitavas já foram gravados
- **WHEN** a aplicação é iniciada novamente
- **THEN** nenhum jogo é inserido ou alterado

#### Scenario: Jogo do mata-mata ausente
- **GIVEN** um banco com os jogos carregados, exceto "Segundafase 3"
- **WHEN** a aplicação é iniciada
- **THEN** "Segundafase 3" é inserido com os dados das fontes
- **AND** os demais jogos, seus resultados e as simulações permanecem inalterados

### Requirement: Jogos do mata-mata
Os 32 jogos do mata-mata SHALL ser carregados: 16 da Segunda Fase, 8 das oitavas, 4 das quartas, 2 semifinais, disputa de 3º lugar e final. Cada um terá data, hora, estádio e rótulo. Os 16 jogos da Segunda Fase SHALL ter as seleções definidas nas fontes. Os demais SHALL usar descrições de vaga. A data, a hora (Brasília), a cidade e o confronto de cada jogo da Segunda Fase e das Oitavas SHALL vir exclusivamente de `copa2026_Jogos_Segunda_fase.txt` e `copa2026_jogos_oitavas.txt`.

#### Scenario: Confronto definido na Segunda Fase
- **WHEN** o jogo "Segundafase 9" é consultado após a carga
- **THEN** ele é Brasil x Japão, em 29/06/2026 às 14:00 (horário de Brasília), em Houston

#### Scenario: Dezesseis jogos na Segunda Fase
- **WHEN** os jogos da Segunda Fase são contados após a carga
- **THEN** há exatamente 16, de "Segundafase 1" a "Segundafase 16", todos com as duas seleções definidas e sem placar

#### Scenario: Oito jogos nas Oitavas
- **WHEN** os jogos das Oitavas são contados após a carga
- **THEN** há exatamente 8, de "Oitavas 1" a "Oitavas 8", nenhum com seleção definida e todos sem placar

#### Scenario: Jogo das Oitavas carregado das fontes
- **WHEN** o jogo "Oitavas 6" é consultado após a carga
- **THEN** ele é "Venc. Segundafase 11" x "Venc. Segundafase 12", em 05/07/2026 às 21:00 (horário de Brasília), no Estádio Azteca, na Cidade do México

#### Scenario: Final com vagas indefinidas
- **WHEN** a final é consultada após a carga
- **THEN** ela não tem seleções definidas
- **AND** suas vagas são descritas como "Venc. Semifinal 1" e "Venc. Semifinal 2"
- **AND** ela é disputada em 19/07/2026 em Nova York/Nova Jersey

## ADDED Requirements

### Requirement: Vínculos das Oitavas com a Segunda Fase
Na inicialização, cada vaga das Oitavas SHALL ficar vinculada ao jogo da Segunda Fase indicado nas fontes, com o tipo vencedor ("Venc. Segundafase N" → vencedor do jogo "Segundafase N"). O vínculo SHALL ser gravado também em bancos já carregados por versões anteriores, sem alterar placares, datas, estádios ou simulações. Uma fonte que referencie um jogo inexistente SHALL interromper a carga com erro.

#### Scenario: Banco novo
- **GIVEN** um banco vazio
- **WHEN** a aplicação é iniciada
- **THEN** as 16 vagas das Oitavas ficam vinculadas aos 16 jogos da Segunda Fase, cada jogo da Segunda Fase alimentando exatamente uma vaga
- **AND** os jogos são gravados na ordem do número do jogo (1 a 104)

#### Scenario: Banco carregado por versão anterior
- **GIVEN** um banco com os 104 jogos já carregados, sem vínculos, e com resultados oficiais gravados na fase de grupos
- **WHEN** a aplicação é iniciada com esta versão
- **THEN** os vínculos das Oitavas são gravados
- **AND** os resultados oficiais e as simulações permanecem inalterados

#### Scenario: Vínculo para jogo inexistente
- **WHEN** os dados de carga referenciam um jogo de origem com rótulo que não existe
- **THEN** a carga é interrompida com um erro que identifica o rótulo não encontrado
