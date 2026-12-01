# Tasks

## 1. Dados e serviço

- [x] 1.1 Adicionar em `PortalCopa26.Tests` um teste que lê `fontes/copa2026_ranking_fifa.txt` (localizado subindo a partir do diretório de testes) e confere que o ranking carregado pelo seed tem as mesmas 98 posições, nomes e pontos.
  - Regra de parsing: ignorar a linha de cabeçalho; a posição é o número inteiro do início da linha; a pontuação é o número decimal do fim da linha (ponto como separador decimal, cultura invariante); o nome é o texto entre os dois, sem espaços nem tabs nas pontas.
  - A regra precisa aceitar linhas sem separador entre o nome e a pontuação. É o caso da linha 39, `República Tcheca1510.15`.
  - O arquivo em `./fontes` é fonte oficial e SHALL NOT ser alterado para fazer o teste passar.

  Verificação: `dotnet test` passa, e o teste encontra 98 linhas, com República Tcheca na posição 39 e 1510,15 pontos.
- [x] 1.2 Criar o record `RankingParticipanteDto(int? Posicao, string Nome, string CodigoFifa, decimal? Pontos, string Grupo)` em `Models/Dtos/RankingItemDto.cs`. Verificação: o projeto compila.
- [x] 1.3 Implementar `ObterParticipantesAsync` em `IRankingFifaService`/`RankingFifaService` conforme o design, decisão 1. Verificação: novos testes em `RankingFifaServiceTests` passam, conferindo que:
  - a lista tem 48 itens;
  - o 1º item é Argentina, posição 1, 1877,72, grupo J;
  - o Brasil tem posição 6 e grupo C;
  - o Canadá tem posição 24;
  - a Itália está ausente;
  - os 7 últimos itens são Arábia Saudita, Bósnia e Herzegovina, Cabo Verde, Curaçao, Gana, Nova Zelândia e Uzbequistão, com posição e pontos nulos e com o grupo preenchido;
  - a RD Congo aparece com o nome "RD Congo".

## 2. Busca e formatação

- [x] 2.1 Extrair a normalização para `Components/Shared/TextoBusca.Normalizar` e fazer `FiltroSelecoes.Normalizar` delegar para ela. Verificação: os `FiltroSelecoesTests` existentes continuam passando.
- [x] 2.2 Criar `Components/Pages/Ranking/FiltroRanking.cs` (`Preparar` e `Aplicar` por nome normalizado ou código FIFA). Verificação: testes em `FiltroRankingTests` passam:
  - "franca" retorna só a França (posição 3);
  - "bra" retorna só o Brasil;
  - "gana" retorna Gana sem posição;
  - "italia" retorna vazio;
  - texto vazio retorna os 48 itens, na ordem original.
- [x] 2.3 Adicionar `FormatoPtBr.Pontos(decimal)` ("N2" pt-BR). Verificação: um teste confere que 1877.72m vira "1.877,72" e 1870.70m vira "1.870,70".

## 3. Componentes da página

- [x] 3.1 Criar `Components/Shared/CampoBusca.razor` e `.razor.css` (ícone, input `type="search"`, `Texto`/`TextoChanged`, `Placeholder`, `AriaLabel`) no visual `search-bar` do protótipo, com texto claro. Verificação: o projeto compila e o componente é usado na tarefa 3.4.
- [x] 3.2 Criar `RankingTop3Card.razor` e `.razor.css`: medalha (`aria-hidden`), `BandeiraSelecao` lg, nome e "X pontos", com cores ouro, prata e bronze pelo `Lugar` e rótulo acessível "Nº lugar". Verificação: inspeção visual na tarefa 4.1.
- [x] 3.3 Criar `RankingTop3.razor` e `.razor.css`: grade responsiva com os 3 primeiros itens com posição. Verificação: inspeção visual na tarefa 4.1.
- [x] 3.4 Criar `RankingLinha.razor`, `RankingTabela.razor` e seus `.razor.css`:
  - colunas #, Seleção, Pontuação FIFA e Grupo;
  - barra relativa a `PontosLider`;
  - "—" para os itens sem posição;
  - classes `rank-1`, `rank-2` e `rank-3`;
  - "Nenhuma seleção encontrada.";
  - variáveis `--bs-table-*` com cores claras sobre fundo escuro;
  - `table-responsive`.

  Verificação: inspeção visual na tarefa 4.1.
- [x] 3.5 Criar `RankingPagina.razor` e `.razor.css`:
  - `@page "/ranking"`, `InteractiveServer`, `PageTitle` "Ranking FIFA — PortalCopa26";
  - cabeçalho com título e resumo;
  - mensagens "Carregando ranking…" e de erro;
  - texto secundário (nota de rodapé, "—", texto de exemplo da busca e "Nenhuma seleção encontrada.") em `--pc-txt-soft`, nunca em `--pc-txt-muted` (design, decisão 5);
  - Top 3, tabela com a busca ligada a `FiltroRanking` e nota de rodapé.

  Verificação: `dotnet build` sem avisos novos, e `/ranking` abre a página em vez de NotFound.

## 4. Verificação integrada

- [x] 4.1 Rodar a aplicação e conferir em `/ranking`, comparando lado a lado com `../prototipo/ranking.html`:
  - o link "Ranking" do menu fica ativo;
  - o Top 3 mostra Argentina, Espanha e França com medalhas e cores;
  - a tabela tem 48 linhas e o Brasil aparece na posição 6, "1.765,86", "Grp C";
  - as 7 últimas linhas aparecem com "—";
  - as bandeiras carregam e o fallback mostra o código;
  - a busca funciona ("franca", "bra", "italia") sem alterar o Top 3;
  - a nota de rodapé aparece;
  - os textos são claros e legíveis, e a nota de rodapé, os "—" e o texto de exemplo da busca atingem 4,5:1 no verificador de contraste do DevTools;
  - em 375px de largura, o layout funciona e a tabela rola na horizontal;
  - o link "Ranking completo" da Landing Page abre a página.
- [x] 4.2 Rodar `dotnet test` na solução. Verificação: todos os testes passam, os novos e os existentes.

## Workflow follow-up

- Revisar a change com `/sdd-review` antes do apply.
- Arquivar a change após a implementação e a verificação (`/openspec-archive-change`).
