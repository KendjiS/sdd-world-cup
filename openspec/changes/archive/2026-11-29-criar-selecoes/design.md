# Design

## Context

- O menu (`PortalNavbar.razor`) já aponta para `/selecoes`, e a spec `portal-layout` fixa o rótulo "Seleções". A rota ainda não existe.
- O banco já contém os 48 técnicos e 1.238 jogadores das fontes oficiais. Eles são carregados de `Data/Seed/jogadores.json`, gerado por `tools/seed-generator/gerar_seed.py` a partir de `fontes/copa2026_selecoes_jogadores.txt`. A entidade `Jogador` (com N:1 para `Selecao`) e a tabela `Jogadores` já existem.
- Quatro elencos estão incompletos no arquivo principal: BRA tem 23, SCO 22, USA 24 e NZL 25.
- `fontes/selecoes_jogadores_convocados.txt` lista os convocados por seleção, com nome, posição e clube, mas sem idade e sem gols. Para as quatro seleções incompletas, ele traz estes jogadores que faltam no arquivo principal:
  - BRA: Ederson (goleiro, Fenerbahçe), Marquinhos, Ibañez e Casemiro;
  - SCO: Soctt McKenna (grafia da fonte), John McGinn, Kenny McLean e Scott McTominay;
  - USA: Mark McKenzie;
  - NZL: nenhum.

  O arquivo principal do Brasil tem "Roger", que não está nos convocados, e "Éderson" (meio-campista, Atalanta), que é outro jogador, diferente do goleiro Ederson.
- O ranking FIFA está em `RankingFifa`, com `SelecaoId` anulável. Sete participantes não aparecem no ranking: CUW, CPV, UZB, NZL, GHA, BIH e KSA.
- O `DatabaseSeeder` carrega cada tabela só se ela estiver vazia. O `DatabaseInitializer` aplica as migrações com `MigrateAsync`.
- Os serviços seguem o padrão `IXxxService` + `XxxService(IDbContextFactory<PortalCopaDbContext>)` e retornam DTOs `record` de `Models/Dtos`. Eles são registrados em `AddPortalCopaServices`.
- As páginas usam `@rendermode InteractiveServer`, as classes `pc-page`, `pc-page-header` e `pc-toolbar`, além de `.filter-btn` em `portal.css` e `BandeiraSelecao` para as bandeiras. O projeto não usa o JavaScript do Bootstrap: o menu mobile funciona só com CSS.
- O enum `Posicao` (`Models/Enums.cs`) usa `Goleiro`, `Defensor`, `MeioCampista` e `Atacante`.

## Goals / Non-Goals

**Goals:**
- Reproduzir `../prototipo/equipes.html`: grade de cards, toolbar com busca e filtros, e modal com cabeçalho e tabela.
- Fazer a busca e o filtro no cliente (circuito Blazor), sem novas consultas ao banco.
- Completar os elencos até no mínimo 26 jogadores, priorizando os nomes oficiais das fontes, de forma determinística e idempotente, inclusive em bancos que já existem.

**Non-Goals:**
- Páginas próprias por seleção (rotas como `/selecoes/BRA`) e estatísticas dos jogadores.
- Editar elencos ou técnicos pela interface.
- Alterar o menu, o rótulo "Seleções" ou outras páginas.
- Gerar técnicos. Os 48 técnicos oficiais já estão carregados, então não há o que gerar.
- Itens do RF-04 (`fontes/copa2026_grupos.txt`) que ficam para changes futuras: confederação, clube, número da camisa, filtro de elenco por posição e indicação de capitão.
- Corrigir erros de grafia das fontes, como "Soctt McKenna". Os nomes são copiados exatamente como estão na fonte.
- Completar idade e gols dos complementos oficiais com outras fontes.

## Decisions

### 1. Localização e nomes dos componentes
Os componentes ficam em `Components/Pages/Selecoes/`, como manda a estrutura do CLAUDE.md, e não em `Components/Times`. Os nomes sugeridos no pedido são mantidos:
- `Equipes.razor` (`@page "/selecoes"`): carrega os dados e guarda o estado de busca, grupo ativo e seleção aberta;
- `FiltroTime.razor`: campo de busca e botões de grupo, com `EventCallback`;
- `CartaoTime.razor`: um card;
- `ModalTime.razor`: o modal;
- `TabelaElencoTime.razor`: a tabela de elenco. É reutilizável em outras telas.

