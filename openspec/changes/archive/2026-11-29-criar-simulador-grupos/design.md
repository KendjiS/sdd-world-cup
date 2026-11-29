# Design

## Context

- As páginas são renderizadas em static SSR. Só o gráfico do ranking da Home usa `InteractiveServer`; `Program.cs` já registra `AddInteractiveServerComponents()`/`AddInteractiveServerRenderMode()`.
- As tabelas `Simulacoes` (`Nome` obrigatório, até 100 caracteres, `CriadaEmUtc`, `AtualizadaEmUtc`) e `SimulacaoJogos` (índice único `SimulacaoId + JogoId`, gols **não nulos**, cascade ao excluir a simulação, `Restrict` ao excluir o jogo) já existem e estão vazias. Nenhum código as usa.
- Os 72 jogos da fase de grupos (`Fase.Grupos`) têm mandante e visitante definidos. O ranking FIFA tem 98 entradas, mas 7 seleções participantes não têm posição vinculada (BIH, CUW, NZL, CPV, KSA, UZB, GHA). O Grupo H tem duas delas (KSA e CPV).
- Não há dados de cartões, então o critério de fair play não pode ser calculado.
- A solução (`src/PortalCopa26/PortalCopa26.slnx`) tem só o projeto da aplicação; não existe projeto de testes.
- `PortalNavbar` já tem o item "Simulador" (`simulador`) e `LandingPage/SimuladorPainel.razor` já tem o link "Iniciar Simulação".
- Componentes existentes reaproveitáveis: `Shared/BandeiraSelecao.razor`, os estilos `.pc-page`, `.pc-page-header`, `.pc-toolbar` e `.pc-empty` de `portal.css`, e os botões de filtro `.filters`/`.filter-btn`, hoje isolados em `JogosPage/JogosFiltro.razor.css`.

Requisitos: ver `specs/simulador/spec.md`. Motivação: ver `proposal.md`.

## Goals / Non-Goals

**Goals:**
- Recalcular classificação, wildcards e resumo a cada tecla, sem ida ao banco para ler.
- Cálculo da classificação isolado da UI e do EF Core, coberto por testes automatizados e reutilizável pela futura página de Grupos.
- `ClassificacaoGrupo` reutilizável com resultados reais no futuro.
- Nenhum texto inválido digitado pode apagar um placar gravado.

**Non-Goals:**
- Uma simulação por visitante. Não há autenticação; a simulação atual é única para a instalação (aplicação local).
- Sincronizar abas abertas ao mesmo tempo. Vale a última gravação; as outras abas veem o resultado ao reabrir a página.
- Testes de componentes Razor (bUnit) e de `SimuladorService`. Os testes automatizados cobrem só a calculadora; o restante é verificado por build e execução, como nos changes anteriores.
- Mudanças no esquema do banco.

## Decisions

### 1. Página inteira em `InteractiveServer`, com dados lidos só no circuito
`SimuladorPagina.razor` declara `@rendermode InteractiveServer` (com prerender). No prerender, `OnInitializedAsync` retorna sem ler o banco (`RendererInfo.IsInteractive` falso) e a página mostra cabeçalho, instruções e "Carregando simulação…". Os dados são lidos uma vez, já no circuito interativo.

- *Por quê:* a entrada de placar precisa de eventos no servidor. O prerender é mantido porque o `HeadOutlet` do `App.razor` é estático: sem prerender, o `<PageTitle>` de um componente interativo não chegaria ao título da aba. Pular a leitura no prerender evita carregar o banco duas vezes sem precisar de `PersistentComponentState`.
- *Alternativa descartada:* `prerender: false`, a escolha original. Perderia o título da aba exigido pelo spec.
- *Alternativa descartada:* static SSR com formulário e POST por placar. Recarregaria a página a cada número e não atenderia a atualização imediata.
- *Alternativa descartada:* cálculo em JavaScript, como no protótipo. Duplicaria regras de negócio fora dos serviços.

