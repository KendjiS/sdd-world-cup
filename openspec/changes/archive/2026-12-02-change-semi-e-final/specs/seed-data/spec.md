# Spec Delta

## MODIFIED Requirements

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

### Requirement: Quartas e Semifinais sem seleção gravada e sem duplicação
Os jogos das Quartas e das Semifinais SHALL ser garantidos sem duplicação, como nas demais fases. Nenhuma seleção SHALL ser gravada nesses jogos. Uma inicialização seguinte SHALL NOT regravar vínculos já existentes.

#### Scenario: Segundo início não altera nada
- **GIVEN** que os vínculos das Quartas e das Semifinais já foram gravados
- **WHEN** a aplicação é iniciada novamente
- **THEN** nenhum jogo é inserido, duplicado ou alterado

#### Scenario: Jogos sem seleção gravada
- **WHEN** os jogos das Quartas e das Semifinais são consultados após a carga
- **THEN** nenhum deles tem seleção gravada

## ADDED Requirements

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
