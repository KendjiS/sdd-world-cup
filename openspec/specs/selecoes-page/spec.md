# selecoes-page Specification

## Purpose

Define a página de Seleções do PortalCopa26: a consulta das 48 seleções participantes da Copa do Mundo FIFA 2026, com busca, filtro por grupo e um modal com os dados e o elenco de cada seleção.

## Requirements

### Requirement: Página de seleções
A URL `/selecoes`, acessada pelo link "Seleções" do menu principal, SHALL exibir o título "Equipes" e o resumo "48 seleções participantes da Copa do Mundo FIFA 2026". O título da aba do navegador SHALL ser "Equipes — PortalCopa26". Os dados SHALL vir somente das seleções gravadas no banco.

#### Scenario: Abertura da página
- **WHEN** um visitante abre `/selecoes`
- **THEN** a página exibe o título "Equipes" e o resumo "48 seleções participantes da Copa do Mundo FIFA 2026"
- **AND** o link "Seleções" do menu aparece destacado

#### Scenario: Falha ao carregar
- **WHEN** a consulta das seleções falha
- **THEN** a página exibe uma mensagem de erro pedindo para recarregar, em vez dos cards

### Requirement: Cards das seleções
A página SHALL exibir um card por seleção, em ordem alfabética do nome em português. Cada card SHALL mostrar a bandeira, o nome, o texto "Grupo X" e o código FIFA. Quando a bandeira não carregar, o código FIFA SHALL aparecer no lugar dela.

#### Scenario: Grade completa
- **WHEN** a página é aberta sem busca nem filtro
- **THEN** são exibidos 48 cards, em ordem alfabética, começando por "África do Sul"

#### Scenario: Conteúdo do card
- **WHEN** o card do Brasil é exibido
- **THEN** ele mostra a bandeira do Brasil, o nome "Brasil", "Grupo C" e o código "BRA"

### Requirement: Filtro por grupo
A página SHALL oferecer os botões "Todos" e "Grp A" a "Grp L". Somente um botão SHALL estar ativo por vez. "Todos" SHALL ser o ativo ao abrir a página. Ao escolher um grupo, SHALL aparecer só as seleções desse grupo, sem recarregar a página.

#### Scenario: Filtrar por um grupo
- **WHEN** o visitante clica em "Grp C"
- **THEN** são exibidos exatamente os 4 cards das seleções do Grupo C, incluindo Brasil
- **AND** o botão "Grp C" fica destacado como ativo

#### Scenario: Voltar para todos
- **GIVEN** que o filtro "Grp C" está ativo
- **WHEN** o visitante clica em "Todos"
- **THEN** voltam a ser exibidos os 48 cards

### Requirement: Busca por seleção
A página SHALL oferecer um campo de busca com o texto de exemplo "Buscar seleção...". A busca SHALL filtrar as seleções cujo nome ou código FIFA contenha o texto digitado, sem diferenciar maiúsculas, minúsculas ou acentos, e SHALL se somar ao filtro de grupo ativo.

#### Scenario: Busca por nome sem acento
- **WHEN** o visitante digita "escocia"
- **THEN** é exibido o card da Escócia

#### Scenario: Busca por código FIFA
- **WHEN** o visitante digita "bra"
- **THEN** é exibido o card do Brasil

#### Scenario: Busca combinada com grupo
- **GIVEN** que o filtro "Grp J" está ativo
- **WHEN** o visitante digita "brasil"
- **THEN** nenhum card é exibido

#### Scenario: Nenhum resultado
- **WHEN** a busca e o filtro não encontram nenhuma seleção
- **THEN** a página exibe "Nenhuma seleção encontrada."

### Requirement: Modal da seleção
Ao clicar em um card, ou ativá-lo pelo teclado com Enter, SHALL abrir um modal com a bandeira, o nome, o grupo, o técnico e a posição da seleção no ranking FIFA. Quando a seleção não tiver posição no ranking, o modal SHALL exibir "Ranking FIFA: —". O modal SHALL fechar pelo botão de fechar, pela tecla Esc ou por um clique fora dele.

