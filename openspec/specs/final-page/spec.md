# final-page Specification

## Purpose

Define a página Final do PortalCopa26: a disputa do 3º lugar e a Final da Copa 2026, com o confronto atual de cada jogo, o registro dos resultados oficiais e o campeão do mundo em destaque.

## Requirements

### Requirement: Página Final
A URL `/final` SHALL exibir o título "Final da Copa do Mundo", o resumo "2 partidas · 18 a 19 de julho de 2026 · horários de Brasília" e duas seções, nesta ordem: "Disputa do 3º Lugar" e "Final". O título da aba do navegador SHALL ser "Final da Copa do Mundo — PortalCopa26". Os dois jogos SHALL existir desde o primeiro acesso, mesmo sem nenhum resultado no mata-mata.

#### Scenario: Abertura da página
- **WHEN** um visitante abre `/final`
- **THEN** a página exibe a seção "Disputa do 3º Lugar", com o jogo de 18/07/2026 às 18:00 (Brasília) no Hard Rock Stadium, em Miami
- **AND** exibe a seção "Final", com o jogo de 19/07/2026 às 16:00 (Brasília) no MetLife Stadium, em Nova York/New Jersey

#### Scenario: Nenhum jogo duplicado
- **WHEN** a página `/final` é exibida, inclusive depois de salvar ou remover resultados
- **THEN** há exatamente um jogo "Terceiro lugar" e um jogo "Final"

### Requirement: Placeholders do 3º lugar e da Final
Cada vaga SHALL exibir a seleção do jogo de origem, com bandeira e código FIFA, quando ela estiver definida. Enquanto não estiver, SHALL exibir a descrição da vaga, sem bandeira: "Perd. Semifinal 1" e "Perd. Semifinal 2" no 3º lugar, "Venc. Semifinal 1" e "Venc. Semifinal 2" na Final. As duas vagas de um jogo SHALL ser tratadas de forma independente.

#### Scenario: Nenhuma semifinal decidida
- **GIVEN** que nenhuma semifinal tem resultado oficial
- **WHEN** um visitante abre `/final`
- **THEN** o 3º lugar exibe "Perd. Semifinal 1 x Perd. Semifinal 2" e a Final exibe "Venc. Semifinal 1 x Venc. Semifinal 2", sem bandeiras

#### Scenario: Apenas uma semifinal decidida
- **GIVEN** que "Semifinal 1" terminou Alemanha 2 x 1 Espanha e "Semifinal 2" não tem resultado
- **WHEN** um visitante abre `/final`
- **THEN** a Final exibe "Alemanha x Venc. Semifinal 2", com bandeira e código FIFA só da Alemanha
- **AND** o 3º lugar exibe "Espanha x Perd. Semifinal 2", com bandeira e código FIFA só da Espanha

#### Scenario: As duas semifinais decididas
- **GIVEN** que "Semifinal 1" terminou Alemanha 2 x 1 Espanha e "Semifinal 2" terminou Brasil 1 x 0 Argentina
- **WHEN** um visitante abre `/final`
- **THEN** a Final exibe Alemanha x Brasil e o 3º lugar exibe Espanha x Argentina, com bandeira e código FIFA das quatro seleções

#### Scenario: Semifinal decidida nos pênaltis
- **GIVEN** que "Semifinal 1" terminou Alemanha 1 x 1 Espanha, com Espanha 5 x 4 nos pênaltis
- **WHEN** um visitante abre `/final`
- **THEN** a Espanha ocupa a primeira vaga da Final e a Alemanha, a primeira vaga do 3º lugar

#### Scenario: Resultado de semifinal removido
- **GIVEN** que a Final exibe Alemanha x Brasil
- **WHEN** o resultado de "Semifinal 1" é removido e a página `/final` é aberta
- **THEN** a Final exibe "Venc. Semifinal 1 x Brasil" e o 3º lugar volta a exibir "Perd. Semifinal 1" na primeira vaga

### Requirement: Card dos jogos da Final
Cada jogo SHALL ser exibido no card do layout de `../prototipo/jogos.html`, igual ao das demais fases do mata-mata. O card mostra mandante e visitante, o selo "Agendado" ou "Encerrado", o placar ("— : —" sem resultado), a indicação "Pênaltis X : Y" quando houver pênaltis, o horário de Brasília, o rótulo, o estádio e a cidade. O vencedor da Final SHALL ser destacado com o selo "Campeão", e o vencedor do 3º lugar, com o selo "3º lugar".

#### Scenario: Jogo sem resultado
- **WHEN** o 3º lugar ou a Final sem resultado oficial é exibido
- **THEN** o card mostra o selo "Agendado" e o placar "— : —"

#### Scenario: Final decidida nos pênaltis
- **GIVEN** que a Final terminou Alemanha 2 x 2 Brasil, com Alemanha 3 x 4 Brasil nos pênaltis
- **WHEN** o card da Final é exibido
- **THEN** o card mostra o selo "Encerrado", o placar "2 : 2", a indicação "Pênaltis 3 : 4" e o Brasil destacado com o selo "Campeão"

#### Scenario: Final decidida na prorrogação
- **GIVEN** que a Final terminou 1 x 1 no tempo regulamentar e a Alemanha marcou mais um gol na prorrogação
- **WHEN** o resultado Alemanha 2 x 1 Brasil é gravado sem pênaltis
- **THEN** o card mostra o placar "2 : 1", sem indicação de pênaltis, e a Alemanha destacada com o selo "Campeão"

