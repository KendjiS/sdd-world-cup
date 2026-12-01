# Design

## Context

O que já existe e é reaproveitado (motivação em proposal.md):

- **Entidade e seed:** `Models/RankingFifa` tem `Posicao`, `NomeSelecao`, `Pontos` (decimal 7,2) e `SelecaoId?`. Ela é carregada de `Data/Seed/ranking.json`. Conferido nesta proposta: as 98 entradas são idênticas a `./fontes/copa2026_ranking_fifa.txt`, e 41 estão vinculadas a seleções. Os 7 participantes sem entrada (BIH, CPV, CUW, GHA, KSA, NZL, UZB) têm `RankingFifa` ausente, como já exige o requisito "Ranking FIFA" do `seed-data`.
- **Serviço:** `IRankingFifaService.ObterTopAsync` atende o Top 10 da Landing Page. O serviço usa `IDbContextFactory`, no mesmo padrão dos demais.
- **Componentes compartilhados:**
  - `BandeiraSelecao`: API de bandeiras da FIFA com fallback para o código; tamanhos xs, sm, md e lg;
  - `FormatoPtBr`: formatação pt-BR;
  - o tema escuro em `wwwroot/css/portal.css`: variáveis `--pc-*` e Bootstrap reconfigurado, com `.pc-page`, `.pc-page-header` e `.pc-empty`.
- **Referência de página:** `Pages/Selecoes/Equipes.razor`, com `InteractiveServer`, estado de carga e erro, e busca com lógica pura em `FiltroSelecoes` (normalização sem acentos).
- **Navegação:** o menu (`PortalNavbar`) e o rodapé já têm o link `ranking`.
- **Testes:** xUnit sem bUnit. Os testes cobrem serviços e lógica pura sobre o banco real de seed (`BancoDeTeste`). A interface é verificada manualmente.

## Goals / Non-Goals

**Goals:**
- Página `/ranking` fiel ao protótipo, composta por componentes pequenos e reutilizáveis.
- Uma única consulta no serviço, que devolve a lista já pronta para exibição: participantes, posição oficial e grupo.
- Busca instantânea sem ida ao banco.

**Non-Goals:**
- Alterar o esquema, o seed ou `ranking.json`. Isso não é necessário, porque os dados já estão corretos.
- Exibir as 57 seleções não classificadas.
- Paginação. A lista tem 48 linhas, e o protótipo não pagina.
- Refatorar `FiltroTime` (página Seleções) para usar o novo `CampoBusca`. Isso fica para uma change própria.

## Decisions

### 1. Consulta partindo de `Selecoes` com junção à esquerda em `RankingFifa`
Nova operação em `IRankingFifaService`:

```csharp
Task<IReadOnlyList<RankingParticipanteDto>> ObterParticipantesAsync(CancellationToken ct = default);

public sealed record RankingParticipanteDto(
    int? Posicao, string Nome, string CodigoFifa, decimal? Pontos, string Grupo);
```

- A consulta parte das 48 `Selecoes`, com `Grupo.Codigo` e a entrada do ranking vinculada (`RankingFifa.SelecaoId`), se houver.
- **Ordem:** primeiro as que têm posição, em ordem crescente; depois as que não têm, por nome, com comparação pt-BR (`FormatoPtBr.Cultura`). A ordenação é feita em memória, porque são só 48 itens e o SQLite não ordena com cultura.
- **Nome exibido:** vem de `Selecao.Nome` (ex.: "RD Congo"), e não de `RankingFifa.NomeSelecao` (ex.: "ReD do Congo"). Assim o nome fica consistente com as páginas de Seleções e Grupos.
- **Alternativa descartada:** partir de `RankingFifa` filtrando `SelecaoId != null`. Ela perderia os 7 participantes sem entrada, que o usuário decidiu exibir.

### 2. Busca em memória com normalização compartilhada
- `FiltroRanking` (lógica pura, em `Pages/Ranking`) prepara cada item com o nome normalizado uma única vez. Depois filtra por nome normalizado ou código FIFA, sem diferenciar maiúsculas. É o mesmo comportamento do `FiltroSelecoes`.
- A normalização vai para `Components/Shared/TextoBusca.Normalizar`. `FiltroSelecoes.Normalizar` passa a delegar para ela. Isso evita duplicar código e evita que a página Ranking dependa de uma classe da página Seleções. Os testes existentes de `FiltroSelecoes` garantem que nada mudou.
- **Alternativa descartada:** chamar `FiltroSelecoes.Normalizar` direto do Ranking. Isso criaria um acoplamento entre capacidades.

### 3. Decomposição dos componentes (`Components/Pages/Ranking/`)

