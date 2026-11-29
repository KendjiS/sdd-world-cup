# Tasks

## 1. Modelo de dados: indicador de gerado e campos opcionais

- [x] 1.1 Alterar `Models/Jogador.cs` e `Data/Configurations/JogadorConfiguration.cs`, e verificar com `dotnet build`, corrigindo os usos de `Idade` e `Gols` que deixarem de compilar:
  - adicionar `bool Gerado`, com `HasDefaultValue(false)`;
  - mudar `Idade` e `Gols` para `int?`.
- [x] 1.2 Criar a migração `AjustarJogadoresComplemento` com `dotnet ef migrations add`. Verificar que:
  - ela só adiciona a coluna `Gerado` (INTEGER NOT NULL DEFAULT 0) e torna `Idade` e `Gols` anuláveis em `Jogadores`;
  - o snapshot foi atualizado.
- [x] 1.3 Adicionar teste em `PortalCopa26.Tests` confirmando que, após o seed, todos os jogadores do `jogadores.json` estão com `Gerado = false` e mantêm idade e gols preenchidos; verificar com `dotnet test`

## 2. Complemento dos elencos (oficiais primeiro, gerados só no que faltar)

- [x] 2.1 Em `tools/seed-generator/gerar_seed.py`, ler `fontes/selecoes_jogadores_convocados.txt` e calcular os complementos oficiais:
  - apenas para as seleções com menos de 26 jogadores no arquivo principal;
  - incluir cada convocado cujo nome exato não esteja no arquivo principal da seleção. A comparação é só pelo nome, sem normalizar acentos e sem considerar a posição. O nome e a posição são copiados como estão nos convocados;
  - gravar `idade` e `gols` `null` e `gerado` false;
  - preencher `participacoesCopas` com `ler_copas_site_js` (nome normalizado), usando 0 quando não houver;
  - falhar, listando os casos, se o mesmo nome normalizado aparecer duas vezes na seleção, exceto os pares da lista de exceções explícita do script (hoje só Ederson e Éderson, no Brasil).

  Verificar que:
  - o resultado tem 9 oficiais: BRA 4 (Ederson Goleiro, Marquinhos, Ibañez, Casemiro), SCO 4 e USA 1 (Mark McKenzie);
  - Findlay Curtis, Ben Gannon-Doak, Brenden Aaronson, Logan Rogerson, Eli Just e Ben Old **não** entram como complementos;
  - Marquinhos e Casemiro saem com 3 Copas.
- [x] 2.2 No mesmo script, gerar os complementos restantes só para as seleções que ainda tenham menos de 26:
  - usar `random.Random(2026)`;
  - nomes de listas por país (USA e NZL);
  - escolher a posição de maior déficit em relação ao alvo de 3 goleiros, 9 defensores, 8 meio-campistas e 6 atacantes, com empate decidido na ordem Goleiro → Atacante;
  - idade de 20 a 34, gols de 0 a 3, `participacoesCopas` 0 e `"gerado": true`.

  Gravar oficiais e gerados em `Data/Seed/jogadores_complementares.json`. Exigir no mínimo 26 por seleção e exatamente 27 no Brasil.

  Verificar:
  - rodando o script duas vezes, a saída é idêntica: 11 registros, 9 oficiais e 2 gerados (USA 1, NZL 1);
  - o `jogadores.json` não mudou.
- [x] 2.3 Garantir que `jogadores_complementares.json` é copiado para a saída da mesma forma que os outros JSON de seed (conferir o `.csproj`); verificar que o arquivo existe em `bin/.../Data/Seed` após `dotnet build`
- [x] 2.4 Adicionar ao `DatabaseSeeder` a etapa idempotente `CompletarElencosAsync`:
  - executada em todo início, depois da carga de jogadores e dentro da transação de `SeedAsync`;
  - ajustar o record `JogadorSeed` para `Idade` e `Gols` anuláveis e o campo `Gerado`.

  A etapa percorre a união das seleções do arquivo de complementos com as seleções que têm `Gerado = true` no banco. Para cada uma, em ordem:
  1. inserir os oficiais do arquivo ausentes por nome exato;
  2. se os não gerados somarem 26 ou mais, remover todos os gerados da seleção;
  3. se ainda houver menos de 26, inserir os gerados ausentes até 26.

  A etapa registra no log quantos inseriu e quantos removeu, e soma o total na contagem de `SeedAsync`. O log "Seed já aplicado" só aparece quando nada foi alterado