A rota é `/selecoes`, a que o menu e a spec `portal-layout` já usam. O título exibido é "Equipes", como no protótipo e no pedido.

### 2. Serviço com uma consulta para a grade e outra para o modal
`ISelecaoService` tem dois métodos:
- `ObterSelecoesAsync()` retorna `IReadOnlyList<SelecaoResumoDto>` (código, nome, grupo, técnico e posição no ranking) em ordem alfabética do nome em português.
- `ObterElencoAsync(codigoFifa)` retorna `IReadOnlyList<JogadorDto>` (nome, posição, idade, gols, copas e `Gerado`), ordenado por posição (Goleiro → Defensor → Meio-campista → Atacante) e depois por nome.

As duas ordenações por nome são feitas em memória com `StringComparer.Create(new CultureInfo("pt-BR"), ignoreCase: true)`. A ordenação do SQLite não trata acentos: "África" e "Éderson" ficariam no fim.

`JogadorDto.Posicao` é o texto de exibição ("Goleiro", "Defensor", "Meio-campista" ou "Atacante"). A conversão a partir do enum fica em um método de extensão `Posicao.ParaTexto()`, e a ordem por posição usa o valor do enum antes dessa conversão.

O elenco é carregado só quando o modal abre. Carregar tudo de uma vez traria cerca de 1.250 linhas para o circuito sem necessidade.

Alternativa descartada: uma consulta única com `Include(Jogadores)`. É mais simples, mas pesa na carga inicial da página.

### 3. Filtro como função pura testável
A regra da busca e do filtro fica em uma classe estática, `FiltroSelecoes`:
- `Normalizar(texto)` aplica `NormalizationForm.FormD`, remove as marcas diacríticas e faz `ToLowerInvariant()`;
- `Aplicar(lista, texto, grupo)` compara o texto normalizado contra o nome e o código FIFA normalizados, e soma o filtro de grupo com um E lógico.

O nome normalizado não fica no DTO. O `Equipes.razor` monta, uma vez após a carga, uma lista interna de pares (`SelecaoResumoDto`, nome normalizado). O `Aplicar` recebe essa lista. Assim a normalização dos 48 nomes não se repete a cada tecla.

Assim a regra pode ser testada no projeto de testes sem bUnit, que não está no projeto.

### 4. Modal só com Blazor e classes do Bootstrap
O modal usa a marcação do Bootstrap 5 (`modal`, `modal-dialog`, `modal-content`, `modal-header` e `modal-body`) controlada por estado, com `d-block` e um `modal-backdrop`. O JavaScript do Bootstrap não é usado.

Os fechamentos funcionam assim:
- botão de fechar: `btn-close`, com `aria-label="Fechar"`;
- clique no backdrop: o `@onclick` fica no contêiner, e o diálogo usa `@onclick:stopPropagation`;
- Esc: `@onkeydown` no contêiner. Ele tem `tabindex="-1"` e recebe foco via `FocusAsync` em um `ElementReference`, chamado em `OnAfterRenderAsync` na primeira renderização após abrir.

Acessibilidade:
- o contêiner tem `role="dialog"`, `aria-modal="true"` e `aria-labelledby` apontando para o `id` do título com o nome da seleção;
- ao fechar, o foco volta para o card que abriu o modal. O `Equipes.razor` guarda o `ElementReference` do card ativo, exposto pelo `CartaoTime`, e chama `FocusAsync` nele após fechar.

Estados do elenco dentro do modal:
- carregando: "Carregando elenco..." com `spinner-border spinner-border-sm`;
- erro: `alert alert-warning` com "Não foi possível carregar o elenco." Os dados da seleção no cabeçalho continuam visíveis, porque já vieram da grade.

O visual do protótipo (cabeçalho com bandeira grande e subtítulo dourado) vem de um `ModalTime.razor.css`.

Alternativa descartada: `bootstrap.bundle.js` com JSInterop. Acrescenta dependência de JavaScript e sincronização de estado entre Blazor e o Bootstrap só por causa de um modal.

