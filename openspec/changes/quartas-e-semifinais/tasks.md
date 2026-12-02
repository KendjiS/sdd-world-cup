# Tasks

## 1. Vínculos das Quartas e das Semifinais na carga inicial

- [x] 1.1 Generalizar a gravação de vínculos de `SeedJogosOitavas` em `VincularOrigensAsync(context, jogos, fase, ct)`, mantendo o comportamento atual das Oitavas (só preenche vagas com origem nula)
- [x] 1.2 Fazer `VincularOrigensAsync` registrar no log a fase e a quantidade de vagas vinculadas (ou "já gravados, nada alterado") e devolver 1 se vinculou alguma vaga e 0 caso contrário
- [x] 1.3 Chamar `VincularOrigensAsync` para `Fase.Quartas` e `Fase.Semifinal` em `SeedAsync`, depois de `SeedJogosFasesFinaisAsync`, somando os retornos em `carregadas`
- [x] 1.4 Confirmar que as Quartas e as Semifinais não recebem seleção gravada (`SelecaoMandanteId`/`SelecaoVisitanteId` nulos) e que "Terceiro lugar" e "Final" continuam sem vínculo
- [x] 1.5 Testar banco novo: as 8 vagas das Quartas ficam vinculadas às 8 Oitavas ("Quartas N" ← "Oitavas 2N−1" e "Oitavas 2N"), e as 4 vagas das Semifinais ficam vinculadas às 4 Quartas ("Semifinal 1" ← "Quartas 1" e "Quartas 2"; "Semifinal 2" ← "Quartas 3" e "Quartas 4"), todas do tipo vencedor
- [x] 1.6 Testar banco já carregado sem vínculos: os vínculos são gravados e placares, datas e simulações ficam iguais (o teste `BancoAntigoSemVinculos_...` já limpa todos os vínculos e deve passar a cobrir também as Quartas e as Semifinais)
- [x] 1.7 Testar segunda inicialização: nenhum jogo inserido, duplicado ou alterado, e a carga registra "Seed já aplicado"
- [x] 1.8 Testar rótulo de origem inexistente nas Quartas ou nas Semifinais: a carga é interrompida com erro que cita o rótulo

## 2. Registro de resultado e propagação

- [x] 2.1 Acrescentar `Fase.Quartas` e `Fase.Semifinal` em `MataMataService.FasesComRegistro`, atualizando o comentário da lista
- [x] 2.2 Testar que `SalvarResultadoAsync` aceita resultado em uma Quarta e em uma Semifinal, com pênaltis quando houver empate e sem pênaltis em vitória na prorrogação (ex.: 2 x 1 gravado como placar final)
- [x] 2.3 Testar propagação em três níveis: alterar o vencedor de "Oitavas 1" limpa "Quartas 1" e, em cascata, "Semifinal 1", e "Semifinal 1" volta a "Venc. Quartas 1"
- [x] 2.4 Testar que alterar o placar sem mudar o vencedor de "Quartas 1" mantém o resultado de "Semifinal 1"
- [x] 2.5 Testar que remover o resultado de "Quartas 1" (com a Argentina vencedora de "Quartas 2") deixa "Semifinal 1" como "Venc. Quartas 1 x Argentina" e remove o resultado de "Semifinal 1"

## 3. Ajuste dos testes existentes ao novo escopo

- [x] 3.1 `MataMataSeedTests.QuartasEFasesSeguintes_SemVinculo`: passar a verificar só "Terceiro lugar" e "Final" (2 jogos, sem vínculo) e renomear para `TerceiroLugarEFinal_SemVinculo`
- [x] 3.2 `MataMataServiceTests.FaseForaDoRegistro_Rejeitada`: trocar `InlineData("Quartas 1")` por `InlineData("Terceiro lugar")` e `InlineData("Final")`
- [x] 3.3 `ChaveamentoModeloTests.TipoSemVinculoERejeitado`: trocar `Rotulo = 'Quartas 1'` por `Rotulo = 'Final'`
- [x] 3.4 Rodar a busca por "Quartas" e "Semifinal" em `PortalCopa26.Tests` e confirmar que nenhum outro teste depende do escopo anterior

## 4. Páginas Quartas e Semifinais

- [x] 4.1 Criar `Components/Pages/Quartas.razor` (raiz de `Pages`, ao lado de `Oitavas.razor`) com `@page "/quartas"`, `@rendermode InteractiveServer` e `FaseMataMataPagina` (`Fase.Quartas`, "Quartas de Final")
- [x] 4.2 Criar `Components/Pages/Semifinais.razor` com `@page "/semifinais"`, `@rendermode InteractiveServer` e `FaseMataMataPagina` (`Fase.Semifinal`, "Semifinais")
- [x] 4.3 Atualizar os comentários de `FaseMataMataPagina.razor` e de `Services/MataMataServiceFalhaSimulada.cs` para citar as quatro páginas (Fase2, Oitavas, Quartas e Semifinais)
- [x] 4.4 Conferir o título da aba ("Quartas de Final — PortalCopa26" e "Semifinais — PortalCopa26") e os resumos "4 partidas · 9 a 11 de julho de 2026 · horários de Brasília" e "2 partidas · 14 a 15 de julho de 2026 · horários de Brasília"

## 5. Navegação

- [x] 5.1 Acrescentar `("quartas", "Quartas")` e `("semifinais", "Semifinais")` em `PortalNavbar.razor`, logo depois de `("oitavas", "Oitavas")`
- [x] 5.2 Conferir que o link ativo aparece destacado em `/quartas` e em `/semifinais`
- [x] 5.3 Recolher o menu abaixo de 1200 px (`PortalNavbar.razor.css`) e conferir a barra em 700, 1000, 1199 e 1280 px: recolhida abaixo de 1200 px e completa, sem corte nem rolagem horizontal, a partir de 1200 px

## 6. Verificação

- [x] 6.1 `dotnet build` do projeto sem erros nem avisos novos
- [x] 6.2 `dotnet test`: todos os testes passando, os existentes (com os três ajustados no grupo 3 ao novo escopo) e os novos dos grupos 1 e 2, incluindo os de Oitavas e Segunda Fase sem alteração
- [x] 6.3 Em um banco de teste, confirmar as 8 vagas das Quartas e as 4 das Semifinais vinculadas, 4 + 2 jogos sem duplicação (contagem por `Numero` único) e 104 jogos no total
- [x] 6.4 Executar a aplicação e percorrer: placeholders em `/quartas` e `/semifinais`; registro de um resultado nas Oitavas; vencedor aparecendo em `/quartas`; resultado nas Quartas (incluindo um empate decidido nos pênaltis); vencedor aparecendo em `/semifinais`; remoção voltando ao placeholder
- [x] 6.5 Conferir que os jogos das fases de grupos, da Segunda Fase, das Oitavas e as simulações não mudaram
