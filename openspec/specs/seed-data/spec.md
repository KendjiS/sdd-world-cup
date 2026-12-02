# seed-data Specification

## Purpose

Define a carga inicial dos dados oficiais da Copa do Mundo 2026: grupos, seleções, estádios, jogos, elencos e ranking FIFA. Ela garante que a aplicação tenha um conjunto de dados completo e consistente desde o primeiro início, sem cadastro manual e sem integração com APIs externas.

## Requirements

### Requirement: Carga automática dos dados oficiais
Na inicialização, a aplicação SHALL popular o banco com os dados oficiais da Copa 2026 sempre que eles ainda não estiverem presentes. A carga SHALL usar apenas dados distribuídos com a aplicação, sem chamadas a serviços externos.

#### Scenario: Primeiro início com banco vazio
- **GIVEN** um banco recém-criado sem dados
- **WHEN** a aplicação é iniciada
- **THEN** o banco passa a conter 12 grupos (A a L), 48 seleções, 16 estádios, 104 jogos, os elencos das 48 seleções e as 98 entradas do ranking FIFA

#### Scenario: Funciona sem acesso à internet
- **WHEN** a aplicação é iniciada sem conexão de rede em um banco vazio
- **THEN** a carga inicial é concluída com sucesso

### Requirement: Carga idempotente
A carga inicial SHALL rodar em todo início sem duplicar nem alterar dados oficiais já carregados. Em tabelas já populadas, a carga SHALL apenas:
- inserir complementos de elenco ausentes;
- remover gerados de seleções com 26+ oficiais;
- inserir jogos do mata-mata ausentes;
- gravar vínculos de origem ausentes nas Oitavas, nas Quartas, nas Semifinais, na disputa do terceiro lugar e na final.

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

### Requirement: Simulações preservadas pela carga
A carga inicial SHALL NOT criar, alterar ou excluir simulações nem resultados simulados.

#### Scenario: Simulações intactas após reinício
- **GIVEN** que existem simulações gravadas
- **WHEN** a aplicação é reiniciada e a carga inicial é avaliada
- **THEN** todas as simulações e seus resultados simulados permanecem inalterados

### Requirement: Seleções e grupos
Cada uma das 48 seleções SHALL ser carregada com código FIFA, nome em português, técnico e grupo conforme o sorteio oficial. A primeira seleção de cada grupo SHALL ser marcada como cabeça de chave.

#### Scenario: Composição de um grupo
- **WHEN** o grupo C é consultado após a carga
- **THEN** ele contém Brasil (BRA, cabeça de chave), Marrocos (MAR), Haiti (HAI) e Escócia (SCO)

#### Scenario: Técnico carregado
- **WHEN** a seleção do Brasil é consultada após a carga
- **THEN** seu técnico é Carlo Ancelotti

#### Scenario: Doze cabeças de chave
- **WHEN** as seleções cabeças de chave são contadas após a carga
- **THEN** há exatamente 12, uma por grupo

### Requirement: Estádios
Os 16 estádios das cidades-sede SHALL ser carregados com nome, cidade, país-sede e capacidade.

#### Scenario: Estádio do jogo de abertura
- **WHEN** o estádio da Cidade do México é consultado após a carga
- **THEN** ele é o Estádio Azteca, no México, com capacidade de 87.523 lugares

### Requirement: Jogos da fase de grupos
Os 72 jogos da fase de grupos SHALL ser carregados com grupo, seleções mandante e visitante, data e hora, e estádio, sem placar.

#### Scenario: Jogo de abertura
- **WHEN** o jogo número 1 é consultado após a carga
- **THEN** ele é México x África do Sul, pelo grupo A, em 11/06/2026 às 16:00 (horário de Brasília), no Estádio Azteca

#### Scenario: Seis jogos por grupo
- **WHEN** os jogos de qualquer grupo são contados após a carga
- **THEN** há exatamente 6 jogos, cobrindo todos os confrontos entre as 4 seleções do grupo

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

### Requirement: Ranking FIFA
As 98 entradas do ranking FIFA das fontes SHALL ser carregadas com posição, nome e pontuação. Entradas de seleções participantes SHALL ficar vinculadas à seleção correspondente.

#### Scenario: Líder do ranking
- **WHEN** a primeira posição do ranking é consultada após a carga
- **THEN** ela é Argentina, com 1877,72 pontos, vinculada à seleção ARG

#### Scenario: Seleção não classificada no ranking
- **WHEN** a entrada da Itália é consultada após a carga
- **THEN** ela está na 12ª posição e não está vinculada a nenhuma seleção participante

#### Scenario: Participantes presentes no ranking vinculadas
- **WHEN** as entradas do ranking vinculadas a seleções são contadas após a carga
- **THEN** cada seleção participante que aparece nas fontes do ranking está vinculada a exatamente uma entrada
- **AND** nenhuma seleção participante está vinculada a mais de uma entrada

#### Scenario: Participante ausente das fontes do ranking
- **GIVEN** uma seleção participante que não aparece nas fontes do ranking (ex.: Curaçao)
- **WHEN** sua posição no ranking é consultada após a carga
- **THEN** nenhuma entrada do ranking é retornada para ela e nenhum valor é inventado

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

