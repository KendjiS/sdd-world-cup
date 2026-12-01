# ranking-page Specification

## Purpose

Define a página Ranking FIFA do PortalCopa26: a consulta da posição e da pontuação FIFA oficiais das seleções participantes da Copa do Mundo FIFA 2026, com destaque das três primeiras posições, grupo de cada seleção e busca.

## Requirements

### Requirement: Página de ranking
A URL `/ranking`, acessada pelo link "Ranking" do menu principal, SHALL exibir o título "Ranking FIFA" e o resumo "Classificação oficial das seleções participantes da Copa do Mundo FIFA 2026". O título da aba do navegador SHALL ser "Ranking FIFA — PortalCopa26". Os dados SHALL vir somente do ranking e das seleções gravados no banco, que são carregados das fontes oficiais.

#### Scenario: Abertura da página
- **WHEN** um visitante abre `/ranking`
- **THEN** a página exibe o título "Ranking FIFA" e o resumo "Classificação oficial das seleções participantes da Copa do Mundo FIFA 2026"
- **AND** o link "Ranking" do menu aparece destacado

#### Scenario: Acesso pela Landing Page
- **WHEN** o visitante clica em "Ranking completo" no gráfico do ranking da Landing Page
- **THEN** a página `/ranking` é aberta

#### Scenario: Carregamento em andamento
- **WHEN** a página é aberta e o ranking ainda está sendo consultado
- **THEN** a página exibe a mensagem "Carregando ranking…" no lugar do Top 3 e da tabela

#### Scenario: Falha ao carregar
- **WHEN** a consulta do ranking falha
- **THEN** a página exibe uma mensagem de erro pedindo para recarregar, em vez do Top 3 e da tabela

### Requirement: Seleções exibidas no ranking
A tabela SHALL listar as 48 seleções participantes e nenhuma outra.
- As participantes presentes nas fontes do ranking SHALL aparecer primeiro, em ordem crescente da posição oficial, que é mantida e não renumerada.
- As participantes ausentes das fontes SHALL aparecer em seguida, em ordem alfabética, com "—" na posição e na pontuação.

#### Scenario: Somente participantes
- **WHEN** a página é aberta sem busca
- **THEN** a tabela tem 48 linhas
- **AND** a Itália, 12ª no ranking mas não classificada, não aparece

#### Scenario: Posição oficial preservada
- **WHEN** a linha do Brasil é exibida
- **THEN** ela mostra a posição 6, embora a Itália, 12ª, não esteja na tabela
- **AND** a linha do Canadá mostra a posição 24

#### Scenario: Participantes sem posição no ranking
- **WHEN** a página é aberta sem busca
- **THEN** as 7 últimas linhas são Arábia Saudita, Bósnia e Herzegovina, Cabo Verde, Curaçao, Gana, Nova Zelândia e Uzbequistão, nessa ordem
- **AND** cada uma mostra "—" na posição e na pontuação, sem barra de pontuação, e mostra seu grupo

### Requirement: Colunas da tabela
A tabela "Ranking completo — Participantes Copa 2026" SHALL ter as colunas #, Seleção, Pontuação FIFA e Grupo. Cada linha SHALL mostrar a posição, a bandeira e o nome da seleção, a pontuação no formato pt-BR com duas casas decimais e o grupo no formato "Grp X". A pontuação SHALL vir acompanhada de uma barra cujo preenchimento é proporcional à pontuação do 1º colocado.

#### Scenario: Conteúdo de uma linha
- **WHEN** a linha da Argentina é exibida
- **THEN** ela mostra a posição 1, a bandeira e o nome "Argentina", a pontuação "1.877,72", a barra totalmente preenchida e "Grp J"

#### Scenario: Barra proporcional
- **WHEN** a linha do Brasil, com 1.765,86 pontos, é exibida
- **THEN** a barra de pontuação está preenchida em 94% (1.765,86 ÷ 1.877,72, arredondado)

### Requirement: Destaque das três primeiras posições
Acima da tabela, a página SHALL exibir três cards com as posições 1, 2 e 3 do ranking oficial, em ordem. Cada card SHALL mostrar a medalha (🥇, 🥈 ou 🥉), a bandeira, o nome e a pontuação seguida de "pontos". Os cards SHALL ter cores de destaque ouro, prata e bronze. As linhas dessas três posições na tabela também SHALL ter destaque visual próprio.