### 2. Estrutura dos componentes em `Components/Pages/Simulador/`
Seguindo o `CLAUDE.md`. A página se chama `SimuladorPagina.razor` (`@page "/simulador"`) porque uma classe `Simulador` colidiria com o namespace `PortalCopa26.Components.Pages.Simulador`.

| Componente | Responsabilidade |
|---|---|
| `SimuladorPagina` | Estado da página: grupo ativo, placares em memória, abas, botões Limpar (com a confirmação de "Limpar Tudo"), chamadas ao serviço |
| `SimuladorGrupo` | Layout de um grupo: lista de `SimuladorJogo` + `ClassificacaoGrupo` + card "Seleções do Grupo X" com bandeira, nome e "Ranking #N". Repassa `OnPlacarAlterado` |
| `SimuladorJogo` | Uma linha de jogo: bandeiras, nomes e dois campos de placar (decisão 6). Emite `EventCallback<PlacarAlteradoArgs>` só com valores válidos |
| `ClassificacaoGrupo` | Tabela J V E D GP GC SG Pts. Parâmetros: `Linhas`, `TerceiroEhWildcard`, `Provisoria`, `ExibirLegenda`. Sem dependência do simulador |
| `SimuladorResumo` | Progresso "N de 72 jogos", aviso "Resultado provisório", classificados de cada grupo e tabela dos 12 terceiros |

Os componentes recebem DTOs e não injetam serviços; só a página injeta `ISimuladorService`.

### 3. Estado em memória, cálculo puro, gravação por placar
- A página carrega tudo uma vez com `ObterDadosAsync()`: grupos com seleções (id, nome, código FIFA, posição no ranking ou nulo), os 72 jogos e os placares da simulação atual.
- A cada alteração válida, a página atualiza o dicionário `jogoId → (int? mandante, int? visitante)`, recalcula as 12 classificações e os terceiros com `ClassificacaoCalculadora` (classe estática pura em `Services/`) e grava com `SalvarPlacarAsync(jogoId, mandante, visitante)`.
- Recalcular os 12 grupos (72 jogos) a cada tecla é barato e evita invalidação parcial; o ranking de terceiros depende de todos os grupos de qualquer forma.
- "Provisório" é derivado do estado: um grupo é provisório se tem menos de 6 jogos completos; o resumo, se tem menos de 72.

### 4. Algoritmo de classificação (RN-01)
1. Monta a tabela com os jogos de placar completo.
2. Agrupa por (pontos, saldo, gols marcados), ordenando decrescente.
3. Em cada grupo empatado com 2 ou mais seleções, monta uma mini-tabela só com os jogos entre elas e ordena por pontos e depois saldo dessa mini-tabela. Sem reaplicação recursiva: o que continuar empatado vai ao passo 4.
4. Fair play: igual para todos (sem dados), não altera a ordem.
5. Ranking FIFA: posição menor primeiro; seleção sem posição fica atrás das ranqueadas.
6. Desempate final só para determinismo (não oficial): nome da seleção em ordem alfabética (comparação `pt-BR`), aplicado apenas entre seleções sem posição no ranking.

Terceiros: o 3º de cada grupo, ordenado por pontos, saldo, gols marcados, ranking FIFA e o mesmo desempate final. Os 8 primeiros são wildcards.

- *Por quê da mini-tabela sem recursão:* os critérios 4 e 5 de `copa2026_regras_negocio.txt` não descrevem reaplicação; a versão simples é previsível e coberta pelo cenário de confronto direto do spec.
- A calculadora recebe e devolve só DTOs de `Models/Dtos/SimuladorDtos.cs`, sem EF Core, para poder ser testada sem banco.

### 5. Simulação atual: nome fixo definido pelo sistema
`SimuladorService` usa a simulação com `Nome = "Simulação atual"` (constante). Ela é criada na primeira gravação; a leitura sem simulação devolve placares vazios sem criar linha.