- [x] 2.5 Testes do seed, verificados com `dotnet test`:
  - (a) todas as 48 seleções têm no mínimo 26 jogadores, o Brasil tem 27 e as demais 26;
  - (b) a Escócia não tem gerados e inclui Scott McTominay, Meio-campista, com idade e gols nulos e 0 Copas;
  - (c) o Brasil tem Ederson Goleiro e Éderson Meio-campista como jogadores distintos, e inclui Roger;
  - (d) a Nova Zelândia tem exatamente 1 gerado, e os Estados Unidos têm Mark McKenzie, não gerado, e exatamente 1 gerado;
  - (e) a Argentina não tem complementos e inclui Lionel Messi, Atacante, 38, 20 gols;
  - (f) rodar o seed de novo não insere nem remove nenhum jogador;
  - (g) um banco com `Jogadores` populada só com o arquivo principal (apagando os complementos antes de reexecutar) recebe os 11 complementos sem alterar os existentes;
  - (h) uma seleção com gerados que recebe oficiais até somar 26 tem os gerados removidos no início seguinte, sem alterar os oficiais;
  - (i) uma seleção com gerados que não aparece mais no arquivo de complementos e tem 26 oficiais tem os gerados removidos;
  - (j) nenhuma seleção tem nome repetido. Findlay Curtis aparece uma única vez na Escócia, como Atacante;
  - (k) Marquinhos, do Brasil, tem 3 participações em Copas.

## 3. Serviço de seleções

- [x] 3.1 Criar `Models/Dtos/SelecaoDtos.cs`, e verificar com `dotnet build`:
  - `SelecaoResumoDto(CodigoFifa, Nome, Grupo, Tecnico, int? RankingFifa)`;
  - `JogadorDto(Nome, string Posicao, int? Idade, int? Gols, ParticipacoesCopas, Gerado)`.
- [x] 3.2 Criar em `Models/PosicaoExtensions.cs` o método de extensão `Posicao.ParaTexto()`, que retorna "Goleiro", "Defensor", "Meio-campista" ou "Atacante". Adicionar teste dos quatro valores, com atenção a `MeioCampista` → "Meio-campista", e verificar com `dotnet test`
- [x] 3.3 Criar `Services/ISelecaoService.cs` e `Services/SelecaoService.cs`, no padrão de `IDbContextFactory` e `AsNoTracking`:
  - `ObterSelecoesAsync` ordena pelo nome em memória, com `StringComparer.Create(pt-BR, ignoreCase: true)`;
  - `ObterElencoAsync(codigoFifa)`:
    - ordena em memória pelo valor do enum `Posicao` (Goleiro → Atacante) e depois pelo nome, com o mesmo comparador pt-BR;
    - converte a posição com `ParaTexto()`;
    - retorna lista vazia para código inexistente.

  Registrar em `AddPortalCopaServices` e verificar com `dotnet build`
- [x] 3.4 Testes do serviço, verificados com `dotnet test`:
  - 48 seleções, a primeira é "África do Sul";
  - Brasil: Grupo C, técnico Carlo Ancelotti, ranking 6;
  - Nova Zelândia: ranking nulo;
  - elenco da Argentina com 26 jogadores, ordenado por posição e nome;
  - elenco do Brasil com 27 jogadores, com "Éderson" na ordem alfabética entre os Meio-campistas, e não no fim;
  - código "XXX" retorna elenco vazio.

## 4. Busca e filtro

- [x] 4.1 Criar `Components/Pages/Selecoes/FiltroSelecoes.cs` com as funções puras `Normalizar(texto)` e `Aplicar(lista, texto, grupo)`:
  - `Normalizar` aplica FormD, remove os diacríticos e faz `ToLowerInvariant`;
  - `Aplicar` recebe a lista de pares (`SelecaoResumoDto`, nome normalizado) e procura no nome normalizado e no código FIFA;
  - combina com o grupo por E lógico;
  - grupo nulo ou vazio significa "Todos".
- [x] 4.2 Testes de `FiltroSelecoes` sobre a lista real do serviço, verificados com `dotnet test`:
  - "escocia" → Escócia;
  - "bra" → inclui Brasil;
  - grupo "C" → 4 seleções;
  - grupo "J" + "brasil" → vazio;
  - texto vazio e sem grupo → 48.

## 5. Página e componentes

- [x] 5.1 Criar `Components/Pages/Selecoes/Equipes.razor`:
  - `@page "/selecoes"`, `InteractiveServer`, `PageTitle` "Equipes — PortalCopa26";
  - cabeçalho `pc-page-header` com "Equipes" e "48 seleções participantes da Copa do Mundo FIFA 2026";
  - após carregar, montar uma vez a lista de pares com o nome normalizado por `FiltroSelecoes.Normalizar`;
  - estados de carregando, erro ("Não foi possível carregar as seleções. Recarregue a página para tentar novamente.") e "Nenhuma seleção encontrada.".

  Verificar abrindo `/selecoes` no navegador, com o link "Seleções" destacado
