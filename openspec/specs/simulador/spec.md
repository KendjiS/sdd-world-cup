# simulador Specification

## Purpose

Define o Simulador do PortalCopa26: o visitante informa placares dos jogos da fase de grupos da Copa 2026 e vê a classificação de cada grupo, os classificados e os wildcards calculados pelos critérios oficiais, com a simulação atual mantida automaticamente no banco.

## Requirements

### Requirement: Página do simulador
A URL `/simulador` SHALL exibir o título "Simulador", instruções de uso, uma aba para cada grupo registrado no banco (A a L) e o conteúdo do grupo selecionado. O título da aba do navegador SHALL ser "Simulador — PortalCopa26". O simulador SHALL tratar apenas a fase de grupos: nenhum jogo do mata-mata é exibido.

#### Scenario: Abertura sem grupo informado
- **WHEN** um visitante abre `/simulador`
- **THEN** a página exibe 12 abas, de "Grupo A" a "Grupo L", com o Grupo A selecionado

#### Scenario: Grupo informado na URL
- **WHEN** um visitante abre `/simulador?grupo=c`
- **THEN** a aba "Grupo C" fica selecionada e o conteúdo do Grupo C é exibido

#### Scenario: Grupo inexistente na URL
- **WHEN** um visitante abre `/simulador?grupo=Z`
- **THEN** a página exibe o Grupo A, sem erro

#### Scenario: Troca de grupo
- **WHEN** o visitante clica na aba "Grupo C"
- **THEN** o conteúdo passa a ser o do Grupo C, sem recarregar a página, e os placares já informados nos outros grupos são mantidos

### Requirement: Jogos do grupo para simulação
O grupo selecionado SHALL listar os seus 6 jogos oficiais da fase de grupos, na ordem de data e hora (e pelo número do jogo quando o horário coincide), cada um com bandeira e nome do mandante, dois campos de placar e nome e bandeira do visitante. Os confrontos SHALL ser exatamente os registrados no banco.

#### Scenario: Jogos do Grupo C
- **WHEN** o Grupo C é exibido
- **THEN** os jogos aparecem nesta ordem: Brasil x Marrocos, Haiti x Escócia, Escócia x Marrocos, Brasil x Haiti, Escócia x Brasil, Marrocos x Haiti

### Requirement: Entrada de placar
Cada campo de placar SHALL aceitar apenas inteiros de 0 a 30 ou ficar vazio. Um jogo SHALL contar para a classificação somente quando os dois campos estiverem preenchidos. Um texto que não seja inteiro de 0 a 30 SHALL ser marcado como inválido com a mensagem "Informe de 0 a 30", SHALL NOT alterar a classificação nem o que está gravado, e SHALL ser substituído pelo último valor válido quando o campo perder o foco.

#### Scenario: Placar completo
- **WHEN** o visitante informa 2 e 1 em Brasil x Marrocos
- **THEN** a classificação do Grupo C é recalculada imediatamente com a vitória do Brasil

#### Scenario: Placar incompleto
- **WHEN** o visitante informa apenas os gols do mandante de um jogo
- **THEN** o jogo não conta para a classificação

#### Scenario: Valor fora do intervalo
- **GIVEN** que Brasil x Marrocos está com 2 x 1
- **WHEN** o campo do mandante passa a conter 31 de uma vez (por exemplo, colando o valor)
- **THEN** o campo é marcado como inválido com "Informe de 0 a 30" e a classificação continua considerando 2 x 1
- **AND** ao sair do campo, ele volta a mostrar 2

#### Scenario: Valor inválido digitado tecla a tecla
- **GIVEN** que Brasil x Marrocos está com 2 x 1
- **WHEN** o visitante apaga o 2 e digita 3 e depois 1 no campo do mandante
- **THEN** o 3 é aceito e passa a contar (3 x 1), e o 31 é marcado como inválido
- **AND** ao sair do campo, ele volta a mostrar 3, o último valor válido

#### Scenario: Texto não numérico não apaga placar gravado
- **GIVEN** que Brasil x Marrocos está gravado com 2 x 1
- **WHEN** o visitante digita "-" ou "e" no campo do mandante
- **THEN** o campo é marcado como inválido e o resultado 2 x 1 continua gravado e considerado na classificação

#### Scenario: Campo esvaziado
- **GIVEN** que Brasil x Marrocos está com 2 x 1
- **WHEN** o visitante apaga todo o conteúdo do campo do mandante
- **THEN** o jogo deixa de contar para a classificação

### Requirement: Classificação do grupo
A classificação SHALL listar as 4 seleções do grupo com posição, bandeira, nome, jogos (J), vitórias (V), empates (E), derrotas (D), gols pró (GP), gols contra (GC), saldo (SG, com sinal "+" quando positivo) e pontos (Pts), contando 3 pontos por vitória, 1 por empate e 0 por derrota, apenas com os jogos de placar completo.

