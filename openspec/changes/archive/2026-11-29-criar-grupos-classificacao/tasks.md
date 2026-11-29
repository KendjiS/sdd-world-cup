# Tasks

## 1. Leitura da classificação oficial

- [x] 1.1 Estender `IGrupoService`/`GrupoService` com `ObterPaginaAsync`, que monta a classificação oficial por grupo a partir de `FaseGruposConsulta` (somente jogos com os dois gols), o ranking de terceiros e o indicador de provisório; verificar com teste em banco de teste que um grupo sem resultados retorna 4 seleções zeradas e que um resultado 2x1 gera Brasil 3 pts e Marrocos 0 pts
- [x] 1.2 Verificar que `ObterPaginaAsync` não lê `SimulacaoJogos`; verificar com teste que um placar simulado em todos os jogos do Grupo C não altera a classificação oficial
- [x] 1.3 Verificar que o teste de ordem de desempate cobre confronto direto (Marrocos x Brasil) e empate total pelo ranking FIFA; verificar com `dotnet test`

## 2. Componente de classificação reutilizável

- [x] 2.1 Tornar a legenda de `ClassificacaoGrupo.razor` configurável com os parâmetros `TextoClassificado` e `TextoWildcard`, com padrão "Classificado" e "Wildcard"; verificar com `dotnet build`
- [x] 2.2 Verificar que `/simulador` continua mostrando "Classificado" e "Wildcard" na legenda, por inspeção no navegador
- [x] 2.3 Verificar que a tabela da página Grupos mostra as colunas Posição, Seleção, J, V, E, D, GP, GC, SG e Pts, por inspeção no navegador

## 3. Página Grupos somente leitura

- [x] 3.1 Criar `Components/Pages/Grupos/GruposPagina.razor` (`@page "/grupos"`, `InteractiveServer`, título "Grupos — PortalCopa26", resumo "12 grupos · 48 seleções · Fase de grupos da Copa do Mundo FIFA 2026"); verificar as URLs `/grupos`, `/grupos?grupo=c` e `/grupos?grupo=Z` no navegador
- [x] 3.2 Criar `GrupoAbas.razor` com as abas de A a L e a seleção por `?grupo=`; verificar que a aba inicial é A e que a troca de aba não recarrega a página
- [x] 3.3 Passar a legenda "Classificado (1º e 2º)" e "Possível wildcard (3º)" à `ClassificacaoGrupo` e exibir o aviso "Classificação provisória" enquanto o grupo não estiver completo; verificar com teste de componente ou por inspeção
- [x] 3.4 Criar `JogoGrupoLinha.razor` com bandeiras, horário de Brasília, estádio, cidade e placar ou "—"; verificar que os 6 jogos do Grupo C aparecem na ordem da especificação
- [x] 3.5 Adicionar o botão "Simular" que abre `/simulador?grupo=X`; verificar que a aba do Grupo C fica selecionada no simulador
- [x] 3.6 Usar `BandeiraSelecao` para as bandeiras e classes Bootstrap 5 para tabela responsiva; verificar em largura de celular que as tabelas empilham sem quebrar

## 4. Verificação final

- [x] 4.1 Rodar `dotnet test` completo e confirmar que todos os testes passam
- [x] 4.2 Conferir no banco real que a página não grava nada (`Jogos` e `SimulacaoJogos` sem alteração após visitar `/grupos`)
  - Verificado: `portalcopa26.db` com o mesmo MD5 antes e depois das visitas. Uma visita isolada a `/grupos?grupo=c` (circuito interativo) não alterou o `-wal` (mesmo tamanho e MD5). O código da página (`GrupoService.ObterPaginaAsync`, `FaseGruposConsulta`, `Components/Pages/Grupos`) não tem `SaveChanges`, `ExecuteUpdate`/`ExecuteDelete`, `Add` nem `Remove`.
  - Observação: o `-wal` cresce a cada startup, pela inicialização de seed (`DatabaseInitializer`, já existente), não pela página.
- [x] 4.3 Conferir visualmente `/grupos` contra `../prototipo/grupos.html` e registrar as diferenças aceitas (GP e GC separados, conforme a especificação)
  - Comparado no navegador lado a lado (Grupo A). Diferenças previstas pela especificação: GP e GC em colunas separadas; horário em HH:mm sem data; estádio e cidade nos jogos; aviso "Classificação provisória"; legenda com os textos da especificação.
  - Diferenças de layout não previstas na especificação, a confirmar: legenda dentro do card (e não acima das abas); botão Simular acima do card (e não no cabeçalho); abas no estilo do portal (e não o do protótipo).
  - Ordem com grupo sem resultados: o protótipo mostra uma ordem fixa dos seus dados estáticos; esta página segue o ranking FIFA, como exige a especificação.