- [x] 5.2 Criar `FiltroTime.razor` com `FiltroTime.razor.css`, que traz a `.search-bar` portada de `../prototipo/css/site.css`:
  - campo de busca com o ícone de lupa (SVG inline copiado de `../prototipo/equipes.html`) e o placeholder "Buscar seleção...", atualizando a cada tecla (`@bind:event="oninput"`);
  - botões `.filter-btn` "Todos" e "Grp A" a "Grp L", com um único ativo.

  Verificar no navegador que "Grp C" mostra 4 cards e que "Todos" volta a 48
- [x] 5.3 Criar `CartaoTime.razor` com `CartaoTime.razor.css`, portado de `.team-card` do protótipo:
  - `BandeiraSelecao` tamanho `lg`, nome e "Grupo X · [BRA]" com badge;
  - `role="button"`, `tabindex="0"` e abertura por clique ou Enter;
  - grade `.team-grid` em `Equipes.razor.css`.

  Verificar em largura de desktop e de celular contra `../prototipo/equipes.html`
- [x] 5.4 Criar `TabelaElencoTime.razor` com `TabelaElencoTime.razor.css`, que traz as cores de posição:
  - colunas Jogador, Posição, Idade, Gols (dourado) e Copas;
  - "—" quando idade ou gols forem nulos;
  - badge "gerado" nos jogadores complementares gerados e nota de rodapé só quando houver algum gerado.

  Verificar:
  - a Nova Zelândia mostra 1 marcado e a nota;
  - a Escócia mostra "—" em idade e gols de Scott McTominay e nenhuma marcação;
  - a Argentina não mostra nenhuma marcação.
- [x] 5.5 Criar `ModalTime.razor` com `ModalTime.razor.css`:
  - marcação de modal do Bootstrap controlada por estado, com cabeçalho de bandeira, nome e o subtítulo "Grupo X · Técnico: Y · Ranking FIFA #N", ou "Ranking FIFA: —" quando não houver posição;
  - contêiner com `role="dialog"`, `aria-modal="true"`, `aria-labelledby` no `id` do título e `tabindex="-1"`;
  - `FocusAsync` no contêiner, chamado em `OnAfterRenderAsync` na primeira renderização após abrir;
  - elenco carregado por `ObterElencoAsync` ao abrir. Enquanto carrega, mostra "Carregando elenco..." com `spinner-border spinner-border-sm`. Em caso de falha, mostra `alert alert-warning` com "Não foi possível carregar o elenco.", mantendo o cabeçalho;
  - fechamento por `btn-close` (`aria-label="Fechar"`), por clique no backdrop e por Esc;
  - ao fechar, devolver o foco ao card que abriu o modal. O `CartaoTime` expõe seu `ElementReference`, e o `Equipes.razor` chama `FocusAsync` nele.

  Verificar no navegador:
  - o Brasil mostra "Grupo C · Técnico: Carlo Ancelotti · Ranking FIFA #6" e 27 jogadores;
  - a Nova Zelândia mostra "Ranking FIFA: —";
  - os três modos de fechar funcionam e mantêm a busca e o filtro;
  - ao abrir, o foco vai para o modal e o Esc fecha sem precisar clicar antes;
  - ao fechar, o foco volta para o card.

## 6. Verificação final

- [x] 6.1 Rodar `dotnet test` completo e confirmar que todos os testes passam
- [x] 6.2 Iniciar a aplicação sobre o banco real que já existe e confirmar que:
  - a migração foi aplicada;
  - `Jogadores` tem 1.249 linhas: 1.238 do arquivo principal, 9 complementos oficiais e 2 com `Gerado = 1`.

  Reiniciar e confirmar que a contagem não muda e que o log não mostra inserções nem remoções
- [x] 6.3 Comparar `/selecoes` lado a lado com `../prototipo/equipes.html` e registrar nesta tarefa as diferenças aceitas:
  - o link do menu se chama "Seleções", enquanto o título da página e o da aba são "Equipes";
  - a coluna "Copas" é mantida;
  - o badge "gerado" e a nota de rodapé;
  - "—" em idade e gols sem informação;
  - os estados de carregamento e de erro do elenco no modal;
  - posição por extenso ("Goleiro", "Meio-campista"), com cabeçalho "Posição" no lugar de "Pos." e das siglas GK/DF/MF/AT;
  - modal mais largo (`modal-lg`) e com rolagem interna, porque mostra o elenco completo de 26 ou 27 jogadores (no protótipo, 4 por seleção).

  Verificado em 29/11/2026 com Edge headless em 1366×900 e 390×844. A grade de cards segue o protótipo, com 1 coluna no celular, e a regra de 2 colunas foi removida.