#### Scenario: Abrir o modal
- **WHEN** o visitante clica no card do Brasil
- **THEN** abre um modal com a bandeira do Brasil, o nome "Brasil", "Grupo C", "Técnico: Carlo Ancelotti" e "Ranking FIFA #6"

#### Scenario: Seleção sem ranking
- **WHEN** o visitante abre o modal da Nova Zelândia
- **THEN** o modal exibe "Ranking FIFA: —"

#### Scenario: Fechar o modal
- **GIVEN** que o modal de uma seleção está aberto
- **WHEN** o visitante pressiona Esc, clica no botão de fechar ou clica fora do modal
- **THEN** o modal fecha e a grade continua com a mesma busca e o mesmo filtro

### Requirement: Acessibilidade do modal
O modal SHALL ser anunciado como diálogo para tecnologias assistivas, com o nome da seleção como título. Ele SHALL receber o foco ao abrir e, ao fechar, SHALL devolver o foco ao card que o abriu.

#### Scenario: Foco ao abrir e fechar
- **GIVEN** que o visitante abriu o modal do Brasil pelo teclado, com Enter no card
- **WHEN** o modal abre
- **THEN** o foco está no modal e a tecla Esc o fecha sem clique prévio
- **AND** ao fechar, o foco volta para o card do Brasil

### Requirement: Elenco no modal
O modal SHALL exibir uma tabela do elenco com as colunas Jogador, Posição, Idade, Gols (pela seleção) e Copas.
- A posição SHALL aparecer como Goleiro, Defensor, Meio-campista ou Atacante.
- A ordem SHALL ser por posição, nessa ordem, e depois pelo nome em ordem alfabética do português, com acentos.
- Idade e gols sem informação SHALL aparecer como "—".
- Os jogadores gerados SHALL estar identificados, com uma nota explicativa.

#### Scenario: Elenco oficial completo
- **WHEN** o visitante abre o modal da Argentina
- **THEN** a tabela lista 26 jogadores, incluindo Lionel Messi, Atacante, 38 anos, 20 gols

#### Scenario: Ordem alfabética com acentos
- **WHEN** o visitante abre o modal do Brasil
- **THEN** entre os Meio-campistas, "Éderson" aparece na ordem alfabética junto dos nomes iniciados por "E", e não no fim da lista

#### Scenario: Idade e gols sem informação
- **WHEN** o visitante abre o modal da Escócia
- **THEN** a linha de Scott McTominay exibe "—" nas colunas Idade e Gols

#### Scenario: Elenco completado com jogador gerado
- **WHEN** o visitante abre o modal da Nova Zelândia
- **THEN** a tabela lista 26 jogadores, sendo 1 identificado como gerado
- **AND** abaixo da tabela aparece uma nota explicando que esses jogadores completam um elenco oficial incompleto nas fontes

#### Scenario: Elenco sem jogadores gerados
- **WHEN** o visitante abre o modal de uma seleção sem jogadores gerados, como Argentina, Escócia ou Brasil
- **THEN** nenhum jogador aparece marcado como gerado e a nota não é exibida

### Requirement: Carregamento do elenco no modal
Enquanto o elenco carrega, o modal SHALL exibir "Carregando elenco...". Se o carregamento falhar, o modal SHALL exibir "Não foi possível carregar o elenco." no lugar da tabela, mantendo o cabeçalho com os dados da seleção.

#### Scenario: Carregando o elenco
- **WHEN** o visitante abre o modal e o elenco ainda não foi carregado
- **THEN** o modal exibe o cabeçalho da seleção e "Carregando elenco..." no lugar da tabela

#### Scenario: Falha ao carregar o elenco
- **WHEN** a consulta do elenco falha
- **THEN** o modal exibe "Não foi possível carregar o elenco." no lugar da tabela
- **AND** o cabeçalho com bandeira, nome, grupo, técnico e ranking continua visível
- **AND** o modal pode ser fechado normalmente