#### Scenario: Grupo sem placares
- **WHEN** o Grupo C é exibido sem nenhum placar informado
- **THEN** as 4 seleções aparecem com todos os valores zerados

#### Scenario: Estatísticas após um jogo
- **WHEN** o placar Brasil 2 x 1 Marrocos é informado
- **THEN** o Brasil aparece com J 1, V 1, GP 2, GC 1, SG +1 e 3 Pts, e o Marrocos com J 1, D 1, GP 1, GC 2, SG -1 e 0 Pts

### Requirement: Critérios de desempate do grupo
A ordem da classificação SHALL seguir os critérios de RN-01, nesta ordem: pontos; saldo de gols; gols marcados; pontos nos confrontos diretos entre as seleções ainda empatadas; saldo de gols nesses confrontos diretos; ranking FIFA (melhor posição primeiro). O fair play SHALL ser considerado igual para todas as seleções, pois o simulador não registra cartões.

#### Scenario: Empate total desfeito pelo ranking FIFA
- **WHEN** o Grupo C é exibido sem nenhum placar informado
- **THEN** a ordem é Brasil (6º no ranking), Marrocos (7º), Escócia (42º) e Haiti (63º)

#### Scenario: Empate desfeito pelo confronto direto
- **GIVEN** os placares Brasil 0 x 1 Marrocos, Haiti 0 x 0 Escócia, Escócia 1 x 0 Marrocos, Brasil 2 x 0 Haiti, Escócia 0 x 2 Brasil e Marrocos 3 x 0 Haiti
- **WHEN** a classificação do Grupo C é calculada
- **THEN** Marrocos e Brasil têm 6 pontos, saldo +3 e 4 gols marcados, e Marrocos fica em 1º por ter vencido o confronto direto
- **AND** a ordem final é Marrocos, Brasil, Escócia (4 pontos) e Haiti (1 ponto)

#### Scenario: Seleções sem posição no ranking FIFA
- **WHEN** o Grupo H é exibido sem nenhum placar informado
- **THEN** a ordem é Espanha (2º no ranking), Uruguai (13º), Arábia Saudita e Cabo Verde
- **AND** as duas seleções sem posição no ranking ficam atrás das ranqueadas e, empatadas entre si, em ordem alfabética do nome

### Requirement: Destaque de classificados e wildcards
A classificação SHALL destacar o 1º e o 2º colocados como classificados e o 3º colocado como wildcard quando ele estiver entre os 8 melhores terceiros, com uma legenda que identifique cada destaque. O destaque SHALL usar mais que só a cor, para ser legível também sem distinção de cores. Enquanto houver jogos sem placar completo no grupo, a classificação SHALL indicar que os destaques são provisórios.

#### Scenario: Legenda e destaques
- **WHEN** a classificação de um grupo é exibida
- **THEN** o 1º e o 2º aparecem destacados como "Classificado", a legenda mostra "Classificado" e "Wildcard", e o 4º colocado não tem destaque

#### Scenario: Destaques provisórios
- **WHEN** o Grupo C é exibido com menos de 6 jogos com placar completo
- **THEN** a classificação mostra o aviso "Classificação provisória"

#### Scenario: Grupo completo
- **WHEN** os 6 jogos do Grupo C têm placar completo
- **THEN** o aviso "Classificação provisória" não é exibido

#### Scenario: Terceiro fora dos melhores
- **WHEN** o 3º colocado de um grupo não está entre os 8 melhores terceiros
- **THEN** ele não recebe o destaque de wildcard

### Requirement: Ranking dos terceiros colocados
Os 12 terceiros colocados SHALL ser ordenados pela regra de `Copa2026_Regra_Terceiros_Colocados.txt`: pontos; saldo de gols; gols marcados; fair play (considerado igual); ranking FIFA. Os 8 primeiros dessa ordem SHALL ser os wildcards, recalculados a cada placar informado em qualquer grupo.

#### Scenario: Wildcard muda com placar de outro grupo
- **GIVEN** que o 3º colocado do Grupo C é o 8º melhor terceiro
- **WHEN** um placar de outro grupo faz o terceiro daquele grupo passar à frente dele
- **THEN** o 3º do Grupo C deixa de ser destacado como wildcard

### Requirement: Seleções do grupo
O grupo selecionado SHALL exibir, junto da classificação, as suas 4 seleções com bandeira, nome e posição no ranking FIFA ("Ranking #N"), ou sem posição quando a seleção não estiver no ranking.

#### Scenario: Seleções do Grupo C
- **WHEN** o Grupo C é exibido
- **THEN** aparecem Brasil "Ranking #6", Marrocos "Ranking #7", Haiti "Ranking #63" e Escócia "Ranking #42"

#### Scenario: Seleção fora do ranking
- **WHEN** o Grupo H é exibido
- **THEN** Arábia Saudita e Cabo Verde aparecem sem posição no ranking