### 5. Estilos
Todos os estilos novos ficam em arquivos `.razor.css` isolados. `portal.css` não é alterado.
- **Grade:** `.team-grid` vai para `Equipes.razor.css` e `.team-card` para `CartaoTime.razor.css`, ambas portadas de `../prototipo/css/site.css`. As cores usam as variáveis `--pc-*` que já existem.
- **Busca:** `.search-bar` é portada de `../prototipo/css/site.css` para `FiltroTime.razor.css`. O ícone de lupa é um SVG inline copiado de `../prototipo/equipes.html`, porque o projeto não usa Bootstrap Icons.
- **Badges de posição:** cores por posição (`.pos-gk`, `.pos-df`, `.pos-mf`, `.pos-fw`) em `TabelaElencoTime.razor.css`.
- **Reutilização:** os filtros usam a `.filter-btn` global e a tabela usa `table table-sm` do Bootstrap.

### 6. Complemento dos elencos: oficiais primeiro, gerados só no que faltar
O `gerar_seed.py` ganha o cálculo dos complementos e grava um novo arquivo, `jogadores_complementares.json`. Cada registro traz `selecao`, `nome`, `posicao`, `idade`, `gols`, `participacoesCopas` e `gerado`.

**Passo 1, complementos oficiais:**
- Lê `fontes/selecoes_jogadores_convocados.txt` só para as seleções com menos de 26 jogadores no arquivo principal.
- Adiciona cada convocado cujo **nome exato** não existe no arquivo principal daquela seleção.
- A comparação é só pelo nome, sem normalizar acentos e sem considerar a posição:
  - Sem normalizar, "Ederson" (goleiro) e "Éderson" (meio-campista) continuam distintos.
  - A posição fica de fora porque 6 jogadores aparecem nos dois arquivos com posições diferentes: SCO Findlay Curtis e Ben Gannon-Doak, USA Brenden Aaronson, NZL Logan Rogerson, Eli Just e Ben Old. Comparar pela posição os duplicaria.
- Quem já está no arquivo principal mantém os dados de lá, inclusive a posição.
- Todos os convocados ausentes são adicionados, mesmo que a seleção passe de 26. É o caso do Brasil, que fica com 27.
- O nome e a posição são copiados como estão nos convocados. `idade` e `gols` ficam `null` e `gerado` fica `false`.
- `participacoesCopas` segue a convenção que o gerador já usa para o arquivo principal. O valor vem de `../prototipo/js/site.js`, pela busca por nome normalizado de `ler_copas_site_js`, e é 0 quando o nome não está lá. Exemplos: Marquinhos 3, Casemiro 3.

**Passo 2, complementos gerados:**
- Só para as seleções que, depois do passo 1, ainda têm menos de 26.
- Usa `random.Random(2026)` com semente fixa, para que o resultado seja reproduzível.
- Os nomes são combinados de listas de nomes e sobrenomes por país.
- Posição: a de maior déficit em relação à distribuição-alvo de 3 goleiros, 9 defensores, 8 meio-campistas e 6 atacantes. O empate é decidido na ordem Goleiro, Defensor, Meio-campista, Atacante.
- Idade de 20 a 34 anos, de 0 a 3 gols, 0 Copas e `gerado: true`.

O resultado esperado tem 11 registros: 9 oficiais (BRA 4, SCO 4, USA 1) e 2 gerados (USA 1, NZL 1).

O `jogadores.json` continua só com o arquivo principal. O gerador valida três coisas:
- cada seleção termina com no mínimo 26 jogadores;
- o Brasil tem 27;
- nenhum nome se repete dentro de uma seleção, comparando pelo nome normalizado (sem acentos e sem diferenciar maiúsculas). A única exceção é o par "Ederson"/"Éderson" do Brasil, que fica em uma lista de exceções explícita no script. Qualquer outra colisão interrompe o gerador e lista os casos.

**`DatabaseSeeder.CompletarElencosAsync`** roda em todo início, depois da carga de jogadores e dentro da mesma transação de `SeedAsync`, inclusive quando `Jogadores` já está populada.

Ela percorre a união de dois conjuntos de seleções:
- as que aparecem em `jogadores_complementares.json`;
- as que têm algum jogador com `Gerado = true` no banco.

Para cada uma, faz três coisas, em ordem:
1. insere os complementos oficiais do arquivo cujo nome ainda não existe na seleção;
2. conta os jogadores não gerados (`Gerado = false`). Se forem 26 ou mais, remove todos os gerados dessa seleção;
3. se ainda houver menos de 26, insere os complementos gerados do arquivo cujo nome ainda não existe, até chegar a 26.

A etapa registra no log quantos jogadores inseriu e quantos removeu. O resultado entra na contagem de `SeedAsync`, para que o log "Seed já aplicado" só apareça quando nenhuma etapa alterou dados. Em um segundo início ela não faz nada, então cumpre a idempotência.