### Requirement: Foto do estádio de cada jogo
Cada seção SHALL exibir a foto do estádio do seu jogo: Hard Rock Stadium no 3º lugar e MetLife Stadium na Final. As fotos vêm das URLs da FIFA registradas no design desta change. Cada foto SHALL ter um texto alternativo com o nome do estádio e a cidade. Sem URL de foto, ou se a foto não carregar, a seção SHALL ser exibida sem a imagem e sem quebrar o layout.

#### Scenario: Fotos exibidas
- **WHEN** um visitante abre `/final`
- **THEN** a seção do 3º lugar exibe a foto do Hard Rock Stadium e a seção da Final exibe a foto do MetLife Stadium

#### Scenario: Foto indisponível
- **WHEN** a foto de um estádio não pode ser carregada ou não tem URL definida
- **THEN** a seção é exibida sem a foto e o card do jogo aparece normalmente

### Requirement: Informar resultado na página Final
O 3º lugar e a Final SHALL oferecer a ação "Informar resultado" quando as duas seleções estiverem definidas. O editor e as validações SHALL ser os mesmos das demais fases: gols com prorrogação, pênaltis no empate e as ações Salvar, Limpar e Cancelar. Depois de salvar ou remover um resultado, a página SHALL recarregar os dois jogos e o campeão a partir dos resultados oficiais, sem recarregar o navegador.

#### Scenario: Salvar o resultado da Final
- **GIVEN** que a Final é Alemanha x Brasil
- **WHEN** o visitante informa Alemanha 1 x 2 Brasil e salva
- **THEN** o card da Final passa a exibir "1 : 2" com o selo "Encerrado", e o painel do campeão aparece com o Brasil

#### Scenario: Confronto indefinido não é editável
- **GIVEN** que "Semifinal 2" não tem resultado
- **WHEN** a página `/final` é exibida
- **THEN** a ação "Informar resultado" não está disponível no 3º lugar nem na Final

#### Scenario: Erro de validação no editor
- **WHEN** o visitante informa 1 x 1 na Final sem pênaltis e salva
- **THEN** o editor exibe "Em caso de empate, informe os pênaltis." e nada é gravado

#### Scenario: Falha ao gravar
- **WHEN** a gravação do resultado falha
- **THEN** a página exibe "Não foi possível salvar o resultado. Tente novamente." e mantém o placar anterior

### Requirement: Painel do campeão
Quando a Final tiver vencedor, a página SHALL exibir um painel de destaque. O painel tem fundo dourado, a taça, a bandeira do campeão em tamanho ampliado, o nome do campeão em fonte maior que a do restante da página, o texto "Campeão da Copa do Mundo FIFA 2026" e a quantidade de títulos mundiais. Sem vencedor na Final, o painel SHALL NOT ser exibido.

#### Scenario: Final sem resultado
- **GIVEN** que a Final não tem resultado oficial
- **WHEN** um visitante abre `/final`
- **THEN** o painel do campeão não é exibido

#### Scenario: Campeão definido
- **GIVEN** que a Final terminou Alemanha 1 x 2 Brasil
- **WHEN** um visitante abre `/final`
- **THEN** o painel exibe a taça, a bandeira ampliada do Brasil, "Brasil", "Campeão da Copa do Mundo FIFA 2026" e "6 títulos mundiais"

#### Scenario: Resultado da Final alterado
- **GIVEN** que o painel exibe o Brasil como campeão
- **WHEN** o resultado da Final é alterado para Alemanha 1 x 0 Brasil
- **THEN** o painel passa a exibir a Alemanha, com "5 títulos mundiais"

#### Scenario: Resultado da Final removido
- **GIVEN** que o painel exibe um campeão
- **WHEN** o resultado da Final é removido
- **THEN** o painel deixa de ser exibido

#### Scenario: Semifinal alterada depois da Final
- **GIVEN** que a Final tem resultado e o painel exibe o campeão
- **WHEN** o vencedor de "Semifinal 1" é alterado
- **THEN** o resultado da Final é removido, a vaga passa ao novo vencedor e o painel deixa de ser exibido

### Requirement: Quantidade de títulos mundiais
A quantidade de títulos do campeão SHALL ser o número de Copas que a seleção venceu antes de 2026, segundo `./fontes/copa2026_titulos_mundiais.txt`, mais o título de 2026. O texto SHALL usar o singular para 1 ("1 título mundial") e o plural para os demais. Uma seleção ausente do arquivo SHALL ter zero títulos anteriores.

#### Scenario: Campeão inédito
- **GIVEN** que a Final foi vencida por uma seleção que não consta do arquivo de títulos
- **WHEN** o painel do campeão é exibido
- **THEN** ele mostra "1 título mundial"

#### Scenario: Campeão com títulos anteriores
- **GIVEN** que a Espanha venceu a Final
- **WHEN** o painel do campeão é exibido
- **THEN** ele mostra "2 títulos mundiais"

### Requirement: Animação de confetes opcional
A animação de confetes é opcional. Quando presente, SHALL ser feita só com CSS, SHALL NOT bloquear cliques nem a leitura da página, e SHALL NOT ser exibida quando o sistema do visitante pedir movimento reduzido. A ausência dos confetes SHALL NOT impedir a exibição do painel do campeão.

#### Scenario: Movimento reduzido
- **GIVEN** que o sistema do visitante pede movimento reduzido
- **WHEN** o painel do campeão é exibido
- **THEN** o painel aparece completo, sem a animação de confetes