- `SalvarPlacarAsync` com os dois gols preenchidos faz upsert em `SimulacaoJogos` e atualiza `AtualizadaEmUtc` (via `TimeProvider`); com algum lado nulo, remove a linha do jogo, se existir.
- `LimparGrupoAsync(codigo)` e `LimparTudoAsync()` removem as linhas correspondentes em uma única operação.
- O serviço valida que o jogo é da fase de grupos e que os gols estão entre 0 e 30, lançando `ArgumentException` caso contrário.
- As gravações são serializadas por `SimulacaoGravacaoLock` (classe com um `SemaphoreSlim`, registrada como **Singleton** e injetada no serviço Scoped), para que duas gravações seguidas, ou duas abas, não tentem inserir a mesma linha e violem o índice único. Entre abas vale a última gravação.
- *Alternativa descartada:* `SemaphoreSlim` estático no serviço. Funciona, mas esconde estado global e dificulta testar e substituir.
- *Alternativa descartada:* tornar os gols de `SimulacaoJogo` anuláveis para guardar placar parcial. Exigiria migração e o spec define que placar incompleto não conta; perder meio placar ao recarregar é aceitável.

### 6. Entrada do placar
Cada campo é `<input type="text" inputmode="numeric" maxlength="2" autocomplete="off">`, com `aria-label` ("Gols de Brasil"), e não `type="number"`.

- *Por quê não `type="number"`:* o navegador entrega `""` tanto para o campo vazio quanto para textos parciais como "-" ou "e". Esses dois casos não podem ser distinguidos, e o texto parcial seria lido como "placar apagado", removendo do banco um resultado gravado.

`SimuladorJogo` guarda, por campo, o **texto exibido** e o **último valor válido**, e trata `@oninput`:

| Texto digitado | Efeito |
|---|---|
| `""` (campo realmente vazio) | valor válido = `null`; emite o callback (o jogo deixa de contar e o resultado é removido) |
| inteiro de 0 a 30 | valor válido = número; emite o callback |
| qualquer outro (`"-"`, `"e"`, `"31"`) | só o texto exibido muda; campo recebe `is-invalid` com `invalid-feedback` "Informe de 0 a 30"; **nenhum** callback |

Em `@onchange`/`@onfocusout`, se o campo estiver inválido, o texto exibido volta ao último valor válido. Como o texto inválido foi renderizado antes, o valor no render tree muda ("31" → "2") e o Blazor atualiza o DOM. Esse é o problema que a abordagem "re-renderizar com o mesmo valor" não resolve.

### 7. Aba ativa e URL
A página lê `?grupo=` com `[SupplyParameterFromQuery]`, compara sem diferenciar maiúsculas com os códigos vindos do banco e cai para o primeiro grupo se não existir. Ao trocar de aba, atualiza o estado e chama `NavigationManager.NavigateTo($"simulador?grupo={codigo}", replace: true)` para manter o link compartilhável sem empilhar histórico.

### 8. Confirmação de "Limpar Tudo"
Clicar em "Limpar Tudo" liga uma flag `confirmandoLimpeza` e mostra, no lugar dos botões, um `alert alert-warning` em linha com "Apagar todos os placares?", "Confirmar" (`btn-danger`) e "Cancelar". Só "Confirmar" chama `LimparTudoAsync()`. Trocar de aba ou alterar um placar cancela a confirmação.

- *Por quê:* evita perda por um clique e não usa `confirm()` do navegador, que bloqueia a interação e destoa do visual.
- "Limpar Grupo" não pede confirmação: afeta no máximo 6 jogos, como no protótipo.

