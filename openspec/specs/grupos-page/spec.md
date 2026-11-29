# grupos-page Specification

## Purpose

Define a página de Grupos do PortalCopa26: a consulta dos 12 grupos da fase de grupos da Copa 2026 e a classificação oficial de cada grupo, calculada a partir dos resultados oficiais já registrados na tabela de jogos.

## Requirements

### Requirement: Página de grupos
A URL `/grupos` SHALL exibir o título "Grupos", o resumo "12 grupos · 48 seleções · Fase de grupos da Copa do Mundo FIFA 2026" e uma aba para cada grupo registrado no banco (A a L). O título da aba do navegador SHALL ser "Grupos — PortalCopa26". A página SHALL tratar apenas a fase de grupos.

#### Scenario: Abertura sem grupo informado
- **WHEN** um visitante abre `/grupos`
- **THEN** a página exibe 12 abas, de "Grupo A" a "Grupo L", com o Grupo A selecionado

#### Scenario: Grupo informado na URL
- **WHEN** um visitante abre `/grupos?grupo=c`
- **THEN** a aba "Grupo C" fica selecionada, sem diferenciar maiúsculas de minúsculas, e o conteúdo do Grupo C é exibido

#### Scenario: Grupo inexistente na URL
- **WHEN** um visitante abre `/grupos?grupo=Z`
- **THEN** a página exibe o Grupo A, sem erro

#### Scenario: Troca de grupo
- **WHEN** o visitante clica na aba "Grupo C"
- **THEN** o conteúdo passa a ser o do Grupo C sem recarregar a página

### Requirement: Legenda de classificação
A página SHALL exibir uma legenda com "Classificado (1º e 2º)" e "Possível wildcard (3º)", cada item identificado por texto além da cor.

#### Scenario: Legenda visível
- **WHEN** a página de grupos é exibida
- **THEN** a legenda mostra os dois itens, "Classificado (1º e 2º)" e "Possível wildcard (3º)"

### Requirement: Classificação oficial do grupo
A classificação de cada grupo SHALL listar as 4 seleções com as colunas Posição, Seleção, Jogos, Vitórias, Empates, Derrotas, Gols Pró, Gols Contra, Saldo de Gols e Pontos. As estatísticas SHALL ser calculadas exclusivamente a partir dos jogos da fase de grupos com resultado oficial completo gravado na tabela de jogos, contando 3 pontos por vitória, 1 por empate e 0 por derrota. O saldo SHALL aparecer com sinal "+" quando positivo.

#### Scenario: Grupo sem resultados oficiais
- **WHEN** o Grupo C é exibido sem nenhum resultado oficial gravado
- **THEN** as 4 seleções aparecem com todos os valores zerados e na ordem de desempate pelo ranking FIFA

#### Scenario: Estatísticas com um resultado oficial
- **GIVEN** que o resultado oficial Brasil 2 x 1 Marrocos está gravado no jogo do Grupo C
- **WHEN** a classificação do Grupo C é exibida
- **THEN** o Brasil aparece com Jogos 1, Vitórias 1, Gols Pró 2, Gols Contra 1, Saldo "+1" e 3 Pontos
- **AND** o Marrocos aparece com Jogos 1, Derrotas 1, Gols Pró 1, Gols Contra 2, Saldo "-1" e 0 Pontos

#### Scenario: Jogo com resultado parcial não conta
- **GIVEN** que um jogo do Grupo C tem gravado apenas os gols do mandante
- **WHEN** a classificação do Grupo C é exibida
- **THEN** esse jogo não entra em nenhuma estatística das seleções envolvidas

### Requirement: Critérios de desempate oficiais
A ordem da classificação de um grupo SHALL seguir os critérios de RN-01 de `copa2026_regras_negocio.txt`, nesta ordem: pontos; saldo de gols; gols marcados; pontos nos confrontos diretos entre as seleções ainda empatadas; saldo de gols nesses confrontos diretos; fair play; ranking FIFA.

#### Scenario: Desempate por confronto direto
- **GIVEN** que Marrocos e Brasil têm 6 pontos e saldo +3 cada, e o Marrocos venceu o Brasil no confronto direto
- **WHEN** a classificação do Grupo C é exibida
- **THEN** o Marrocos aparece em 1º e o Brasil em 2º

#### Scenario: Empate total desfeito pelo ranking FIFA
- **GIVEN** que todas as seleções do Grupo C estão empatadas em pontos, saldo, gols marcados e confrontos diretos
- **WHEN** a classificação do Grupo C é exibida
- **THEN** a ordem é Brasil (6º no ranking), Marrocos (7º), Escócia (42º) e Haiti (63º)

### Requirement: Seleções sem posição no ranking FIFA
Seleções sem posição no ranking FIFA SHALL ficar após as ranqueadas no critério final de desempate e, entre si, em ordem alfabética do nome. O fair play SHALL ser considerado igual para todas as seleções enquanto a base não registrar cartões.

#### Scenario: Seleção sem posição fica atrás
- **GIVEN** que duas seleções do Grupo H estão empatadas em todos os critérios anteriores, uma com posição 13 no ranking e outra sem posição
- **WHEN** a classificação do Grupo H é exibida
- **THEN** a seleção com posição 13 fica à frente da seleção sem posição

### Requirement: Destaque de classificados e wildcards
A classificação SHALL destacar o 1º e o 2º colocados como classificados e o 3º colocado como possível wildcard quando ele estiver entre os 8 melhores terceiros colocados de todos os grupos, calculados com os resultados oficiais. O destaque SHALL usar texto ou ícone além da cor. Enquanto houver jogo do grupo sem resultado oficial completo, a classificação SHALL indicar que os destaques são provisórios.