### Requirement: Resumo da simulação
A página SHALL exibir um resumo com a quantidade de jogos com placar completo entre os 72 da fase de grupos, os dois classificados de cada grupo e a tabela dos 12 terceiros colocados na ordem do ranking de terceiros, com grupo, pontos, saldo e gols marcados, destacando os 8 wildcards. Enquanto os 72 jogos não tiverem placar completo, o resumo SHALL indicar que classificados e wildcards são provisórios.

#### Scenario: Resumo sem placares
- **WHEN** nenhum placar foi informado
- **THEN** o resumo mostra "0 de 72 jogos", o aviso "Resultado provisório" e a tabela de terceiros com 12 linhas, das quais 8 destacadas como wildcard

#### Scenario: Fase de grupos completa
- **WHEN** os 72 jogos têm placar completo
- **THEN** o resumo mostra "72 de 72 jogos" e não exibe o aviso "Resultado provisório"

#### Scenario: Progresso atualizado
- **WHEN** o visitante completa o placar de um jogo
- **THEN** o resumo passa a mostrar "1 de 72 jogos"

### Requirement: Tabelas responsivas e legíveis
As tabelas de classificação e de terceiros SHALL rolar horizontalmente dentro do próprio contêiner quando não couberem na tela, sem rolagem horizontal da página. As colunas numéricas SHALL ser centralizadas e com largura uniforme, com cabeçalho alinhado aos valores. Abaixo de 768 px, os jogos e a classificação SHALL ser exibidos um abaixo do outro.

#### Scenario: Tela estreita
- **WHEN** a página é exibida com 375 px de largura
- **THEN** jogos e classificação aparecem empilhados, a página não tem rolagem horizontal e a tabela rola dentro do seu contêiner

#### Scenario: Tela larga
- **WHEN** a página é exibida com 1280 px de largura
- **THEN** jogos e classificação aparecem lado a lado e as colunas numéricas ficam alinhadas aos seus cabeçalhos

### Requirement: Persistência automática da simulação atual
O sistema SHALL manter uma única simulação atual no banco, criada automaticamente na primeira gravação, sem pedir nome ao visitante. Cada placar completo SHALL ser gravado assim que informado; apagar um dos campos de um jogo SHALL remover o seu resultado simulado. Os resultados oficiais dos jogos SHALL permanecer inalterados.

#### Scenario: Placar gravado ao ser informado
- **WHEN** o visitante completa o placar de um jogo
- **THEN** o resultado é gravado na simulação atual sem nenhuma ação adicional

#### Scenario: Placar apagado
- **WHEN** o visitante apaga um dos campos de um jogo já gravado
- **THEN** o resultado simulado desse jogo é removido da simulação atual

#### Scenario: Nenhum nome solicitado
- **WHEN** o visitante usa o simulador pela primeira vez
- **THEN** nenhuma tela ou campo pede nome para a simulação

#### Scenario: Duas abas abertas
- **GIVEN** que o simulador está aberto em duas abas
- **WHEN** cada aba grava um placar diferente para o mesmo jogo
- **THEN** fica gravado o último placar informado, e a outra aba passa a exibi-lo quando `/simulador` é reaberto nela

### Requirement: Restauração da simulação atual
Ao abrir `/simulador`, a página SHALL carregar automaticamente os placares da simulação atual, inclusive após o reinício da aplicação.

#### Scenario: Retorno à página
- **GIVEN** que o visitante informou placares e navegou para outra página
- **WHEN** ele volta a `/simulador`
- **THEN** os placares, a classificação e o resumo aparecem como estavam

#### Scenario: Após reinício da aplicação
- **GIVEN** que existem placares gravados na simulação atual
- **WHEN** a aplicação é reiniciada e `/simulador` é aberto
- **THEN** os placares gravados são exibidos

### Requirement: Limpar simulação
A página SHALL oferecer "Limpar Grupo", que remove os placares simulados do grupo selecionado, e "Limpar Tudo", que remove todos os placares simulados. "Limpar Tudo" SHALL pedir confirmação na própria página, sem diálogo do navegador. A remoção SHALL ser gravada no banco e refletida na classificação e no resumo.

#### Scenario: Limpar grupo
- **WHEN** o visitante clica em "Limpar Grupo" no Grupo C
- **THEN** os 6 jogos do Grupo C ficam sem placar e os placares dos outros grupos são mantidos

#### Scenario: Confirmação de limpar tudo
- **WHEN** o visitante clica em "Limpar Tudo"
- **THEN** a página exibe "Apagar todos os placares?" com os botões "Confirmar" e "Cancelar", e nenhum placar é removido ainda

#### Scenario: Limpar tudo confirmado
- **WHEN** o visitante clica em "Limpar Tudo" e depois em "Confirmar"
- **THEN** todos os jogos ficam sem placar e o resumo mostra "0 de 72 jogos", também após reabrir a página

#### Scenario: Limpar tudo cancelado
- **WHEN** o visitante clica em "Limpar Tudo" e depois em "Cancelar"
- **THEN** todos os placares são mantidos