### Requirement: Vínculos das Quartas e das Semifinais com a fase anterior
Na inicialização, cada vaga das Quartas de Final SHALL ficar vinculada ao vencedor do jogo das Oitavas indicado nas fontes ("Venc. Oitavas N" → vencedor de "Oitavas N"), e cada vaga das Semifinais, ao vencedor do jogo das Quartas indicado nas fontes ("Venc. Quartas N" → vencedor de "Quartas N"). O vínculo SHALL ser gravado também em bancos já carregados, sem alterar placares, datas, estádios ou simulações.

#### Scenario: Banco novo
- **GIVEN** um banco vazio
- **WHEN** a aplicação é iniciada
- **THEN** as 8 vagas dos 4 jogos das Quartas ficam vinculadas aos 8 jogos das Oitavas, cada jogo das Oitavas alimentando exatamente uma vaga ("Quartas N" recebe os vencedores de "Oitavas 2N−1" e "Oitavas 2N")
- **AND** as 4 vagas dos 2 jogos das Semifinais ficam vinculadas aos 4 jogos das Quartas, cada jogo das Quartas alimentando exatamente uma vaga ("Semifinal 1" ← "Quartas 1" e "Quartas 2"; "Semifinal 2" ← "Quartas 3" e "Quartas 4")

#### Scenario: Banco carregado por versão anterior
- **GIVEN** um banco com os 104 jogos já carregados, sem vínculos nas Quartas e nas Semifinais, e com resultados oficiais gravados nas Oitavas
- **WHEN** a aplicação é iniciada com esta versão
- **THEN** os vínculos das Quartas e das Semifinais são gravados
- **AND** os resultados oficiais, as datas e as simulações permanecem inalterados

#### Scenario: Vínculo para jogo inexistente
- **WHEN** os dados de carga referenciam um jogo de origem com rótulo que não existe, como "Quartas 9"
- **THEN** a carga é interrompida com um erro que identifica o rótulo não encontrado

### Requirement: Quartas e Semifinais sem seleção gravada e sem duplicação
Os jogos das Quartas e das Semifinais SHALL ser garantidos sem duplicação, como nas demais fases. Nenhuma seleção SHALL ser gravada nesses jogos. Uma inicialização seguinte SHALL NOT regravar vínculos já existentes.

#### Scenario: Segundo início não altera nada
- **GIVEN** que os vínculos das Quartas e das Semifinais já foram gravados
- **WHEN** a aplicação é iniciada novamente
- **THEN** nenhum jogo é inserido, duplicado ou alterado

#### Scenario: Jogos sem seleção gravada
- **WHEN** os jogos das Quartas e das Semifinais são consultados após a carga
- **THEN** nenhum deles tem seleção gravada

### Requirement: Vínculos do terceiro lugar e da final com as Semifinais
Na inicialização, as vagas da disputa do terceiro lugar SHALL ficar vinculadas aos perdedores das Semifinais ("Perd. Semifinal N"), e as vagas da final, aos vencedores ("Venc. Semifinal N"), conforme `copa2026_jogo_terceiro_lugar.txt` e `copa2026_jogo_final.txt`. O vínculo SHALL ser gravado também em bancos já carregados, sem gravar seleções, sem duplicar jogos e sem alterar placares, datas, estádios ou simulações.

#### Scenario: Banco novo
- **GIVEN** um banco vazio
- **WHEN** a aplicação é iniciada
- **THEN** o terceiro lugar fica vinculado ao perdedor de "Semifinal 1" (mandante) e ao perdedor de "Semifinal 2" (visitante)
- **AND** a final fica vinculada ao vencedor de "Semifinal 1" (mandante) e ao vencedor de "Semifinal 2" (visitante)
- **AND** nenhum dos dois jogos tem seleção gravada

#### Scenario: Banco carregado por versão anterior
- **GIVEN** um banco com os 104 jogos já carregados, sem vínculos no terceiro lugar e na final, e com resultados oficiais gravados nas Semifinais
- **WHEN** a aplicação é iniciada com esta versão
- **THEN** os vínculos do terceiro lugar e da final são gravados
- **AND** os resultados oficiais, as datas e as simulações permanecem inalterados, e o total continua em 104 jogos

#### Scenario: Segundo início não altera nada
- **GIVEN** que os vínculos do terceiro lugar e da final já foram gravados
- **WHEN** a aplicação é iniciada novamente
- **THEN** nenhum jogo é inserido, duplicado ou alterado

### Requirement: Títulos mundiais oficiais
Os títulos mundiais conquistados antes de 2026 SHALL vir exclusivamente de `./fontes/copa2026_titulos_mundiais.txt`: para cada seleção campeã, o código FIFA, a quantidade e os anos. Os dados SHALL cobrir as 22 Copas de 1930 a 2022, uma única campeã por edição. Eles SHALL ser carregados com a aplicação, sem tabela nova no banco.

#### Scenario: Títulos do Brasil
- **WHEN** os títulos mundiais do Brasil são consultados
- **THEN** são 5: 1958, 1962, 1970, 1994 e 2002

#### Scenario: Total de edições
- **WHEN** os títulos mundiais de todas as seleções são somados
- **THEN** o total é 22, sem ano repetido entre 1930 e 2022

#### Scenario: Seleção sem título
- **WHEN** os títulos mundiais do Japão são consultados
- **THEN** o resultado é zero
