# Proposal

## Why

O menu principal e o gráfico da Landing Page ("Ranking completo") já apontam para `/ranking`, mas a página ainda não existe. O ranking FIFA oficial já está carregado no banco, mas hoje só aparece no Top 10 da Landing Page e na posição de cada seleção no modal de Seleções. Esta change cria a página Ranking FIFA, seguindo o protótipo `../prototipo/ranking.html`.

## What Changes

- Nova página em `/ranking`, aberta pelo link "Ranking" do menu. Ela tem:
  - o título "Ranking FIFA";
  - o resumo "Classificação oficial das seleções participantes da Copa do Mundo FIFA 2026";
  - o visual escuro do protótipo, com textos em cores claras e contraste adequado.
- **Destaque do Top 3:** três cards com medalha (🥇🥈🥉), bandeira, nome e pontuação das três primeiras posições do ranking. Cada card tem fundo e borda nos tons ouro, prata e bronze.
- **Tabela "Ranking completo — Participantes Copa 2026":**
  - colunas #, Seleção (bandeira e nome), Pontuação FIFA e Grupo ("Grp X");
  - na coluna de pontuação, uma barra proporcional à pontuação do líder;
  - destaque visual nas linhas das posições 1, 2 e 3.
- **Quem aparece na tabela** (decisões do usuário):
  - Só as seleções participantes da Copa. As 57 entradas do ranking de seleções não classificadas (ex.: Itália) ficam de fora.
  - Cada participante mantém sua posição oficial no ranking. Por exemplo, Brasil aparece como 6º, e não como 5º entre os participantes.
  - Os 7 participantes que não estão em `copa2026_ranking_fifa.txt` aparecem ao final da tabela, com "—" na posição e na pontuação e com o grupo preenchido. São eles: Arábia Saudita, Bósnia e Herzegovina, Cabo Verde, Curaçao, Gana, Nova Zelândia e Uzbequistão. Nenhum valor é inventado para eles.
- **Busca:** campo "Buscar..." que filtra a tabela por nome ou código FIFA, sem diferenciar maiúsculas, minúsculas ou acentos. A busca não recarrega a página e não altera o Top 3.
- **Bandeiras:** vêm da API pública da FIFA, pelo componente compartilhado `BandeiraSelecao`. Quando a imagem falha, aparece o código FIFA no lugar.
- **Nota de rodapé** explicando a base do ranking e o "—" das seleções sem posição.
- **Interface em componentes Razor reutilizáveis:** página, Top 3, card do Top 3, tabela, linha da tabela e campo de busca, em vez de uma única página monolítica.
- **Serviço:** a página consome `IRankingFifaService`, que ganha a consulta da lista de participantes. Nenhum componente acessa o `DbContext`.
- **Dados:** a entidade `RankingFifa` e o seed `ranking.json` já existem. O seed foi conferido e é idêntico a `./fontes/copa2026_ranking_fifa.txt`: são 98 entradas, com 41 vinculadas a seleções participantes. Esta change **não** cria entidade nem migração nova. Ela acrescenta um teste que garante que o ranking carregado continua igual ao arquivo oficial.

## Capabilities

### New Capabilities
- `ranking-page`: a página de consulta do ranking FIFA das seleções participantes, com destaque do Top 3, tabela com posição, seleção, pontuação e grupo, e busca.

### Modified Capabilities
<!-- Nenhuma: os requisitos de dados do ranking (seed-data "Ranking FIFA" e data-model) já cobrem o que a página precisa e não mudam. -->

## Impact

- **Código novo:**
  - `Components/Pages/Ranking/`:
    - `RankingPagina.razor`;
    - `RankingTop3.razor` e `RankingTop3Card.razor`;
    - `RankingTabela.razor` e `RankingLinha.razor`;
    - `FiltroRanking.cs`, com a lógica pura da busca;
    - os estilos isolados `.razor.css` de cada componente;
  - `Components/Shared/CampoBusca.razor` (com `.razor.css`): campo de busca reutilizável;
  - `Components/Shared/TextoBusca.cs`: normalização de texto para busca, sem acentos e em minúsculas.
- **Código alterado:**
  - `Services/IRankingFifaService.cs` e `Services/RankingFifaService.cs`: nova consulta dos participantes;
  - `Models/Dtos/RankingItemDto.cs`: novo record `RankingParticipanteDto`;
  - `Components/Shared/FormatoPtBr.cs`: formatação da pontuação (ex.: "1.877,72");
  - `Components/Pages/Selecoes/FiltroSelecoes.cs`: `Normalizar` passa a delegar para `TextoBusca`, sem mudança de comportamento.
- **Banco:** nenhuma alteração de esquema nem de seed.
- **Testes:** em `PortalCopa26.Tests`, novos testes da consulta de participantes, da busca do ranking e da conferência do seed com o arquivo oficial.
- **Sem novas dependências:** usa Bootstrap 5, EF Core e SQLite, que já estão no projeto.