#### Scenario: Top 3
- **WHEN** a página é aberta
- **THEN** os cards mostram 🥇 Argentina "1.877,72 pontos", 🥈 Espanha "1.874,71 pontos" e 🥉 França "1.870,70 pontos"
- **AND** as linhas da Argentina, da Espanha e da França na tabela aparecem destacadas

#### Scenario: Top 3 não muda com a busca
- **WHEN** o visitante busca "brasil"
- **THEN** os três cards do Top 3 continuam exibidos sem alteração

### Requirement: Busca no ranking
O cabeçalho da tabela SHALL ter um campo de busca com o texto de exemplo "Buscar...". A busca SHALL filtrar as linhas cujo nome ou código FIFA contenha o texto digitado, sem diferenciar maiúsculas, minúsculas ou acentos, e sem recarregar a página. Cada linha filtrada SHALL manter sua posição oficial. Quando nenhuma seleção corresponder, a tabela SHALL exibir "Nenhuma seleção encontrada.".

#### Scenario: Busca por nome sem acento
- **WHEN** o visitante digita "franca"
- **THEN** a tabela mostra somente a França, na posição 3

#### Scenario: Busca por código FIFA
- **WHEN** o visitante digita "bra"
- **THEN** a tabela mostra somente o Brasil, na posição 6

#### Scenario: Busca por seleção sem posição no ranking
- **WHEN** o visitante digita "gana"
- **THEN** a tabela mostra somente Gana, com "—" na posição e na pontuação e "Grp L"

#### Scenario: Nenhum resultado
- **WHEN** o visitante digita "italia"
- **THEN** a tabela não mostra linhas e exibe "Nenhuma seleção encontrada."

#### Scenario: Limpar a busca
- **GIVEN** que há um texto na busca
- **WHEN** o visitante apaga o texto
- **THEN** voltam a ser exibidas as 48 linhas

### Requirement: Bandeiras oficiais
As bandeiras do Top 3 e da tabela SHALL vir da API pública de imagens da FIFA, pelo código FIFA da seleção, com o nome da seleção como texto alternativo. Quando a imagem não carregar, o código FIFA SHALL aparecer no lugar dela.

#### Scenario: Bandeira exibida
- **WHEN** a linha do Brasil é exibida
- **THEN** a bandeira vem do endereço de bandeiras da FIFA para o código "BRA", com o texto alternativo "Brasil"

#### Scenario: Bandeira indisponível
- **WHEN** a imagem da bandeira não carrega
- **THEN** o código FIFA da seleção aparece no lugar da imagem

### Requirement: Legibilidade no tema escuro
Todos os textos da página SHALL usar cores claras do tema do portal sobre o fundo escuro, com contraste mínimo WCAG AA. Isso vale para o título, o resumo, os cards do Top 3, o cabeçalho e as linhas da tabela, a busca e a nota de rodapé. Nenhum texto SHALL aparecer na cor escura padrão do Bootstrap.

#### Scenario: Tabela legível
- **WHEN** a tabela é exibida
- **THEN** o texto das linhas e do cabeçalho aparece em cor clara sobre fundo escuro, com contraste de pelo menos 4,5:1

#### Scenario: Textos secundários legíveis
- **WHEN** a página exibe a nota de rodapé, o "—" de uma seleção sem posição, o texto de exemplo "Buscar..." ou a mensagem "Nenhuma seleção encontrada."
- **THEN** cada um desses textos tem contraste de pelo menos 4,5:1 com o fundo

### Requirement: Nota de rodapé
Abaixo da tabela, a página SHALL exibir uma nota informando que o ranking é baseado na pontuação FIFA, que lista as seleções participantes da Copa do Mundo FIFA 2026 e que as seleções sem posição no ranking oficial aparecem ao final com "—".

#### Scenario: Nota exibida
- **WHEN** a página é aberta
- **THEN** a nota de rodapé aparece abaixo da tabela, explicando a base do ranking e o significado de "—"

### Requirement: Página responsiva
Em telas estreitas (a partir de 320px), a página SHALL continuar utilizável. Os cards do Top 3 SHALL se reorganizar sem cortar o conteúdo, e a tabela SHALL permitir rolagem horizontal em vez de quebrar o layout.

#### Scenario: Celular
- **WHEN** a página é aberta em uma tela de 375px de largura
- **THEN** os cards do Top 3 e a busca aparecem por inteiro e a tabela pode ser rolada horizontalmente