Regra de convivência com fontes futuras: o passo 2 apaga os gerados de uma seleção no início seguinte se ela passar a ter 26 oficiais por qualquer um dos caminhos:
- novos convocados no arquivo de complementos;
- o arquivo de complementos deixar de trazer a seleção, porque o arquivo principal passou a ter 26.

Neste segundo caso, os novos jogadores do arquivo principal só chegam a bancos já populados se a carga de jogadores for refeita. Essa carga incremental fica fora desta change. Nenhum dado oficial é alterado ou removido pela etapa.

Alternativas descartadas:
- Gerar no C# em runtime: o resultado deixaria de ser auditável em arquivo, e os testes ficariam acoplados ao gerador.
- Juntar os complementos no `jogadores.json`: bancos existentes não os receberiam, porque a tabela já está populada.
- Gerar os 10 jogadores ignorando os convocados: inventaria nomes que as fontes oficiais já têm.
- Cortar o Brasil em 26: exigiria escolher arbitrariamente um convocado oficial para deixar de fora.

### 7. Indicador `Gerado` e campos opcionais
- **Modelo:**
  - propriedade `bool Gerado` em `Jogador`, com `HasDefaultValue(false)`;
  - `Idade` e `Gols` passam a `int?`.
- **Migração:** `AjustarJogadoresComplemento`. Os jogadores oficiais que já existem ficam com `Gerado = false` e mantêm idade e gols, sem precisar de backfill.
- **Interface:**
  - no modal, os gerados aparecem com um badge "gerado" e uma nota de rodapé;
  - idade e gols nulos aparecem como "—".

Alternativa descartada: identificar os gerados pelo nome ou por uma lista no código. É frágil e esconde a origem do dado.

Alternativa descartada: gravar 0 em idade e gols quando a fonte não informa. Seria um dado inventado: uma idade 0 é falsa, e 0 gols pode ser falso.

## Risks / Trade-offs

- [Jogadores gerados contrariam a regra "Não gerar dados fictícios" do CLAUDE.md] → É uma exceção explícita do usuário, registrada na proposal. São só 2 jogadores (USA 1, NZL 1), marcados no banco e na interface, e removidos automaticamente quando as fontes completarem o elenco. Os oficiais têm prioridade sobre os gerados.
- [Brasil com 27 jogadores, diferente das outras seleções] → Os 27 vêm das fontes oficiais. A regra passa a ser "no mínimo 26", e o teste fixa o valor 27 para detectar mudanças nas fontes.
- [Nomes com erro de grafia na fonte, como "Soctt McKenna"] → Copiados como estão, conforme a regra de usar só os dados de `./fontes`. A correção é das fontes, fora desta change.
- [Comparação por nome exato pode duplicar um jogador escrito de forma diferente nos dois arquivos, como com e sem acento] → O gerador falha se encontrar o mesmo nome normalizado duas vezes na seleção, fora da lista de exceções explícita, que hoje só tem Ederson e Éderson. Os casos são listados para revisão manual.
- [Posições diferentes entre os dois arquivos das fontes para o mesmo jogador] → Prevalece o arquivo principal, que já está carregado. Harmonizar as fontes fica fora desta change.
- [Idade e gols anuláveis podem quebrar consultas que esperam `int`] → Hoje nenhum código de produção agrega esses campos. O build e os testes da seção 1 detectam os pontos afetados.
- [Normalizar acentos em toda tecla digitada] → São 48 itens, e o nome normalizado é calculado uma vez após a carga (Decisão 3).
- [Foco e Esc no modal sem o JavaScript do Bootstrap] → `FocusAsync` com `tabindex="-1"` resolve o Esc. Não há trap de foco completo, o que é aceitável para um modal só de leitura.

## Migration Plan

1. Aplicar a migração `AjustarJogadoresComplemento`. Isso acontece automaticamente no início, via `MigrateAsync`.
2. A etapa `CompletarElencosAsync` insere os 11 complementos: 9 oficiais e 2 gerados.
3. Rollback:
   1. remover os complementos (os 2 com `Gerado = 1` e os 9 oficiais pelos pares nome + seleção do `jogadores_complementares.json`);
   2. reverter com `dotnet ef database update InitialCreate`.

   A reversão falha se ainda houver `Idade` ou `Gols` nulos, por isso a ordem importa.