#### Scenario: Destaques e legenda
- **WHEN** a classificação de um grupo é exibida
- **THEN** o 1º e o 2º aparecem como "Classificado", o 3º aparece como "Possível wildcard" quando estiver entre os 8 melhores terceiros, e o 4º não tem destaque

#### Scenario: Classificação provisória
- **WHEN** o Grupo C é exibido com menos de 6 jogos com resultado oficial completo
- **THEN** a classificação mostra o aviso "Classificação provisória"

#### Scenario: Grupo completo
- **WHEN** os 6 jogos do Grupo C têm resultado oficial completo
- **THEN** o aviso "Classificação provisória" não é exibido

#### Scenario: Terceiro fora dos melhores
- **WHEN** o 3º colocado de um grupo não está entre os 8 melhores terceiros
- **THEN** ele não recebe o destaque de possível wildcard

#### Scenario: Wildcard de outro grupo muda
- **GIVEN** que o 3º colocado do Grupo C é o 8º melhor terceiro
- **WHEN** um resultado oficial de outro grupo faz um terceiro passar à frente dele e a página é carregada
- **THEN** o 3º do Grupo C deixa de ser destacado como possível wildcard

### Requirement: Jogos do grupo
O grupo selecionado SHALL listar os seus 6 jogos oficiais da fase de grupos, na ordem de data e hora e, quando o horário coincide, pelo número do jogo. Cada jogo SHALL mostrar a bandeira e o nome do mandante, o horário em Brasília (HH:mm), o estádio e a cidade, o placar oficial gravado ou "—" quando não há resultado completo, e a bandeira e o nome do visitante.

#### Scenario: Jogos do Grupo C
- **WHEN** o Grupo C é exibido
- **THEN** os jogos aparecem nesta ordem: Brasil x Marrocos, Haiti x Escócia, Escócia x Marrocos, Brasil x Haiti, Escócia x Brasil, Marrocos x Haiti

#### Scenario: Jogo sem resultado
- **WHEN** um jogo do grupo não tem resultado oficial completo
- **THEN** o placar desse jogo aparece como "—"

### Requirement: Acesso ao Simulador
Cada grupo SHALL ter um botão "Simular" que leva para `/simulador?grupo=X`, onde X é a letra do grupo.

#### Scenario: Botão Simular do Grupo C
- **WHEN** o visitante clica em "Simular" no Grupo C
- **THEN** o navegador abre `/simulador?grupo=C` com a aba "Grupo C" selecionada

### Requirement: Independência do Simulador
A classificação exibida na página de grupos SHALL depender somente dos resultados oficiais gravados na tabela de jogos. Os placares gravados pelo simulador SHALL NOT alterar a classificação, as estatísticas ou a ordem exibidas nesta página.

#### Scenario: Simulador não interfere
- **GIVEN** que o simulador tem placares simulados para todos os jogos do Grupo C e nenhum resultado oficial foi gravado
- **WHEN** a página de grupos é exibida
- **THEN** todas as seleções do Grupo C aparecem zeradas e a classificação está provisória

### Requirement: Registro de resultado oficial
Cada jogo do grupo SHALL permitir informar o resultado oficial com dois campos de gols, aceitando apenas inteiros de 0 a 30. Um resultado SHALL ser gravado somente quando os dois campos estiverem preenchidos e válidos; ao salvar, os gols SHALL ser persistidos nos campos GolsMandante e GolsVisitante do jogo na tabela Jogos. Um resultado SHALL poder ser atualizado ou removido (campos vazios).

#### Scenario: Salvar resultado completo
- **WHEN** o visitante informa 2 e 1 em Brasil x Marrocos e salva
- **THEN** os gols 2 e 1 são gravados no jogo e o placar Brasil 2 — 1 Marrocos é exibido

#### Scenario: Atualizar resultado existente
- **GIVEN** que Brasil x Marrocos está gravado com 2 x 1
- **WHEN** o visitante altera para 3 x 1 e salva
- **THEN** o jogo passa a ter 3 x 1 gravado e a classificação é recalculada

#### Scenario: Remover resultado
- **WHEN** o visitante apaga os dois campos de um jogo e salva
- **THEN** o resultado oficial do jogo é removido e o jogo deixa de contar para a classificação

#### Scenario: Valor inválido
- **WHEN** o visitante informa 31 em um campo ou um texto que não é inteiro
- **THEN** o campo é marcado como inválido com a mensagem "Informe de 0 a 30", nada é gravado e a classificação não muda

#### Scenario: Resultado parcial
- **WHEN** o visitante preenche apenas um dos campos e salva
- **THEN** nada é gravado e a mensagem "Informe os gols das duas seleções" é exibida

### Requirement: Atualização da página após salvar
Ao salvar ou remover um resultado, a página SHALL recarregar os dados de todos os grupos a partir da tabela de jogos, sem recarregar o navegador. A página SHALL atualizar a classificação do grupo afetado, as estatísticas das seleções envolvidas, o placar do jogo, o aviso de classificação provisória e os destaques de possível wildcard de todos os grupos.

#### Scenario: Classificação refletida na hora
- **WHEN** o visitante salva o resultado de um jogo do Grupo C
- **THEN** a tabela de classificação do Grupo C e o placar do jogo mostram os novos valores sem recarregar a página

#### Scenario: Wildcard de outro grupo atualizado
- **GIVEN** que o 3º colocado do Grupo C é o 8º melhor terceiro
- **WHEN** o visitante salva um resultado de outro grupo que faz o 3º do Grupo C deixar de ser um dos 8 melhores
- **THEN** o destaque de possível wildcard do Grupo C é removido sem recarregar a página

#### Scenario: Falha ao gravar
- **WHEN** a gravação do resultado falha
- **THEN** a página exibe a mensagem "Não foi possível salvar o resultado. Tente novamente." e mantém a classificação anterior