| Componente | Responsabilidade |
|---|---|
| `RankingPagina.razor` | `@page "/ranking"`, `InteractiveServer`, `PageTitle`, cabeçalho; carga, erro e estado da busca; aplica `FiltroRanking`. Único que injeta o serviço. |
| `RankingTop3.razor` | Recebe os 3 primeiros com posição e renderiza a grade de 3 `RankingTop3Card`. É uma grade Bootstrap: `row row-cols-1 row-cols-sm-3 g-3`. |
| `RankingTop3Card.razor` | Card com medalha, bandeira (`BandeiraSelecao` lg), nome e "X pontos". Recebe `Lugar` (1, 2 ou 3), que define a medalha e a classe de cor ouro, prata ou bronze. |
| `RankingTabela.razor` | `card` com o cabeçalho (título + `CampoBusca`), `table-responsive` com `<thead>` e as linhas; mensagem "Nenhuma seleção encontrada.". Recebe `Itens` (filtrados), `PontosLider` e o `Texto` da busca (two-way). |
| `RankingLinha.razor` | Uma `<tr>`: posição ou "—", bandeira (xs) e nome, barra e chip de pontos ou "—", badge "Grp X". Classes `rank-1`, `rank-2` e `rank-3` pela posição. |
| `Shared/CampoBusca.razor` | Input de busca com ícone e `Texto`/`TextoChanged`, mais os parâmetros `Placeholder` e `AriaLabel`. É genérico, para outras páginas reaproveitarem. |

- **Por que separar Top 3 e card:** o card é a unidade visual reutilizável (pode servir a outros pódios), e o Top 3 cuida só do layout.
- **Por que `PontosLider` é passado à tabela:** a barra é relativa ao 1º do ranking completo, e não ao 1º do resultado filtrado. Assim, filtrar não faz a barra "encher".

### 4. Formatação
- `FormatoPtBr.Pontos(decimal)` retorna `ToString("N2", pt-BR)`, por exemplo "1.877,72".
- **Percentual da barra:** `Math.Round(pontos / lider * 100)`, calculado em `RankingLinha`. Para um item sem pontos, a barra não é renderizada.

### 5. Estilo e contraste
- O estilo usa Bootstrap (`card`, `table`, `badge`, grid) com CSS isolado (`.razor.css`), no mesmo padrão das demais páginas. Não entra nenhum framework novo.
- **Tabela:** as variáveis `--bs-table-color`, `--bs-table-bg`, `--bs-table-border-color` e `--bs-table-hover-*` são redefinidas com as cores `--pc-*` claras sobre fundo escuro. Isso garante que nenhum texto herde a cor escura padrão do `.table`.
- **Destaques:** posições em `--pc-txt-soft`; nomes em `--pc-txt`; chip de pontos com fundo translúcido azul e texto `--pc-blue-lt`. As linhas `rank-1`, `rank-2` e `rank-3` recebem fundo translúcido ouro, prata ou bronze e a posição em `--pc-gold-lt`, prata clara ou bronze claro, todos com contraste AA.
- **Cards do Top 3:** usam os mesmos `rgba` e bordas do protótipo, que são decorativos. O texto fica em `--pc-txt` e `--pc-txt-soft`.
- **Medalhas:** os emojis levam `aria-hidden`, e o card tem um rótulo acessível ("1º lugar").
- **Texto secundário (desvio intencional do protótipo):** o protótipo usa `text-muted` na nota de rodapé. No portal, essa cor é `--pc-txt-muted` (#5a7ea8), que dá cerca de 3,9:1 sobre `--pc-bg` (#151f2e), abaixo do mínimo AA de 4,5:1.
  - Nesta página, todo texto secundário usa `--pc-txt-soft` (#9ab5d8, cerca de 9:1). Isso inclui a nota de rodapé, os "—" de posição e pontuação, o texto de exemplo da busca (`::placeholder`) e a mensagem "Nenhuma seleção encontrada.".
  - `--pc-txt-muted` não é usado para texto nesta página.
- **Azul do chip de pontos e do badge "Grp X" (constatado no apply):** sobre o card, `--pc-blue-lt` dá 3,9:1 no chip e 4,4:1 no badge. Nesta tabela os dois usam `#8cc4f9`, com pelo menos 5,1:1 no pior caso (linha destacada do 1º lugar). A cor global `.badge-group` não é alterada.

## Risks / Trade-offs

- [Barra relativa ao líder pode parecer "cheia" para quase todas as linhas (de 94% a 100% no topo)] → É o comportamento do protótipo e reflete a escala real dos pontos FIFA. Fica aceito.
- [Nome diferente entre o arquivo do ranking e o cadastro de seleções (ex.: "ReD do Congo")] → A página exibe `Selecao.Nome`. O vínculo pelo código FIFA já foi resolvido no seed.
- [Sem bUnit, a renderização não tem teste automatizado] → A lógica fica em código puro e testado (`FiltroRanking`, serviço, formatação). A conferência visual é uma tarefa explícita.
- [O arquivo oficial do ranking tem uma linha sem tab entre o nome e a pontuação (linha 39)] → O teste de conferência usa um parsing por "número inicial / número decimal final / nome no meio" (tarefa 1.1). O arquivo oficial não é alterado.
- [Cores do protótipo abaixo do contraste AA no texto secundário] → Usar `--pc-txt-soft`, conforme a decisão 5.
- [Mudança em `FiltroSelecoes` (delegação) atinge outra página] → O comportamento é idêntico e fica coberto pelos `FiltroSelecoesTests` existentes.

## Migration Plan

Não há migração de banco. A entrega é só de código. Rollback: reverter os commits da change.