### 9. Visual com Bootstrap e estilos do portal
- Abas: reutilizam os botões de filtro da página de Jogos. As regras `.filters`/`.filter-btn` saem de `JogosFiltro.razor.css` para `portal.css` (o `JogosFiltro` passa a usá-las de lá, sem mudança visual). No simulador são `<button type="button" class="filter-btn">` com `aria-pressed`, dentro de `.filters` com `flex-nowrap overflow-auto` para rolar em telas pequenas.
- Layout do grupo: `row g-4` com `col-12 col-md-6` (empilha abaixo de 768 px).
- Tabelas: `div.table-responsive > table.table.table-sm.table-hover.align-middle`, `<colgroup>` com largura fixa nas colunas numéricas, `text-center` em `th` e `td` numéricos e `font-variant-numeric: tabular-nums`.
- Destaques: borda esquerda na célula de posição (verde para classificado, dourado para wildcard) mais um badge de texto ("Classificado"/"Wildcard"), para não depender só da cor. Quando o card é estreito, o badge mostra só "C"/"W": o critério é a largura do próprio card, via container query (`container-type: inline-size`), não a da tela, porque com duas colunas o card fica estreito mesmo em telas largas. O texto completo continua no `title` e acessível a leitores de tela. A legenda usa os mesmos badges C/W. Aviso provisório como `badge text-bg-secondary` no cabeçalho do card.
- Contêineres `.table-responsive` com `overflow-y: hidden`: só rolam na horizontal (o `caption` oculto gerava 1 px de excesso vertical e uma barra de rolagem).
- Estilos específicos ficam em `.razor.css` de cada componente; vão para `portal.css` só os filtros e as cores de destaque que a futura página de Grupos também usará.

### 10. Testes da calculadora
Novo projeto `src/PortalCopa26/PortalCopa26.Tests` (xUnit, mesmo `TargetFramework` da aplicação, referência ao projeto `PortalCopa26`), incluído no `PortalCopa26.slnx`. `ClassificacaoCalculadoraTests` monta os DTOs com as seleções e os confrontos reais dos Grupos C e H (os mesmos do seed) e cobre os cenários do spec: grupo sem placares, estatísticas após um jogo, placar incompleto, confronto direto, seleções sem ranking, ranking de terceiros com 8 wildcards e wildcard que muda com placar de outro grupo.

- *Por quê só a calculadora:* é a regra de negócio mais densa e é pura. Serviço e componentes têm pouca lógica própria e são verificados na execução.
- *Alternativa descartada:* verificar a calculadora só pela página. Erros de desempate só apareceriam com combinações específicas de placar, digitadas à mão a cada mudança.

## Risks / Trade-offs

- [Uma simulação para todos os visitantes] → Aceitável para a aplicação local e definido nos Non-Goals; para multiusuário, um change futuro associa a simulação a um identificador do visitante.
- [Abas simultâneas divergem até serem reabertas] → Última gravação vence, documentado no spec; o semáforo garante que não haja erro de índice único.
- [Gravação a cada tecla gera muitas escritas] → O SQLite local suporta; só valores válidos geram gravação e o semáforo serializa. Se houver lentidão, aplicar debounce de ~300 ms no `SimuladorJogo`.
- [Queda do circuito SignalR perde placares não gravados] → Cada placar válido é gravado na hora; o `ReconnectModal` existente cobre a reconexão.
- [Fair play ignorado e desempate alfabético não oficial] → Documentado nos critérios do spec e aqui; só afeta empates em todos os critérios oficiais disponíveis.
- [Destaques antes de haver placares podem confundir] → Avisos "Classificação provisória" e "Resultado provisório" até o grupo ou a fase estarem completos.
- [Mover `.filter-btn` para `portal.css` pode alterar a página de Jogos] → Tarefa específica confere `/jogos` sem mudança visual.
- [Restauração de pacotes NuGet do xUnit exige rede] → Necessária uma vez, na criação do projeto de testes.

## Migration Plan

Sem migração: as tabelas já existem. Rollback é remover a página, o serviço e o projeto de testes e devolver os estilos de filtro ao `JogosFiltro.razor.css`; as linhas de `Simulacoes`/`SimulacaoJogos` podem ficar, pois nada mais as lê.
